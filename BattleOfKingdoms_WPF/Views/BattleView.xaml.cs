using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using BattleOfKingdoms.ViewModels;

namespace BattleOfKingdoms.Views
{
    public partial class BattleView : UserControl
    {
        public BattleView()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            DataContextChanged += OnDataContextChanged;
        }

        private void OnLoaded(object s, RoutedEventArgs e)
        {
            Focus();
            UpdateFormationTabs();
        }

        private void OnDataContextChanged(object s, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is BattleViewModel vm)
            {
                vm.EventLog.CollectionChanged += (_, _) => ScrollLogToBottom();
                vm.PropertyChanged += (_, args) =>
                {
                    if (args.PropertyName == nameof(BattleViewModel.FormationType))
                        Dispatcher.BeginInvoke(UpdateFormationTabs);
                };
            }
            Dispatcher.BeginInvoke(UpdateFormationTabs);
        }

        // ── Клавиатура ─────────────────────────────────────────────────────
        private void UserControl_KeyDown(object sender, KeyEventArgs e)
        {
            if (DataContext is not BattleViewModel vm) return;
            switch (e.Key)
            {
                case Key.Space:  vm.NextTurnCommand.Execute(null);          e.Handled = true; break;
                case Key.A:      vm.AutoBattleCommand.Execute(null);        e.Handled = true; break;
                case Key.Z:      vm.UndoCommand.Execute(null);              e.Handled = true; break;
                case Key.Y:      vm.RedoCommand.Execute(null);              e.Handled = true; break;
                case Key.S:      vm.SaveCommand.Execute(null);              e.Handled = true; break;
                case Key.F:      vm.OpenFormationPickerCmd.Execute(null);   e.Handled = true; break;
                case Key.Escape:
                    if (vm.ShowFormationPicker) vm.ShowFormationPicker = false;
                    else vm.BackToMenuCommand.Execute(null);
                    e.Handled = true;
                    break;
            }
        }

        private void CloseFormationPicker_Click(object s, RoutedEventArgs e)
        {
            if (DataContext is BattleViewModel vm) vm.ShowFormationPicker = false;
        }

        // ── Индикаторы построения (не кнопки — только визуал) ─────────────
        private void UpdateFormationTabs()
        {
            if (DataContext is not BattleViewModel vm) return;

            var activeBg     = (Brush)FindResource("BackgroundSurfaceBrush");
            var inactiveBg   = (Brush)FindResource("BackgroundMidBrush");
            var activeBorder = (Brush)FindResource("GoldBrush");
            var inactBorder  = (Brush)FindResource("BorderBrush");
            var goldText     = (Brush)FindResource("GoldBrush");
            var dimText      = (Brush)FindResource("TextSecondaryBrush");

            SetTabStyle(NarrowTab, vm.FormationType == "BridgeFormation",     activeBg, inactiveBg, activeBorder, inactBorder, goldText, dimText);
            SetTabStyle(WideTab,   vm.FormationType == "WideBridgeFormation", activeBg, inactiveBg, activeBorder, inactBorder, goldText, dimText);
            SetTabStyle(WallTab,   vm.FormationType == "WallFormation",       activeBg, inactiveBg, activeBorder, inactBorder, goldText, dimText);
        }

        private static void SetTabStyle(Border tab, bool isActive,
            Brush activeBg, Brush inactiveBg,
            Brush activeBorder, Brush inactiveBorder,
            Brush goldText, Brush dimText)
        {
            tab.Background   = isActive ? activeBg : inactiveBg;
            tab.BorderBrush  = isActive ? activeBorder : inactiveBorder;
            tab.BorderThickness = new Thickness(1);
            if (tab.Child is TextBlock tb)
                tb.Foreground = isActive ? goldText : dimText;
        }

        private void ScrollLogToBottom()
        {
            Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Loaded,
                () => LogScroll?.ScrollToEnd());
        }
    }
}
