using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace BattleOfKingdoms.Helpers
{
    [ValueConversion(typeof(bool), typeof(Visibility))]
    public class BoolToVisibilityConverter : IValueConverter
    {
        public Visibility TrueValue  { get; set; } = Visibility.Visible;
        public Visibility FalseValue { get; set; } = Visibility.Collapsed;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is bool b && b ? TrueValue : FalseValue;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is Visibility v && v == TrueValue;
    }

    [ValueConversion(typeof(bool), typeof(Visibility))]
    public class InverseBoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is bool b && b ? Visibility.Collapsed : Visibility.Visible;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is Visibility v && v == Visibility.Collapsed;
    }

    /// <summary>
    /// HP ratio (0..1) → цвет полоски здоровья.
    /// </summary>
    public class HpRatioToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            double ratio = value is double d ? d : 1.0;
            if (ratio > 0.5) return new SolidColorBrush(Color.FromRgb(0x44, 0xBB, 0x55));  // зелёный
            if (ratio > 0.25) return new SolidColorBrush(Color.FromRgb(0xDD, 0xBB, 0x22)); // жёлтый
            return new SolidColorBrush(Color.FromRgb(0xCC, 0x33, 0x22));                    // красный
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => DependencyProperty.UnsetValue;
    }

    /// <summary>
    /// int / int → double (ratio 0..1), используется для HP bar Width.
    /// </summary>
    public class IntRatioConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 2) return 1.0;
            if (values[0] is int current && values[1] is int max && max > 0)
                return Math.Clamp((double)current / max, 0, 1);
            return 1.0;
        }
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => Array.Empty<object>();
    }

    /// <summary>
    /// Число → римские цифры (для номера раунда).
    /// </summary>
    public class IntToRomanConverter : IValueConverter
    {
        private static readonly (int Value, string Symbol)[] Table =
        {
            (1000,"M"),(900,"CM"),(500,"D"),(400,"CD"),(100,"C"),(90,"XC"),
            (50,"L"),(40,"XL"),(10,"X"),(9,"IX"),(5,"V"),(4,"IV"),(1,"I")
        };

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not int num || num <= 0) return "?";
            var result = "";
            foreach (var (val, sym) in Table)
                while (num >= val) { result += sym; num -= val; }
            return result;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => DependencyProperty.UnsetValue;
    }

    /// <summary>
    /// Конвертер типа построения → имя для отображения.
    /// </summary>
    public class FormationNameConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value?.ToString() switch
            {
                "BridgeFormation"     or "Узкий мост"              => "Узкий мост",
                "WideBridgeFormation" or "Широкий мост (3 бойца)"  => "Широкий мост · 3 бойца",
                "WallFormation"       or "Стенка на стенку"        => "Стенка на стенку",
                _ => value?.ToString() ?? ""
            };
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => DependencyProperty.UnsetValue;
    }

    /// <summary>
    /// bool → толщина рамки (для подсветки активного юнита).
    /// </summary>
    public class BoolToThicknessConverter : IValueConverter
    {
        public Thickness TrueValue  { get; set; } = new Thickness(2);
        public Thickness FalseValue { get; set; } = new Thickness(1);

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is bool b && b ? TrueValue : FalseValue;
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => DependencyProperty.UnsetValue;
    }

    /// <summary>
    /// bool → кисть для рамки (подсветка активной армии).
    /// </summary>
    public class BoolToBrushConverter : IValueConverter
    {
        public Brush TrueValue  { get; set; } = new SolidColorBrush(Color.FromRgb(0xC9, 0xA1, 0x4A));
        public Brush FalseValue { get; set; } = new SolidColorBrush(Color.FromRgb(0x3A, 0x34, 0x28));

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is bool b && b ? TrueValue : FalseValue;
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => DependencyProperty.UnsetValue;
    }
}
