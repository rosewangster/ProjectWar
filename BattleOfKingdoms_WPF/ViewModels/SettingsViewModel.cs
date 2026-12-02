using System.Windows.Input;
using BattleOfKingdoms.Helpers;
using project_war.Engine;

namespace BattleOfKingdoms.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        // Напрямую работаем с синглтоном ConfigurationManager
        private static ConfigurationManager Cfg => ConfigurationManager.Instance;

        public bool DamageLogging
        {
            get => Cfg.IsDamageLoggingEnabled;
            set { Cfg.IsDamageLoggingEnabled = value; OnPropertyChanged(); }
        }

        public bool DeathSound
        {
            get => Cfg.IsDeathBeepEnabled;
            set { Cfg.IsDeathBeepEnabled = value; OnPropertyChanged(); }
        }

        private bool _allSounds = true;
        public bool AllSounds
        {
            get => _allSounds;
            set { Set(ref _allSounds, value); Cfg.IsDeathBeepEnabled = value; OnPropertyChanged(nameof(DeathSound)); }
        }

        private bool _fullscreen;
        public bool Fullscreen
        {
            get => _fullscreen;
            set
            {
                Set(ref _fullscreen, value);
                var w = System.Windows.Application.Current.MainWindow;
                if (w != null)
                    w.WindowState = value
                        ? System.Windows.WindowState.Maximized
                        : System.Windows.WindowState.Normal;
            }
        }

        public string SavedGamesDir
        {
            get => Cfg.SavedGamesDirectory;
            set { Cfg.SavedGamesDirectory = value; OnPropertyChanged(); }
        }

        public ICommand BackCommand { get; }

        public SettingsViewModel()
        {
            BackCommand = new RelayCommand(() => App.Navigation.NavigateTo(new MainMenuViewModel()));
        }
    }
}
