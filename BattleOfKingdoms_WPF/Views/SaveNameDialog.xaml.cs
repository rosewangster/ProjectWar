using System;
using System.IO;
using System.Windows;

namespace BattleOfKingdoms.Views
{
    public partial class SaveNameDialog : Window
    {
        public string ChosenName { get; private set; } = "";

        public SaveNameDialog(string suggested)
        {
            InitializeComponent();
            NameBox.Text   = suggested;
            NameBox.Focus();
            NameBox.SelectAll();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string raw = NameBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(raw)) raw = $"save_{DateTime.Now:yyyyMMdd_HHmmss}";
            foreach (char ch in Path.GetInvalidFileNameChars()) raw = raw.Replace(ch, '_');
            if (!raw.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) raw += ".json";
            ChosenName   = raw;
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
            => DialogResult = false;
    }
}
