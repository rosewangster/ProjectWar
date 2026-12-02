using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;
using BattleOfKingdoms.Helpers;
using project_war.Engine;

namespace BattleOfKingdoms.ViewModels
{
    public class SaveFileViewModel : BaseViewModel
    {
        public string FileName      { get; init; } = "";
        public string FilePath      { get; init; } = "";
        public string ArmyAName     { get; init; } = "";
        public string ArmyBName     { get; init; } = "";
        public int    ArmyACount    { get; init; }
        public int    ArmyBCount    { get; init; }
        public int    Round         { get; init; }
        public string Formation     { get; init; } = "";
        public string SaveDate      { get; init; } = "";
        public bool   HasError      { get; init; }
        public string ErrorText     { get; init; } = "";

        public string FormationDisplay => Formation switch
        {
            "BridgeFormation"     => "Узкий мост",
            "WideBridgeFormation" => "Широкий мост",
            "WallFormation"       => "Стенка на стенку",
            _                    => Formation
        };
        public string RoundLabel => $"РАУНД {Round}";
    }

    public class LoadGameViewModel : BaseViewModel
    {
        private string? _statusMessage;
        private string  _currentDir = "";

        public ObservableCollection<SaveFileViewModel> SaveFiles { get; } = new();
        public string? StatusMessage { get => _statusMessage; private set { Set(ref _statusMessage, value); OnPropertyChanged(nameof(HasStatus)); } }
        public bool    HasStatus     => !string.IsNullOrEmpty(_statusMessage);
        public string  SaveCount     => $"{SaveFiles.Count} сохранений";
        public string  CurrentDir    { get => _currentDir; private set => Set(ref _currentDir, value); }

        public ICommand LoadSaveCommand   { get; }
        public ICommand DeleteSaveCommand { get; }
        public ICommand RefreshCommand    { get; }
        public ICommand BackCommand       { get; }

        public LoadGameViewModel()
        {
            LoadSaveCommand   = new RelayCommand<SaveFileViewModel>(LoadSave);
            DeleteSaveCommand = new RelayCommand<SaveFileViewModel>(DeleteSave);
            RefreshCommand    = new RelayCommand(LoadSaveList);
            BackCommand       = new RelayCommand(() => App.Navigation.NavigateTo(new MainMenuViewModel()));
            LoadSaveList();
        }

        private void LoadSaveList()
        {
            SaveFiles.Clear();
            StatusMessage = null;

            // Используем директорию из ConfigurationManager (настраивается в App.xaml.cs)
            string dir = ConfigurationManager.Instance.SavedGamesDirectory;
            CurrentDir = TryMakeRelative(dir);

            if (!Directory.Exists(dir))
            {
                try { Directory.CreateDirectory(dir); } catch { }
                StatusMessage = $"Папка сохранений пуста. Путь: {dir}";
                OnPropertyChanged(nameof(SaveCount));
                return;
            }

            var files = Directory.GetFiles(dir, "*.json");
            if (files.Length == 0)
            {
                StatusMessage = "Нет сохранений.";
                OnPropertyChanged(nameof(SaveCount));
                return;
            }

            // Загружаем каждый файл — показываем ошибку на карточке, не глотаем молча
            foreach (var path in files)
            {
                var fi = new FileInfo(path);
                try
                {
                    // Используем GameService.LoadGame — тот же метод, что и в оригинальном коде
                    var (armyA, armyB, round, formation) = App.GameService.LoadGame(path);
                    SaveFiles.Add(new SaveFileViewModel
                    {
                        FileName  = fi.Name,
                        FilePath  = path,
                        ArmyAName = armyA.Name,
                        ArmyBName = armyB.Name,
                        ArmyACount= armyA.Units.Count,
                        ArmyBCount= armyB.Units.Count,
                        Round     = round,
                        Formation = formation,
                        SaveDate  = fi.LastWriteTime.ToString("dd.MM.yyyy HH:mm"),
                    });
                }
                catch (Exception ex)
                {
                    // Показываем карточку с ошибкой — пользователь видит, что файл повреждён
                    SaveFiles.Add(new SaveFileViewModel
                    {
                        FileName = fi.Name,
                        FilePath = path,
                        SaveDate = fi.LastWriteTime.ToString("dd.MM.yyyy HH:mm"),
                        HasError = true,
                        ErrorText = $"Ошибка: {ex.Message}",
                    });
                }
            }
            OnPropertyChanged(nameof(SaveCount));
        }

        private void LoadSave(SaveFileViewModel? save)
        {
            if (save == null || save.HasError) return;
            try
            {
                // Загружаем через GameService (оригинальный код), сразу стартуем бой
                var (armyA, armyB, round, formation) = App.GameService.LoadGame(save.FilePath);
                var battlefield = App.GameService.StartBattle(armyA, armyB, formation);
                App.Navigation.NavigateTo(new BattleViewModel(battlefield, armyA, armyB, round, formation));
            }
            catch (Exception ex) { StatusMessage = $"Не удалось загрузить: {ex.Message}"; }
        }

        private void DeleteSave(SaveFileViewModel? save)
        {
            if (save == null) return;
            try { File.Delete(save.FilePath); SaveFiles.Remove(save); OnPropertyChanged(nameof(SaveCount)); }
            catch (Exception ex) { StatusMessage = $"Ошибка удаления: {ex.Message}"; }
        }

        /// <summary>Пытается сделать путь относительным для показа в UI.</summary>
        private static string TryMakeRelative(string path)
        {
            try
            {
                var rel = Path.GetRelativePath(Directory.GetCurrentDirectory(), path);
                return rel.Length < path.Length ? $"./{rel.Replace('\\', '/')}/" : path;
            }
            catch { return path; }
        }
    }
}
