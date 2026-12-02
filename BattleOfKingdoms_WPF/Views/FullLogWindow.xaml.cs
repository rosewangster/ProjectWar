using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using BattleOfKingdoms.ViewModels;

namespace BattleOfKingdoms.Views
{
    public partial class FullLogWindow : Window
    {
        public FullLogWindow(IList<BattleLogEntry> entries)
        {
            InitializeComponent();
            LogList.ItemsSource = entries;
            Loaded += (_, _) => LogScroll.ScrollToEnd();
        }

        private void Close_Click(object s, RoutedEventArgs e) => Close();
        private void Title_MouseDown(object s, MouseButtonEventArgs e) => DragMove();
        private void Window_KeyDown(object s, KeyEventArgs e)
        { if (e.Key == Key.Escape) Close(); }
    }
}
