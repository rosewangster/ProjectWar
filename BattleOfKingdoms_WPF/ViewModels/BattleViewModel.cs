using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Windows.Media;
using BattleOfKingdoms.Helpers;
using project_war.Engine;
using project_war.Engine.Formations;
using project_war.Engine.Interfaces;
using project_war.Engine.Logging;
using project_war.Models.Interfaces;
using project_war.UI.Commands;

namespace BattleOfKingdoms.ViewModels
{
    public enum BattleLogType { Attack, Ranged, Heal, Clone, Buff, Death, Info }

    public class BattleLogEntry
    {
        public int           Round { get; init; }
        public string        Text  { get; init; } = "";
        public BattleLogType Type  { get; init; }
        public Brush         Color { get; init; } = Brushes.White;
    }

    public class BattleViewModel : BaseViewModel, IDisposable
    {
        private readonly IBattlefield  _battlefield;
        private readonly IArmy         _armyA;
        private readonly IArmy         _armyB;
        private readonly CommandInvoker _invoker = new();
        private readonly BattleLogger   _logger;
        private readonly DateTime       _battleStart = DateTime.Now;

        private int    _roundNumber;
        private int    _deathCount;   // счётчик через OnUnitDied
        private string _formationType;
        private bool   _showGameOver;
        private bool   _showFormationPicker;
        private bool   _canRedo;
        private string _winnerName = "";

        public ObservableCollection<UnitViewModel>  ArmyAUnits { get; } = new();
        public ObservableCollection<UnitViewModel>  ArmyBUnits { get; } = new();
        public ObservableCollection<BattleLogEntry> EventLog   { get; } = new();

        public int    RoundNumber  { get => _roundNumber; private set { Set(ref _roundNumber, value); OnPropertyChanged(nameof(RoundText)); } }
        public string RoundText    => $"Раунд {_roundNumber}";
        public string FormationType{ get => _formationType; private set { Set(ref _formationType, value); OnPropertyChanged(nameof(FormationDisplayName)); } }
        public string FormationDisplayName => _formationType switch
        {
            "BridgeFormation"     => "Узкий мост",
            "WideBridgeFormation" => "Широкий мост · 3",
            "WallFormation"       => "Стенка на стенку",
            _                    => _formationType
        };
        public bool   ShowGameOver        { get => _showGameOver;        private set => Set(ref _showGameOver, value); }
        public bool   ShowFormationPicker { get => _showFormationPicker; set => Set(ref _showFormationPicker, value); }
        public string WinnerName          { get => _winnerName;          private set => Set(ref _winnerName, value); }

        public string ArmyAName  => _armyA.Name;
        public string ArmyBName  => _armyB.Name;
        public int    ArmyAAlive => ArmyAUnits.Count(u => !u.IsDead);
        public int    ArmyBAlive => ArmyBUnits.Count(u => !u.IsDead);
        public int    ArmyAHpSum => ArmyAUnits.Sum(u => u.Health);
        public int    ArmyBHpSum => ArmyBUnits.Sum(u => u.Health);

        public int    TotalRounds       { get; private set; }
        public int    TotalDeaths       { get; private set; }
        public string BattleDurationText => (DateTime.Now - _battleStart).ToString(@"m\:ss");

        public ICommand NextTurnCommand          { get; }
        public ICommand AutoBattleCommand        { get; }
        public ICommand UndoCommand              { get; }
        public ICommand RedoCommand              { get; }
        public ICommand SaveCommand              { get; }
        public ICommand OpenFormationPickerCmd   { get; }
        public ICommand SelectFormationCmd       { get; }
        public ICommand BackToMenuCommand        { get; }
        public ICommand PlayAgainCommand         { get; }
        public ICommand ShowFullLogCommand       { get; }

        public BattleViewModel(IBattlefield battlefield, IArmy armyA, IArmy armyB,
                               int initialRound, string formationType)
        {
            _battlefield   = battlefield;
            _armyA         = armyA;
            _armyB         = armyB;
            _roundNumber   = initialRound;
            _formationType = formationType;

            _logger = new BattleLogger(_battlefield, () => new[] { _armyA, _armyB }, _roundNumber);

            RebuildUnitLists();

            // Считаем смерти через событие (юниты удаляются из армии при смерти)
            _battlefield.OnUnitDied += _ => _deathCount++;

        // Подписываемся ТОЛЬКО на GameOver/Draw от движка
            // BattleLogger сам подписывается на OnUnitAttacked/OnUnitDied/OnSpecialAbilityUsed
            App.GameEngine.OnGameOver += HandleGameOver;
            App.GameEngine.OnDraw     += HandleDraw;

            NextTurnCommand        = new RelayCommand(NextTurn,     () => !ShowGameOver && !App.GameEngine.IsDraw);
            AutoBattleCommand      = new RelayCommand(AutoBattle,   () => !ShowGameOver && !App.GameEngine.IsDraw);
            UndoCommand            = new RelayCommand(ExecuteUndo,  () => _invoker.CanUndo);
            RedoCommand            = new RelayCommand(ExecuteRedo,  () => _canRedo);
            SaveCommand            = new RelayCommand(DoSave);
            OpenFormationPickerCmd = new RelayCommand(() => ShowFormationPicker = true);
            SelectFormationCmd     = new RelayCommand<string>(ApplyFormation);
            BackToMenuCommand      = new RelayCommand(GoBack);
            PlayAgainCommand       = new RelayCommand(PlayAgain);
            ShowFullLogCommand     = new RelayCommand(OpenFullLog);
        }

        // ── ХОД: ОДИН вызов RebuildUnitLists после PlayTurn ─────────────
        private void NextTurn()
        {
            _logger.ClearRoundEvents();
            var cmd = new ExecuteStepCommand(
                App.GameService, _battlefield, _armyA, _armyB,
                DoStep, () => _roundNumber, RestoreRoundAndFormation);
            _invoker.ExecuteCommand(cmd);   // синхронно
            _canRedo = false;
            // Один синхронный апдейт после всего хода
            RebuildUnitLists();
            RefreshStats();
            SyncLogFromLogger();
            UpdateCommandStates();
        }

        private void DoStep()
        {
            RoundNumber++;
            _logger.SetRound(_roundNumber);
            App.GameEngine.PlayTurn();   // синхронно; BattleLogger пишет события сам
        }

        private void AutoBattle()
        {
            _logger.ClearRoundEvents();
            var cmd = new AutoBattleCommand(
                App.GameService, _battlefield, _armyA, _armyB,
                RunToEnd, () => _roundNumber, RestoreRoundAndFormation);
            _invoker.ExecuteCommand(cmd);
            _canRedo = false;
            RebuildUnitLists();
            RefreshStats();
            SyncLogFromLogger();
            UpdateCommandStates();
        }

        private void RunToEnd()
        {
            while (!_armyA.IsDefeated && !_armyB.IsDefeated && !App.GameEngine.IsDraw)
                DoStep();
        }

        // ── UNDO / REDO ───────────────────────────────────────────────────
        private void ExecuteUndo()
        {
            if (!_invoker.CanUndo) return;
            try { _invoker.Undo(); } catch { /* Console.ReadKey не работает в WPF */ }
            _canRedo = true;
            RebuildUnitLists();
            RefreshStats();
            if (ShowGameOver && !_armyA.IsDefeated && !_armyB.IsDefeated)
                ShowGameOver = false;
            UpdateCommandStates();
        }

        private void ExecuteRedo()
        {
            if (!_canRedo) return;
            try { _invoker.Redo(); } catch { }
            _canRedo = false;
            RebuildUnitLists();
            RefreshStats();
            UpdateCommandStates();
        }

        private void RestoreRoundAndFormation(int round, string formationType)
        {
            RoundNumber   = round;
            _logger.SetRound(round);
            FormationType = formationType;

            IBattleFormation formation = formationType switch
            {
                "WideBridgeFormation" => new WideBridgeFormation(),
                "WallFormation"       => new WallFormation(),
                _                    => new BridgeFormation()
            };
            _battlefield.SetFormation(formation);
        }

        // ── ПОСТРОЕНИЕ ────────────────────────────────────────────────────
        private void ApplyFormation(string? type)
        {
            if (string.IsNullOrWhiteSpace(type)) return;
            
            IBattleFormation f = type.Trim() switch
            {
                "WideBridgeFormation" => new WideBridgeFormation(),
                "WallFormation"       => new WallFormation(),
                _                    => new BridgeFormation(),
            };

            var cmd = new ChangeFormationCommand(_battlefield, f, name => FormationType = name);
            _invoker.ExecuteCommand(cmd);

            _canRedo = false;
            UpdateCommandStates();
            ShowFormationPicker = false;
        }

        // ── СОХРАНЕНИЕ ───────────────────────────────────────────────────
        private void DoSave()
        {
            try
            {
                string suggested = $"save_{DateTime.Now:yyyyMMdd_HHmmss}";
                var dlg = new Views.SaveNameDialog(suggested)
                {
                    Owner = System.Windows.Application.Current.MainWindow
                };
                if (dlg.ShowDialog() != true) return;

                string dir  = project_war.Engine.ConfigurationManager.Instance.SavedGamesDirectory;
                if (!System.IO.Directory.Exists(dir))
                    System.IO.Directory.CreateDirectory(dir);
                string path = System.IO.Path.Combine(dir, dlg.ChosenName);
                App.GameService.SaveGame(_armyA, _armyB, RoundNumber,
                    _battlefield.CurrentFormation?.GetType().Name ?? "BridgeFormation", path);
            }
            catch { }
        }

        // ── СОБЫТИЯ ДВИЖКА (GameOver / Draw) ─────────────────────────────
        // Вызываются синхронно изнутри PlayTurn — уже на UI-потоке
        private void HandleGameOver(IArmy winner)
        {
            TotalRounds  = _roundNumber;
            WinnerName   = winner.Name;
            TotalDeaths  = _deathCount;
            ShowGameOver = true;
            OnPropertyChanged(nameof(TotalRounds));
            OnPropertyChanged(nameof(TotalDeaths));
            OnPropertyChanged(nameof(BattleDurationText));
        }

        private void HandleDraw(string msg)
        {
            AddLog($"⚖️ {msg}", BattleLogType.Info);
            TotalRounds  = _roundNumber;
            WinnerName   = "Ничья";
            TotalDeaths  = _deathCount;
            ShowGameOver = true;
            OnPropertyChanged(nameof(TotalRounds));
            OnPropertyChanged(nameof(TotalDeaths));
            OnPropertyChanged(nameof(BattleDurationText));
        }

        // ── ЖУРНАЛ ────────────────────────────────────────────────────────
        // Берём только события ТЕКУЩЕГО раунда (не накапливаем из старых)
        private void SyncLogFromLogger()
        {
            if (!ConfigurationManager.Instance.IsDamageLoggingEnabled) return;
            foreach (var text in _logger.GetRoundEvents())
                AddLog(text, ClassifyLogEntry(text));
            // НЕ вызываем ClearRoundEvents здесь — это делает DoStep при следующем ходе
        }

        private static BattleLogType ClassifyLogEntry(string text)
        {
            if (text.Contains("ПОГИБ",      StringComparison.OrdinalIgnoreCase)) return BattleLogType.Death;
            if (text.Contains("ЛЕЧЕНИЕ",    StringComparison.OrdinalIgnoreCase)) return BattleLogType.Heal;
            if (text.Contains("КЛОНИРОВАН", StringComparison.OrdinalIgnoreCase)) return BattleLogType.Clone;
            if (text.Contains("ВЫСТРЕЛ",    StringComparison.OrdinalIgnoreCase)) return BattleLogType.Ranged;
            if (text.Contains("БАФФ",       StringComparison.OrdinalIgnoreCase)) return BattleLogType.Buff;
            if (text.Contains("АТАКА",      StringComparison.OrdinalIgnoreCase)) return BattleLogType.Attack;
            return BattleLogType.Info;
        }

        private void AddLog(string text, BattleLogType type)
        {
            Brush color = type switch
            {
                BattleLogType.Death  => new SolidColorBrush(Color.FromRgb(0xFF, 0x44, 0x44)),
                BattleLogType.Heal   => new SolidColorBrush(Color.FromRgb(0x44, 0xFF, 0xAA)),
                BattleLogType.Clone  => new SolidColorBrush(Color.FromRgb(0xBB, 0x44, 0xFF)),
                BattleLogType.Ranged => new SolidColorBrush(Color.FromRgb(0x44, 0xBB, 0xFF)),
                BattleLogType.Buff   => new SolidColorBrush(Color.FromRgb(0x44, 0x88, 0xFF)),
                BattleLogType.Attack => new SolidColorBrush(Color.FromRgb(0xE8, 0xD9, 0xB0)),
                _                   => new SolidColorBrush(Color.FromRgb(0x9A, 0x8B, 0x6A)),
            };
            EventLog.Add(new BattleLogEntry { Round = _roundNumber, Text = text, Type = type, Color = color });
            while (EventLog.Count > 500) EventLog.RemoveAt(0);
        }

        private void OpenFullLog()
            => new Views.FullLogWindow(EventLog.ToList()).ShowDialog();

        // ── НАВИГАЦИЯ ─────────────────────────────────────────────────────
        private void GoBack()    { Dispose(); App.Navigation.NavigateTo(new MainMenuViewModel()); }
        private void PlayAgain() { Dispose(); App.Navigation.NavigateTo(new ArmySetupViewModel()); }

        // ── ВСПОМОГАТЕЛЬНЫЕ ───────────────────────────────────────────────
        private void RebuildUnitLists()
        {
            foreach (var vm in ArmyAUnits) vm.Dispose();
            foreach (var vm in ArmyBUnits) vm.Dispose();
            ArmyAUnits.Clear(); ArmyBUnits.Clear();
            for (int i = 0; i < _armyA.Units.Count; i++) ArmyAUnits.Add(new UnitViewModel(_armyA.Units[i], i, true));
            for (int i = 0; i < _armyB.Units.Count; i++) ArmyBUnits.Add(new UnitViewModel(_armyB.Units[i], i, false));
        }

        private void RefreshStats()
        {
            OnPropertyChanged(nameof(ArmyAAlive)); OnPropertyChanged(nameof(ArmyBAlive));
            OnPropertyChanged(nameof(ArmyAHpSum));  OnPropertyChanged(nameof(ArmyBHpSum));
        }

        private void UpdateCommandStates()
        {
            ((RelayCommand)NextTurnCommand).RaiseCanExecuteChanged();
            ((RelayCommand)AutoBattleCommand).RaiseCanExecuteChanged();
            ((RelayCommand)UndoCommand).RaiseCanExecuteChanged();
            ((RelayCommand)RedoCommand).RaiseCanExecuteChanged();
        }

        public void Dispose()
        {
            App.GameEngine.OnGameOver -= HandleGameOver;
            App.GameEngine.OnDraw     -= HandleDraw;
            _battlefield.OnUnitDied   -= _ => _deathCount++;
            _logger.Dispose();
            foreach (var vm in ArmyAUnits) vm.Dispose();
            foreach (var vm in ArmyBUnits) vm.Dispose();
        }
    }
}
