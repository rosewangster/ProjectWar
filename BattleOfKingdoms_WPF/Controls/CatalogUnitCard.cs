using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using BattleOfKingdoms.ViewModels;

namespace BattleOfKingdoms.Controls
{
    /// <summary>Карточка в центральном каталоге: большой спрайт слева, инфо справа, кнопки снизу.</summary>
    public class CatalogUnitCard : Border
    {
        public static readonly DependencyProperty UnitInfoProperty =
            DependencyProperty.Register(nameof(UnitInfo), typeof(UnitTypeInfo), typeof(CatalogUnitCard),
                new PropertyMetadata(null, (d, _) => ((CatalogUnitCard)d).Build()));
        public static readonly DependencyProperty AddToArmyACommandProperty =
            DependencyProperty.Register(nameof(AddToArmyACommand), typeof(ICommand), typeof(CatalogUnitCard),
                new PropertyMetadata(null, (d, _) => ((CatalogUnitCard)d).Build()));
        public static readonly DependencyProperty AddToArmyBCommandProperty =
            DependencyProperty.Register(nameof(AddToArmyBCommand), typeof(ICommand), typeof(CatalogUnitCard),
                new PropertyMetadata(null, (d, _) => ((CatalogUnitCard)d).Build()));

        public UnitTypeInfo? UnitInfo          { get => (UnitTypeInfo?)GetValue(UnitInfoProperty);          set => SetValue(UnitInfoProperty, value); }
        public ICommand?     AddToArmyACommand { get => (ICommand?)GetValue(AddToArmyACommandProperty);     set => SetValue(AddToArmyACommandProperty, value); }
        public ICommand?     AddToArmyBCommand { get => (ICommand?)GetValue(AddToArmyBCommandProperty);     set => SetValue(AddToArmyBCommandProperty, value); }

        public CatalogUnitCard() { Build(); }

        private void Build()
        {
            var info = UnitInfo;
            if (info == null) { Child = null; return; }

            var gold   = Color.FromRgb(0xC9, 0xA1, 0x4A);
            var dark   = Color.FromRgb(0x12, 0x16, 0x1E);
            var border = Color.FromRgb(0x3A, 0x34, 0x28);
            var text   = Color.FromRgb(0xE8, 0xD9, 0xB0);
            var muted  = Color.FromRgb(0x9A, 0x8B, 0x6A);

            Background      = new SolidColorBrush(Color.FromRgb(0x14, 0x18, 0x22));
            BorderBrush     = new SolidColorBrush(border);
            BorderThickness = new Thickness(1);
            Padding         = new Thickness(0);
            Cursor          = Cursors.Hand;
            MouseEnter += (_, _) => BorderBrush = new SolidColorBrush(Color.FromRgb(0x6A, 0x55, 0x30));
            MouseLeave += (_, _) => BorderBrush = new SolidColorBrush(border);

            var root = new Grid();
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // ── Верхняя часть: спрайт + инфо ────────────────────────────
            var top = new Grid { Margin = new Thickness(10, 10, 10, 6) };
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(72) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Спрайт
            var spriteBorder = new Border
            {
                Width = 72, Height = 90,
                Background = new SolidColorBrush(dark),
                BorderBrush = new SolidColorBrush(Color.FromRgb(0x2A, 0x26, 0x1E)),
                BorderThickness = new Thickness(1),
                ClipToBounds = true
            };
            var spriteCanvas = new Canvas { Width = 64, Height = 84 };
            UnitSpritePainter.Draw(spriteCanvas, info.Name);
            // Центрируем канвас в бордере
            var spriteCont = new Grid();
            spriteCont.Children.Add(spriteCanvas);
            spriteBorder.Child = spriteCont;
            Grid.SetColumn(spriteBorder, 0);

            // Инфо (справа от спрайта)
            var infoPanel = new StackPanel { Margin = new Thickness(10, 4, 0, 0), VerticalAlignment = VerticalAlignment.Top };

            infoPanel.Children.Add(new TextBlock
            {
                Text = info.Name, FontSize = 12, FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(text),
                TextWrapping = TextWrapping.Wrap, LineHeight = 15
            });

            if (!string.IsNullOrEmpty(info.Ability))
                infoPanel.Children.Add(new TextBlock
                {
                    Text = $"★ {info.Ability}", FontSize = 10,
                    Foreground = new SolidColorBrush(gold),
                    Margin = new Thickness(0, 3, 0, 3)
                });

            // Статы: HP / ATK / DEF
            var statsPanel = new StackPanel { Margin = new Thickness(0, 2, 0, 0) };
            void AddStat(string label, int val, Color col)
            {
                statsPanel.Children.Add(new TextBlock
                {
                    Inlines = {
                        new System.Windows.Documents.Run(label + " ") { Foreground = new SolidColorBrush(muted) },
                        new System.Windows.Documents.Run(val.ToString()) { Foreground = new SolidColorBrush(col), FontWeight = FontWeights.SemiBold }
                    },
                    FontSize = 10
                });
            }
            AddStat("HP",  info.Hp,  Color.FromRgb(0x44, 0xBB, 0x55));
            AddStat("ATK", info.Atk, Color.FromRgb(0xCC, 0x55, 0x33));
            AddStat("DEF", info.Def, Color.FromRgb(0x44, 0x88, 0xFF));
            if (info.Power > 0)
                AddStat("PWR", info.Power, Color.FromRgb(0xBB, 0x44, 0xFF));
            infoPanel.Children.Add(statsPanel);

            Grid.SetColumn(infoPanel, 1);
            top.Children.Add(spriteBorder);
            top.Children.Add(infoPanel);
            Grid.SetRow(top, 0);
            root.Children.Add(top);

            // ── Нижняя часть: стоимость + кнопки ────────────────────────
            var bottom = new Grid { Margin = new Thickness(10, 0, 10, 10) };
            bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Стоимость
            var costBadge = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0x2A, 0x20, 0x0A)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(0x6A, 0x55, 0x30)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(8, 4, 8, 4),
                CornerRadius = new CornerRadius(2),
                Margin = new Thickness(0, 0, 8, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Child = new TextBlock
                {
                    Text = $"★ {info.Cost}", FontSize = 11,
                    Foreground = new SolidColorBrush(gold), FontWeight = FontWeights.Bold
                }
            };
            Grid.SetColumn(costBadge, 0);

            var btnA = MakeBtn("+ В армию А", true);
            BindingOperations.SetBinding(btnA, Button.CommandProperty,
                new Binding(nameof(AddToArmyACommand)) { Source = this });
            btnA.CommandParameter = info;
            Grid.SetColumn(btnA, 1);

            var btnB = MakeBtn("+ В армию Б", false);
            BindingOperations.SetBinding(btnB, Button.CommandProperty,
                new Binding(nameof(AddToArmyBCommand)) { Source = this });
            btnB.CommandParameter = info;
            Grid.SetColumn(btnB, 2);

            bottom.Children.Add(costBadge);
            bottom.Children.Add(btnA);
            bottom.Children.Add(btnB);
            Grid.SetRow(bottom, 1);
            root.Children.Add(bottom);

            Child = root;
        }

        private static Button MakeBtn(string label, bool isA)
        {
            var fg = isA ? Color.FromRgb(0xC9, 0xA1, 0x4A) : Color.FromRgb(0x6A, 0x9E, 0xD8);
            var br = isA ? Color.FromRgb(0x55, 0x44, 0x20) : Color.FromRgb(0x2A, 0x4A, 0x70);
            var btn = new Button
            {
                Content = label, Background = Brushes.Transparent,
                Foreground = new SolidColorBrush(fg), BorderBrush = new SolidColorBrush(br),
                BorderThickness = new Thickness(1), FontSize = 10,
                Padding = new Thickness(4, 6, 4, 6), Margin = new Thickness(isA ? 0 : 4, 0, 0, 0),
                Cursor = Cursors.Hand, HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Center
            };
            btn.MouseEnter += (_, _) => btn.Background = new SolidColorBrush(
                isA ? Color.FromRgb(0x44, 0x34, 0x10) : Color.FromRgb(0x14, 0x2A, 0x44));
            btn.MouseLeave += (_, _) => btn.Background = Brushes.Transparent;
            return btn;
        }
    }
}
