using BattleOfKingdoms.Helpers;
using System.Windows.Input;

namespace BattleOfKingdoms.ViewModels
{
    public class MainMenuViewModel : BaseViewModel
    {
        public MainMenuViewModel()
        {
            NewGameCommand   = new RelayCommand(() => App.Navigation.NavigateTo(new ArmySetupViewModel()));
            LoadGameCommand  = new RelayCommand(() => App.Navigation.NavigateTo(new LoadGameViewModel()));
            SettingsCommand  = new RelayCommand(() => App.Navigation.NavigateTo(new SettingsViewModel()));
            ExitCommand      = new RelayCommand(() => System.Windows.Application.Current.Shutdown());
        }

        public ICommand NewGameCommand  { get; }
        public ICommand LoadGameCommand { get; }
        public ICommand SettingsCommand { get; }
        public ICommand ExitCommand     { get; }
    }
}
