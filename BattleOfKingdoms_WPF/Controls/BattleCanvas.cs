using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using BattleOfKingdoms.ViewModels;

namespace BattleOfKingdoms.Controls
{
    /// <summary>
    /// Поле боя: ночной фон + позиционирование юнитов.
    /// Использует Canvas как базовый класс для надёжного layout'а.
    /// </summary>
    public class BattleCanvas : Canvas
    {
        // ── Dependency Properties ─────────────────────────────────────────
        public static readonly DependencyProperty ArmyAUnitsProperty =
            DependencyProperty.Register(nameof(ArmyAUnits),
                typeof(ObservableCollection<UnitViewModel>), typeof(BattleCanvas),
                new FrameworkPropertyMetadata(null, OnArmyChanged));

        public static readonly DependencyProperty ArmyBUnitsProperty =
            DependencyProperty.Register(nameof(ArmyBUnits),
                typeof(ObservableCollection<UnitViewModel>), typeof(BattleCanvas),
                new FrameworkPropertyMetadata(null, OnArmyChanged));

        public static readonly DependencyProperty FormationTypeProperty =
            DependencyProperty.Register(nameof(FormationType), typeof(string), typeof(BattleCanvas),
                new FrameworkPropertyMetadata("BridgeFormation", OnFormationChanged));

        public ObservableCollection<UnitViewModel>? ArmyAUnits
        {
            get => (ObservableCollection<UnitViewModel>?)GetValue(ArmyAUnitsProperty);
            set => SetValue(ArmyAUnitsProperty, value);
        }
        public ObservableCollection<UnitViewModel>? ArmyBUnits
        {
            get => (ObservableCollection<UnitViewModel>?)GetValue(ArmyBUnitsProperty);
            set => SetValue(ArmyBUnitsProperty, value);
        }
        public string FormationType
        {
            get => (string)GetValue(FormationTypeProperty);
            set => SetValue(FormationTypeProperty, value);
        }

        // ── Внутреннее состояние ─────────────────────────────────────────
        // Отдельный канвас для фона (рисуется один раз)
        private readonly Canvas _bgCanvas = new() { IsHitTestVisible = false };
        private bool _bgDrawn;

        public BattleCanvas()
        {
            ClipToBounds = true;
            Children.Add(_bgCanvas);
            SizeChanged += (_, _) => { _bgDrawn = false; DrawBackground(); PositionSprites(); };
        }

        // ── Callbacks ─────────────────────────────────────────────────────
        private static void OnArmyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var bc = (BattleCanvas)d;
            if (e.OldValue is INotifyCollectionChanged oldC) oldC.CollectionChanged -= bc.OnCollectionChanged;
            if (e.NewValue is INotifyCollectionChanged newC) newC.CollectionChanged += bc.OnCollectionChanged;
            bc.Dispatcher.BeginInvoke(bc.RebuildAndPosition);
        }

        private static void OnFormationChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((BattleCanvas)d).Dispatcher.BeginInvoke(((BattleCanvas)d).PositionSprites);
        }

        private void OnCollectionChanged(object? s, NotifyCollectionChangedEventArgs e)
        {
            Dispatcher.BeginInvoke(RebuildAndPosition);
        }

        // ── Перестройка спрайтов ──────────────────────────────────────────
        private void RebuildAndPosition()
        {
            // Убираем все дочерние элементы кроме фона
            for (int i = Children.Count - 1; i >= 0; i--)
                if (Children[i] != _bgCanvas) Children.RemoveAt(i);

            if (ArmyAUnits == null || ArmyBUnits == null) return;

            foreach (var vm in ArmyAUnits)
            {
                var sprite = new UnitSpriteControl { UnitVm = vm, FacingRight = true };
                Children.Add(sprite);
            }
            foreach (var vm in ArmyBUnits)
            {
                var sprite = new UnitSpriteControl { UnitVm = vm, FacingRight = false };
                Children.Add(sprite);
            }

            PositionSprites();
        }

        private void PositionSprites()
        {
            double w = ActualWidth;
            double h = ActualHeight;
            if (w <= 0 || h <= 0 || ArmyAUnits == null || ArmyBUnits == null) return;

            // Пересобираем фон при первом рендере или смене размера
            if (!_bgDrawn) DrawBackground();

            double cx     = w / 2.0;
            double groundY = h * 0.62;   // верхняя кромка «моста»

            var armyA = new List<UnitViewModel>(ArmyAUnits);
            var armyB = new List<UnitViewModel>(ArmyBUnits);

            // Индекс первого спрайта (пропускаем _bgCanvas)
            int spriteStart = 1;

            switch (FormationType)
            {
                case "WallFormation":
                    PositionWall(armyA, armyB, cx, h, spriteStart);
                    break;
                case "WideBridgeFormation":
                    PositionWideBridge(armyA, armyB, cx, groundY, spriteStart);
                    break;
                default: // BridgeFormation
                    PositionNarrowBridge(armyA, armyB, cx, groundY, spriteStart);
                    break;
            }
        }

        // ── BridgeFormation ───────────────────────────────────────────────
        private void PositionNarrowBridge(List<UnitViewModel> a, List<UnitViewModel> b,
            double cx, double groundY, int baseIdx)
        {
            const double Gap  = 80;   // расстояние от центра до фронтового юнита каждой армии
            const double Step = 72;   // шаг между юнитами в колонне
            const double SprH = 80;   // высота спрайта

            int idx = baseIdx;
            for (int i = 0; i < a.Count; i++, idx++)
            {
                double x = cx - Gap - Step * i - 32;   // 32 = полширины спрайта
                double y = groundY - SprH;
                PlaceSprite(idx, x, y, a[i].IsDead);
            }
            for (int i = 0; i < b.Count; i++, idx++)
            {
                double x = cx + Gap + Step * i;
                double y = groundY - SprH;
                PlaceSprite(idx, x, y, b[i].IsDead);
            }
        }

        // ── WideBridgeFormation ───────────────────────────────────────────
        private void PositionWideBridge(List<UnitViewModel> a, List<UnitViewModel> b,
            double cx, double groundY, int baseIdx)
        {
            const double Gap  = 80;
            const double Step = 72;
            const double SprH = 75;
            const double LaneH = 58;
            double[] laneY = { groundY - SprH - LaneH, groundY - SprH, groundY - SprH + LaneH };

            int idx = baseIdx;
            for (int i = 0; i < a.Count; i++, idx++)
            {
                int lane = i % 3, depth = i / 3;
                PlaceSprite(idx, cx - Gap - Step * depth - 32, laneY[lane], a[i].IsDead);
            }
            for (int i = 0; i < b.Count; i++, idx++)
            {
                int lane = i % 3, depth = i / 3;
                PlaceSprite(idx, cx + Gap + Step * depth, laneY[lane], b[i].IsDead);
            }
        }

        // ── WallFormation ─────────────────────────────────────────────────
        private void PositionWall(List<UnitViewModel> a, List<UnitViewModel> b,
            double cx, double canvasH, int baseIdx)
        {
            const double Gap  = 75;
            const double SprW = 64;
            const double SprH = 78;
            const double MinGap = 4;

            int maxN = Math.Max(a.Count, b.Count);
            if (maxN == 0) return;

            // Вписываем все юниты в 88% высоты — чтобы все влезли при любом количестве
            double availH = canvasH * 0.88;
            double step   = maxN > 1 ? availH / maxN : SprH + MinGap;
            step          = Math.Max(step, MinGap + 20); // минимум 20px на юнит
            double totalH = step * maxN;
            double startY = (canvasH - totalH) / 2.0 + 4;

            // Добавляем пунктирную линию между армиями (рисуем здесь)
            DrawWallDivider(cx, canvasH);

            int idx = baseIdx;
            for (int i = 0; i < a.Count; i++, idx++)
            {
                double x = cx - Gap - SprW;
                double y = startY + step * i;
                PlaceSprite(idx, x, y, a[i].IsDead);
            }
            for (int i = 0; i < b.Count; i++, idx++)
            {
                double x = cx + Gap;
                double y = startY + step * i;
                PlaceSprite(idx, x, y, b[i].IsDead);
            }
        }

        private void DrawWallDivider(double cx, double h)
        {
            // Убираем старую разделительную линию если есть
            for (int i = Children.Count - 1; i >= 0; i--)
                if (Children[i] is Line { Tag: "divider" } l) Children.Remove(l);

            var line = new Line
            {
                X1 = cx, Y1 = h * 0.08, X2 = cx, Y2 = h * 0.95,
                Stroke = new SolidColorBrush(Color.FromRgb(0x5A, 0x44, 0x22)),
                StrokeThickness = 1,
                StrokeDashArray = new DoubleCollection { 4, 5 },
                Opacity = 0.5,
                IsHitTestVisible = false,
                Tag = "divider"
            };
            Children.Add(line);
        }

        private void PlaceSprite(int childIndex, double x, double y, bool isDead)
        {
            if (childIndex >= Children.Count) return;
            var el = Children[childIndex];
            Canvas.SetLeft(el, x);
            Canvas.SetTop(el, y);
            el.Opacity = isDead ? 0.3 : 1.0;
        }

        // ── Фон (ночная сцена) ─────────────────────────────────────────────
        private void DrawBackground()
        {
            _bgDrawn = true;
            _bgCanvas.Children.Clear();
            double w = ActualWidth, h = ActualHeight;
            if (w <= 0 || h <= 0) return;

            Canvas.SetLeft(_bgCanvas, 0); Canvas.SetTop(_bgCanvas, 0);
            _bgCanvas.Width = w; _bgCanvas.Height = h;

            // Небо
            var sky = new Rectangle
            {
                Width = w, Height = h,
                Fill = new LinearGradientBrush(
                    Color.FromRgb(0x07, 0x0A, 0x0E),
                    Color.FromRgb(0x14, 0x1A, 0x28), 90)
            };
            _bgCanvas.Children.Add(sky);

            // Горы
            AddMountain(0, h * 0.58, 150, h * 0.22);
            AddMountain(90, h * 0.58, 200, h * 0.30);
            AddMountain(260, h * 0.58, 180, h * 0.25);
            AddMountain(430, h * 0.58, 200, h * 0.22);
            AddMountain(600, h * 0.58, 220, h * 0.30);
            AddMountain(800, h * 0.58, 180, h * 0.23);
            AddMountain(940, h * 0.58, 200, h * 0.27);

            // Замок справа
            var castle = new Rectangle { Width = 90, Height = h * 0.32,
                Fill = new SolidColorBrush(Color.FromRgb(0x08, 0x0B, 0x10)) };
            Canvas.SetLeft(castle, w - 120); Canvas.SetTop(castle, h * 0.28);
            _bgCanvas.Children.Add(castle);

            // Луна
            var moon = new Ellipse { Width = 55, Height = 55,
                Fill = new SolidColorBrush(Color.FromRgb(0xF0, 0xEE, 0xD8)), Opacity = 0.9 };
            Canvas.SetLeft(moon, w * 0.62); Canvas.SetTop(moon, h * 0.06);
            _bgCanvas.Children.Add(moon);

            // Земля
            var ground = new Rectangle { Width = w, Height = h * 0.38,
                Fill = new SolidColorBrush(Color.FromRgb(0x1C, 0x1F, 0x28)) };
            Canvas.SetLeft(ground, 0); Canvas.SetTop(ground, h * 0.62);
            _bgCanvas.Children.Add(ground);

            // Мост/дорожка
            var bridge = new Rectangle { Width = w * 0.80, Height = h * 0.10,
                Fill = new SolidColorBrush(Color.FromRgb(0x28, 0x2C, 0x38)) };
            Canvas.SetLeft(bridge, w * 0.10); Canvas.SetTop(bridge, h * 0.55);
            _bgCanvas.Children.Add(bridge);

            // Флаг армии А (красный)
            AddFlag(w * 0.04, h * 0.48, Color.FromRgb(0x8B, 0x11, 0x11));
            // Флаг армии Б (синий)
            AddFlag(w * 0.92, h * 0.48, Color.FromRgb(0x11, 0x33, 0x88));
        }

        private void AddMountain(double x, double baseY, double width, double height)
        {
            var pts = new PointCollection
            {
                new Point(x, baseY),
                new Point(x + width / 2, baseY - height),
                new Point(x + width, baseY)
            };
            _bgCanvas.Children.Add(new Polygon
            {
                Points = pts,
                Fill   = new SolidColorBrush(Color.FromRgb(0x0A, 0x0D, 0x14)),
                Opacity = 0.9
            });
        }

        private void AddFlag(double x, double y, Color color)
        {
            _bgCanvas.Children.Add(new Line
            {
                X1 = x, Y1 = y, X2 = x, Y2 = y + 36,
                Stroke = new SolidColorBrush(Color.FromRgb(0x88, 0x66, 0x33)),
                StrokeThickness = 2
            });
            _bgCanvas.Children.Add(new Polygon
            {
                Points = new PointCollection { new(x, y), new(x + 22, y + 7), new(x, y + 16) },
                Fill   = new SolidColorBrush(color)
            });
        }
    }
}
