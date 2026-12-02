using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using BattleOfKingdoms.ViewModels;

namespace BattleOfKingdoms.Views
{
    public partial class ArmyBuilderView : UserControl
    {
        public ArmyBuilderView()
        {
            InitializeComponent();
            DataContextChanged += OnDataContextChanged;
            Loaded += (_, _) => UpdateFormationTabs();
        }

        private void OnDataContextChanged(object s, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is ArmyBuilderViewModel vm)
                vm.PropertyChanged += (_, args) =>
                {
                    if (args.PropertyName == nameof(ArmyBuilderViewModel.SelectedFormation)
                     || args.PropertyName == nameof(ArmyBuilderViewModel.IsNarrowBridge)
                     || args.PropertyName == nameof(ArmyBuilderViewModel.IsWideBridge)
                     || args.PropertyName == nameof(ArmyBuilderViewModel.IsWall))
                        Dispatcher.BeginInvoke(UpdateFormationTabs);
                };
            Dispatcher.BeginInvoke(UpdateFormationTabs);
        }

        /// <summary>
        /// Подсвечивает кнопку активного построения золотом,
        /// остальные — приглушённым цветом.
        /// </summary>
        private void UpdateFormationTabs()
        {
            if (DataContext is not ArmyBuilderViewModel vm) return;

            SetTabActive(NarrowBridgeBtn,   vm.IsNarrowBridge);
            SetTabActive(WideBridgeBtn,     vm.IsWideBridge);
            SetTabActive(WallFormationBtn,  vm.IsWall);
        }

        private static void SetTabActive(Button? btn, bool isActive)
        {
            if (btn == null) return;

            if (isActive)
            {
                btn.Background   = new SolidColorBrush(Color.FromRgb(0x2A, 0x24, 0x14));
                btn.BorderBrush  = new SolidColorBrush(Color.FromRgb(0xC9, 0xA1, 0x4A));
                btn.Foreground   = new SolidColorBrush(Color.FromRgb(0xC9, 0xA1, 0x4A));
            }
            else
            {
                btn.Background   = System.Windows.Media.Brushes.Transparent;
                btn.BorderBrush  = new SolidColorBrush(Color.FromRgb(0x3A, 0x34, 0x28));
                btn.Foreground   = new SolidColorBrush(Color.FromRgb(0x9A, 0x8B, 0x6A));
            }
        }
    }
}
