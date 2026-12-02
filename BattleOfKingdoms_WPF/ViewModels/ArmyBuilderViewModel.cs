using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using BattleOfKingdoms.Helpers;
using project_war.Models.Interfaces;
using project_war.Models.Units;

namespace BattleOfKingdoms.ViewModels
{
    public class UnitTypeInfo
    {
        public Type   UnitType { get; init; } = null!;
        public string Name    { get; init; } = "";
        public string Ability { get; init; } = "";
        public int    Hp      { get; init; }
        public int    Atk     { get; init; }
        public int    Def     { get; init; }
        public int    Cost    { get; init; }
        public int    Power   { get; init; }   // Урон выстрела (Лучник=25) / Лечение (Целитель=10)
    }

    public class ArmySlotViewModel : BaseViewModel
    {
        public UnitTypeInfo Info      { get; }
        public string       Name     => Info.Name;
        public string       Ability  => Info.Ability;
        public int          Hp       => Info.Hp;
        public int          Atk      => Info.Atk;
        public int          Def      => Info.Def;
        public int          Cost     => Info.Cost;

        private int _slotIndex;
        public int SlotIndex { get => _slotIndex; set => Set(ref _slotIndex, value); }

        public ArmySlotViewModel(UnitTypeInfo info, int slotIndex)
        { Info = info; _slotIndex = slotIndex; }
    }

    public class ArmyBuilderViewModel : BaseViewModel
    {
        // ── Каталог ───────────────────────────────────────────────────────
        public IReadOnlyList<UnitTypeInfo> Catalog { get; } = new[]
        {
            new UnitTypeInfo { UnitType=typeof(HeavyInfantry), Name="Тяжёлый пехотинец", Ability="Принимает баффы",   Hp=120, Atk=25, Def=15, Cost=50 },
            new UnitTypeInfo { UnitType=typeof(LightInfantry), Name="Лёгкий пехотинец",  Ability="Усиление соседа",  Hp=60,  Atk=15, Def=5,  Cost=25 },
            new UnitTypeInfo { UnitType=typeof(Archer),        Name="Лучник",             Ability="Дальний выстрел",  Hp=50,  Atk=10, Def=3,  Cost=40, Power=25 },
            new UnitTypeInfo { UnitType=typeof(Healer),        Name="Целитель",            Ability="Лечение",          Hp=60,  Atk=4,  Def=5,  Cost=60, Power=10 },
            new UnitTypeInfo { UnitType=typeof(Wizard),        Name="Маг",                 Ability="Клонирование",     Hp=50,  Atk=7,  Def=4,  Cost=60 },
            new UnitTypeInfo { UnitType=typeof(GulyayGorod),   Name="Гуляй-город",         Ability="Щит армии",        Hp=200, Atk=0,  Def=10, Cost=50 },
        };

        // ── Армии ─────────────────────────────────────────────────────────
        public ObservableCollection<ArmySlotViewModel> ArmyAUnits { get; } = new();
        public ObservableCollection<ArmySlotViewModel> ArmyBUnits { get; } = new();

        private readonly string _armyAName;
        private readonly string _armyBName;
        private readonly int    _budget;

        // Для загруженных сохранений
        private readonly IArmy? _preloadedA;
        private readonly IArmy? _preloadedB;
        private readonly int    _preloadedRound;
        private readonly string _preloadedFormation;

        private int    _armyASpent;
        private int    _armyBSpent;
        private string _selectedFormation = "BridgeFormation";
        private string? _error;

        public string ArmyAName => _armyAName;
        public string ArmyBName => _armyBName;
        public int    Budget           => _budget;

        public string ArmyABudgetText  => $"{_armyASpent} / {_budget}";
        public string ArmyBBudgetText  => $"{_armyBSpent} / {_budget}";
        public int    ArmyAUnitCount   => ArmyAUnits.Count;
        public int    ArmyBUnitCount   => ArmyBUnits.Count;

        public string SelectedFormation
        {
            get => _selectedFormation;
            set { Set(ref _selectedFormation, value); OnPropertyChanged(nameof(IsNarrowBridge)); OnPropertyChanged(nameof(IsWideBridge)); OnPropertyChanged(nameof(IsWall)); }
        }
        public bool IsNarrowBridge => _selectedFormation == "BridgeFormation";
        public bool IsWideBridge   => _selectedFormation == "WideBridgeFormation";
        public bool IsWall         => _selectedFormation == "WallFormation";

        public string? Error    { get => _error;    set { Set(ref _error, value); OnPropertyChanged(nameof(HasError)); } }
        public bool    HasError => !string.IsNullOrEmpty(_error);

        // ── Команды ───────────────────────────────────────────────────────
        public ICommand AddToArmyACommand      { get; }
        public ICommand AddToArmyBCommand      { get; }
        public ICommand RemoveFromArmyACommand { get; }
        public ICommand RemoveFromArmyBCommand { get; }
        public ICommand RandomArmyACommand     { get; }
        public ICommand RandomArmyBCommand     { get; }
        public ICommand SelectNarrowBridgeCmd  { get; }
        public ICommand SelectWideBridgeCmd    { get; }
        public ICommand SelectWallCmd          { get; }
        public ICommand StartBattleCommand     { get; }
        public ICommand BackCommand            { get; }

        public ArmyBuilderViewModel(
            string armyAName, string armyBName, int budget,
            IArmy? preloadedA, IArmy? preloadedB,
            int preloadedRound, string preloadedFormation)
        {
            _armyAName          = armyAName;
            _armyBName          = armyBName;
            _budget             = budget;
            _preloadedA         = preloadedA;
            _preloadedB         = preloadedB;
            _preloadedRound     = preloadedRound;
            _preloadedFormation = preloadedFormation;

            AddToArmyACommand      = new RelayCommand<UnitTypeInfo>(AddToArmyA);
            AddToArmyBCommand      = new RelayCommand<UnitTypeInfo>(AddToArmyB);
            RemoveFromArmyACommand = new RelayCommand<ArmySlotViewModel>(RemoveFromArmyA);
            RemoveFromArmyBCommand = new RelayCommand<ArmySlotViewModel>(RemoveFromArmyB);
            RandomArmyACommand     = new RelayCommand(RandomizeA);
            RandomArmyBCommand     = new RelayCommand(RandomizeB);
            SelectNarrowBridgeCmd  = new RelayCommand(() => SelectedFormation = "BridgeFormation");
            SelectWideBridgeCmd    = new RelayCommand(() => SelectedFormation = "WideBridgeFormation");
            SelectWallCmd          = new RelayCommand(() => SelectedFormation = "WallFormation");
            StartBattleCommand     = new RelayCommand(StartBattle);
            BackCommand            = new RelayCommand(() => App.Navigation.NavigateTo(new ArmySetupViewModel()));

            ArmyAUnits.CollectionChanged += (_, _) => { OnPropertyChanged(nameof(ArmyAUnitCount)); };
            ArmyBUnits.CollectionChanged += (_, _) => { OnPropertyChanged(nameof(ArmyBUnitCount)); };

            // Загружаем предсохранённые армии если есть
            if (_preloadedA != null) { LoadPreloaded(_preloadedA, ArmyAUnits, ref _armyASpent, true); }
            if (_preloadedB != null) { LoadPreloaded(_preloadedB, ArmyBUnits, ref _armyBSpent, false); }
            if (!string.IsNullOrEmpty(_preloadedFormation)) SelectedFormation = _preloadedFormation;
        }

        // ── Добавление юнитов ─────────────────────────────────────────────

        // Обёртки для обхода ограничения C# (ref нельзя захватить в лямбде)
        private void AddToArmyA(UnitTypeInfo? info) { AddToArmy(info, ArmyAUnits, ref _armyASpent, true); }
        private void AddToArmyB(UnitTypeInfo? info) { AddToArmy(info, ArmyBUnits, ref _armyBSpent, false); }
        private void RemoveFromArmyA(ArmySlotViewModel? slot) { RemoveFromArmy(slot, ArmyAUnits, ref _armyASpent, true); }
        private void RemoveFromArmyB(ArmySlotViewModel? slot) { RemoveFromArmy(slot, ArmyBUnits, ref _armyBSpent, false); }

        // у каждой армии свой счётчик бюджета
        private void AddToArmy(UnitTypeInfo? info,
                               ObservableCollection<ArmySlotViewModel> army,
                               ref int spent, bool isA)
        {
            if (info == null) return;
            if (spent + info.Cost > _budget)
            {
                Error = $"Недостаточно бюджета {(isA ? "Армии А" : "Армии Б")}! " +
                        $"Осталось {_budget - spent} ★";
                return;
            }
            Error = null;
            army.Add(new ArmySlotViewModel(info, army.Count));
            spent += info.Cost;
            OnPropertyChanged(isA ? nameof(ArmyABudgetText) : nameof(ArmyBBudgetText));
        }

        private void RemoveFromArmy(ArmySlotViewModel? slot,
                                    ObservableCollection<ArmySlotViewModel> army,
                                    ref int spent, bool isA)
        {
            if (slot == null || !army.Contains(slot)) return;
            spent -= slot.Cost;
            army.Remove(slot);
            for (int i = 0; i < army.Count; i++) army[i].SlotIndex = i;
            Error = null;
            OnPropertyChanged(isA ? nameof(ArmyABudgetText) : nameof(ArmyBBudgetText));
        }

        // ── Случайные армии ───────────────────────────────────────────────
        private void RandomizeA() { Randomize(ArmyAUnits, ref _armyASpent, true); }
        private void RandomizeB() { Randomize(ArmyBUnits, ref _armyBSpent, false); }

        private void Randomize(ObservableCollection<ArmySlotViewModel> army, ref int spent, bool isA)
        {
            army.Clear();
            spent = 0;
            var rnd = new Random();
            int remaining = _budget;
            for (int attempt = 0; attempt < 500 && remaining > 0; attempt++)
            {
                var affordable = Catalog.Where(u => u.Cost <= remaining).ToList();
                if (!affordable.Any()) break;
                var pick = affordable[rnd.Next(affordable.Count)];
                army.Add(new ArmySlotViewModel(pick, army.Count));
                spent     += pick.Cost;
                remaining -= pick.Cost;
            }
            OnPropertyChanged(isA ? nameof(ArmyABudgetText) : nameof(ArmyBBudgetText));
        }

        // ── Загрузка предсохранённой армии ────────────────────────────────
        private void LoadPreloaded(IArmy army, ObservableCollection<ArmySlotViewModel> list,
                                   ref int spent, bool isA)
        {
            list.Clear(); spent = 0;
            foreach (var u in army.Units)
            {
                IUnit real = u;
                while (real is IUnitWrapper w) real = w.InnerUnit;
                var info = Catalog.FirstOrDefault(c => c.UnitType == real.GetType());
                if (info != null) { list.Add(new ArmySlotViewModel(info, list.Count)); spent += info.Cost; }
            }
            OnPropertyChanged(isA ? nameof(ArmyABudgetText) : nameof(ArmyBBudgetText));
        }

        // ── Начать битву ──────────────────────────────────────────────────
        private void StartBattle()
        {
            Error = null;
            if (ArmyAUnits.Count == 0) { Error = "Армия А пуста!"; return; }
            if (ArmyBUnits.Count == 0) { Error = "Армия Б пуста!"; return; }

            try
            {
                var dictA = ArmyAUnits.GroupBy(s => s.Info.UnitType).ToDictionary(g => g.Key, g => g.Count());
                var dictB = ArmyBUnits.GroupBy(s => s.Info.UnitType).ToDictionary(g => g.Key, g => g.Count());

                var armyA     = App.GameService.CreateManualArmy(_budget, _armyAName, dictA);
                var armyB     = App.GameService.CreateManualArmy(_budget, _armyBName, dictB);
                var battlefield = App.GameService.StartBattle(armyA, armyB, SelectedFormation);

                App.Navigation.NavigateTo(new BattleViewModel(
                    battlefield, armyA, armyB, _preloadedRound, SelectedFormation));
            }
            catch (Exception ex) { Error = $"Ошибка запуска: {ex.Message}"; }
        }
    }
}
