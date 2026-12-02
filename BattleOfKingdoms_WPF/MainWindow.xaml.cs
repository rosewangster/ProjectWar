using System;
using System.Windows;
using System.Windows.Input;
using BattleOfKingdoms.ViewModels;

namespace BattleOfKingdoms
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Подписываемся на изменения текущей ViewModel от NavigationService
            App.Navigation.CurrentViewModelChanged += OnCurrentViewModelChanged;

            // Начальный экран — главное меню
            DataContext = new MainMenuViewModel();

            // Обновляем заголовок тайтлбара при смене экрана
            StateChanged += (_, _) => UpdateRestoreButton();
        }

        private void OnCurrentViewModelChanged(BaseViewModel? vm)
        {
            Dispatcher.BeginInvoke(() =>
            {
                DataContext = vm;

                // Обновляем текст тайтлбара
                TitleLabel.Text = vm switch
                {
                    MainMenuViewModel  => "BATTLE OF KINGDOMS",
                    ArmyBuilderViewModel => "ПОСТРОЕНИЕ АРМИЙ",
                    BattleViewModel b  => $"ПОЛЕ БОЯ · РАУНД {b.RoundNumber} · {b.FormationDisplayName.ToUpper()}",
                    LoadGameViewModel  => "ЗАГРУЗКА СОХРАНЕНИЯ",
                    SettingsViewModel  => "НАСТРОЙКИ",
                    _                  => "BATTLE OF KINGDOMS"
                };

                // Подписываемся на изменение номера раунда для BattleViewModel
                if (vm is BattleViewModel bvm)
                {
                    bvm.PropertyChanged += (_, args) =>
                    {
                        if (args.PropertyName is nameof(BattleViewModel.RoundNumber)
                                              or nameof(BattleViewModel.FormationDisplayName))
                        {
                            Dispatcher.BeginInvoke(() =>
                                TitleLabel.Text = $"ПОЛЕ БОЯ · РАУНД {bvm.RoundNumber} · {bvm.FormationDisplayName.ToUpper()}");
                        }
                    };
                }
            });
        }

        // ── Управление окном ──────────────────────────────────────────────
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
                ToggleMaximize();
            else
                DragMove();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e) =>
            WindowState = WindowState.Minimized;

        private void RestoreButton_Click(object sender, RoutedEventArgs e) =>
            ToggleMaximize();

        private void CloseButton_Click(object sender, RoutedEventArgs e) =>
            Close();

        private void ToggleMaximize()
        {
            WindowState = WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
        }

        private void UpdateRestoreButton()
        {
            RestoreBtn.Content = WindowState == WindowState.Maximized
                ? "❐ ВОССТ."
                : "□ ОКНО";
        }

        protected override void OnClosed(EventArgs e)
        {
            App.Navigation.CurrentViewModelChanged -= OnCurrentViewModelChanged;
            base.OnClosed(e);
        }
    }
}
