using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace BattleOfKingdoms.Controls
{
    /// <summary>Карточка юнита в списке армии: номер, спрайт, имя/способность/статы, кнопка удалить.</summary>
    public class UnitListCard : Border
    {
        #region DependencyProperties
        public static readonly DependencyProperty SlotIndexProperty =
            DependencyProperty.Register(nameof(SlotIndex), typeof(int), typeof(UnitListCard), new PropertyMetadata(0, Rebuild));
        public static readonly DependencyProperty UnitNameProperty =
            DependencyProperty.Register(nameof(UnitName), typeof(string), typeof(UnitListCard), new PropertyMetadata("", Rebuild));
        public static readonly DependencyProperty AbilityProperty =
            DependencyProperty.Register(nameof(Ability), typeof(string), typeof(UnitListCard), new PropertyMetadata("", Rebuild));
        public static readonly DependencyProperty HpProperty =
            DependencyProperty.Register(nameof(Hp), typeof(int), typeof(UnitListCard), new PropertyMetadata(0, Rebuild));
        public static readonly DependencyProperty AtkProperty =
            DependencyProperty.Register(nameof(Atk), typeof(int), typeof(UnitListCard), new PropertyMetadata(0, Rebuild));
        public static readonly DependencyProperty DefProperty =
            DependencyProperty.Register(nameof(Def), typeof(int), typeof(UnitListCard), new PropertyMetadata(0, Rebuild));
        public static readonly DependencyProperty CostProperty =
            DependencyProperty.Register(nameof(Cost), typeof(int), typeof(UnitListCard), new PropertyMetadata(0, Rebuild));
        public static readonly DependencyProperty PowerProperty =
            DependencyProperty.Register(nameof(Power), typeof(int), typeof(UnitListCard), new PropertyMetadata(0, Rebuild));
        public static readonly DependencyProperty IsArmyAProperty =
            DependencyProperty.Register(nameof(IsArmyA), typeof(bool), typeof(UnitListCard), new PropertyMetadata(true, Rebuild));
        public static readonly DependencyProperty RemoveCommandProperty =
            DependencyProperty.Register(nameof(RemoveCommand), typeof(ICommand), typeof(UnitListCard), new PropertyMetadata(null, Rebuild));
        public static readonly DependencyProperty RemoveCommandParameterProperty =
            DependencyProperty.Register(nameof(RemoveCommandParameter), typeof(object), typeof(UnitListCard), new PropertyMetadata(null, Rebuild));

        public int    SlotIndex               { get => (int)   GetValue(SlotIndexProperty);              set => SetValue(SlotIndexProperty, value); }
        public string UnitName                { get => (string)GetValue(UnitNameProperty);               set => SetValue(UnitNameProperty, value); }
        public string Ability                 { get => (string)GetValue(AbilityProperty);                set => SetValue(AbilityProperty, value); }
        public int    Hp                      { get => (int)   GetValue(HpProperty);                     set => SetValue(HpProperty, value); }
        public int    Atk                     { get => (int)   GetValue(AtkProperty);                    set => SetValue(AtkProperty, value); }
        public int    Def                     { get => (int)   GetValue(DefProperty);                    set => SetValue(DefProperty, value); }
        public int    Cost                    { get => (int)   GetValue(CostProperty);                   set => SetValue(CostProperty, value); }
        public int    Power                   { get => (int)   GetValue(PowerProperty);                  set => SetValue(PowerProperty, value); }
        public bool   IsArmyA                 { get => (bool)  GetValue(IsArmyAProperty);                set => SetValue(IsArmyAProperty, value); }
        public ICommand? RemoveCommand        { get => (ICommand?)GetValue(RemoveCommandProperty);       set => SetValue(RemoveCommandProperty, value); }
        public object?   RemoveCommandParameter { get => GetValue(RemoveCommandParameterProperty);      set => SetValue(RemoveCommandParameterProperty, value); }
        #endregion

        private static void Rebuild(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((UnitListCard)d).Build();

        public UnitListCard() { Build(); }

        private void Build()
        {
            var gold  = Color.FromRgb(0xC9, 0xA1, 0x4A);
            var text  = Color.FromRgb(0xE8, 0xD9, 0xB0);
            var muted = Color.FromRgb(0x9A, 0x8B, 0x6A);
            var dark  = Color.FromRgb(0x12, 0x16, 0x1E);
            var accentColor = IsArmyA
                ? Color.FromRgb(0x6A, 0x55, 0x30)   // золото для армии А
                : Color.FromRgb(0x2A, 0x4A, 0x70);   // синий для армии Б

            Background      = new SolidColorBrush(Color.FromRgb(0x14, 0x18, 0x22));
            BorderBrush     = new SolidColorBrush(Color.FromRgb(0x2A, 0x26, 0x1E));
            BorderThickness = new Thickness(1);
            Margin          = new Thickness(0, 0, 0, 4);

            // Цветная полоса слева (армия А = золото, Б = синяя)
            var accentBar = new Border
            {
                Width = 3,
                Background = new SolidColorBrush(accentColor),
                HorizontalAlignment = HorizontalAlignment.Left
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(28) });  // номер
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(56) });  // спрайт
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // инфо
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(28) });  // кнопка

            // Номер
            var numBlock = new TextBlock
            {
                Text = $"№{SlotIndex + 1}",
                FontSize = 9, Foreground = new SolidColorBrush(muted),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(4, 0, 0, 0)
            };
            Grid.SetColumn(numBlock, 0);

            // Спрайт
            var spriteBg = new Border
            {
                Width = 52, Height = 64,
                Background = new SolidColorBrush(dark),
                BorderBrush = new SolidColorBrush(Color.FromRgb(0x2A, 0x26, 0x1E)),
                BorderThickness = new Thickness(1),
                ClipToBounds = true,
                Margin = new Thickness(2, 4, 6, 4),
                VerticalAlignment = VerticalAlignment.Center
            };
            var sc = new Canvas { Width = 64, Height = 84 };
            UnitSpritePainter.Draw(sc, UnitName);
            // Scale down the 64x84 sprite to fit 52x64
            var scaleGroup = new System.Windows.Media.TransformGroup();
            scaleGroup.Children.Add(new System.Windows.Media.ScaleTransform(0.78, 0.76));
            sc.RenderTransform = scaleGroup;
            spriteBg.Child = sc;
            Grid.SetColumn(spriteBg, 1);

            // Инфо
            var info = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 4, 4, 4) };
            info.Children.Add(new TextBlock
            {
                Text = UnitName, FontSize = 12, FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(text), TextWrapping = TextWrapping.Wrap
            });
            if (!string.IsNullOrEmpty(Ability))
                info.Children.Add(new TextBlock
                {
                    Text = $"★ {Ability}", FontSize = 10,
                    Foreground = new SolidColorBrush(gold), Margin = new Thickness(0, 1, 0, 1)
                });
            string stats = $"HP {Hp}  ·  ATK {Atk}  ·  DEF {Def}";
            if (Power > 0) stats += $"  ·  PWR {Power}";
            info.Children.Add(new TextBlock
            {
                Text = stats, FontSize = 10,
                Foreground = new SolidColorBrush(muted)
            });
            Grid.SetColumn(info, 2);

            // Кнопка удаления
            var btn = new Button
            {
                Content = "✕", Background = Brushes.Transparent,
                Foreground = new SolidColorBrush(Color.FromRgb(0x5A, 0x52, 0x48)),
                BorderThickness = new Thickness(0), FontSize = 14,
                Cursor = Cursors.Hand,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Padding = new Thickness(2, 0, 2, 0)
            };
            btn.MouseEnter += (_, _) => btn.Foreground = Brushes.OrangeRed;
            btn.MouseLeave += (_, _) => btn.Foreground = new SolidColorBrush(Color.FromRgb(0x5A, 0x52, 0x48));
            BindingOperations.SetBinding(btn, Button.CommandProperty,
                new Binding(nameof(RemoveCommand)) { Source = this });
            BindingOperations.SetBinding(btn, Button.CommandParameterProperty,
                new Binding(nameof(RemoveCommandParameter)) { Source = this });
            Grid.SetColumn(btn, 3);

            grid.Children.Add(numBlock);
            grid.Children.Add(spriteBg);
            grid.Children.Add(info);
            grid.Children.Add(btn);

            // Overlay цветной полосы
            var outerGrid = new Grid();
            outerGrid.Children.Add(grid);
            outerGrid.Children.Add(accentBar);
            Child = outerGrid;
        }
    }
}
