using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BattleOfKingdoms.Helpers
{
    /// <summary>
    /// Конвертер: bool → Style.
    /// ConverterParameter = "StyleTrue|StyleFalse"
    /// Пример: {Binding IsNarrowBridge, Converter={x:Static helpers:StyleSelector.Instance},
    ///          ConverterParameter='FormationTabButtonActive|FormationTabButton'}
    /// </summary>
    public class StyleSelector : IValueConverter
    {
        public static readonly StyleSelector Instance = new();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool flag = value is bool b && b;
            string param = parameter?.ToString() ?? "|";
            var parts = param.Split('|');
            string key = flag ? parts[0] : (parts.Length > 1 ? parts[1] : parts[0]);

            return Application.Current.TryFindResource(key)
                   ?? DependencyProperty.UnsetValue;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => DependencyProperty.UnsetValue;
    }
}
