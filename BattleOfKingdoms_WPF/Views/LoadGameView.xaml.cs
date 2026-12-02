using System.Windows;
using System.Windows.Controls;
using BattleOfKingdoms.ViewModels;

namespace BattleOfKingdoms.Views
{
    public partial class LoadGameView : UserControl
    {
        public LoadGameView() { InitializeComponent(); }

        private void LoadSave_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is SaveFileViewModel save && DataContext is LoadGameViewModel vm)
                vm.LoadSaveCommand.Execute(save);
        }
        private void DeleteSave_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is SaveFileViewModel save && DataContext is LoadGameViewModel vm)
                vm.DeleteSaveCommand.Execute(save);
        }
    }
}
