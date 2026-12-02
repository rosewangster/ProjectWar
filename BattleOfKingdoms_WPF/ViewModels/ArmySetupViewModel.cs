using System.Windows.Input;
using BattleOfKingdoms.Helpers;

namespace BattleOfKingdoms.ViewModels
{
    /// <summary>
    /// Экран настройки перед сборкой армий:
    /// имена обеих армий и бюджет (одинаковый для обеих).
    /// </summary>
    public class ArmySetupViewModel : BaseViewModel
    {
        private string _armyAName  = "Армия А";
        private string _armyBName  = "Армия Б";
        private int    _budget     = 500;
        private string _budgetText = "500";
        private string? _error;

        public string ArmyAName
        {
            get => _armyAName;
            set => Set(ref _armyAName, value);
        }
        public string ArmyBName
        {
            get => _armyBName;
            set => Set(ref _armyBName, value);
        }
        public string BudgetText
        {
            get => _budgetText;
            set
            {
                Set(ref _budgetText, value);
                if (int.TryParse(value, out int b) && b > 0 && b <= 10000)
                {
                    _budget  = b;
                    Error    = null;
                }
                else
                {
                    Error = "Бюджет должен быть от 1 до 10 000";
                }
            }
        }
        public string? Error
        {
            get => _error;
            set { Set(ref _error, value); OnPropertyChanged(nameof(HasError)); }
        }
        public bool HasError => !string.IsNullOrEmpty(_error);

        public ICommand StartCommand { get; }
        public ICommand BackCommand  { get; }

        public ArmySetupViewModel()
        {
            StartCommand = new RelayCommand(Start, () => !HasError);
            BackCommand  = new RelayCommand(() => App.Navigation.NavigateTo(new MainMenuViewModel()));
        }

        private void Start()
        {
            if (HasError) return;
            string nameA = string.IsNullOrWhiteSpace(ArmyAName) ? "Армия А" : ArmyAName.Trim();
            string nameB = string.IsNullOrWhiteSpace(ArmyBName) ? "Армия Б" : ArmyBName.Trim();
            App.Navigation.NavigateTo(
                new ArmyBuilderViewModel(nameA, nameB, _budget, null, null, 0, "BridgeFormation"));
        }
    }
}
