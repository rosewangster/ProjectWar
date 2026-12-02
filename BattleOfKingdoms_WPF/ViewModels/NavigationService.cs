using System;

namespace BattleOfKingdoms.ViewModels
{
    /// <summary>
    /// Сервис навигации между экранами.
    /// MainWindow подписывается на CurrentViewModelChanged и обновляет ContentControl.
    /// </summary>
    public class NavigationService
    {
        private BaseViewModel? _currentViewModel;

        public BaseViewModel? CurrentViewModel
        {
            get => _currentViewModel;
            private set
            {
                if (ReferenceEquals(_currentViewModel, value)) return;
                _currentViewModel = value;
                CurrentViewModelChanged?.Invoke(value);
            }
        }

        public event Action<BaseViewModel?>? CurrentViewModelChanged;

        public void NavigateTo(BaseViewModel viewModel)
        {
            CurrentViewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        }
    }
}
