using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace BattleOfKingdoms.Controls
{
    /// <summary>
    /// Декоративный Canvas для главного меню — показывает ночное поле боя
    /// с юнитами, HP-барами и баффами
    /// </summary>
    public class MenuBattlefieldPreview : Canvas
    {
        private readonly DispatcherTimer _blinkTimer;
        private int _blinkTick;

        // Данные "сцены": имя юнита, HP, maxHP, баффы, активен?
        private readonly (string name, int hp, int maxHp, string[] buffs, bool active)[] _scene =
        {
            ("Лёгкий пехотинец",   60,  60,  new string[0],           false),
            ("Тяжёлый пехотинец",  85, 120,  new[]{"Щит","Конь"},     true),
            ("Гуляй-город",       200, 200,  new string[0],           false),
            ("Тяжёлый пехотинец", 105, 120,  new[]{"Шлем"},           false),
            ("Тяжёлый пехотинец",  62, 120,  new[]{"Шлем"},           false),
            ("Лучник",             45,  50,  new string[0],           false),
        };

        public MenuBattlefieldPreview()
        {
            ClipToBounds = true;
            // Мигание активного юнита
            _blinkTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(800) };
            _blinkTimer.Tick += (_, _) => { _blinkTick++; InvalidateVisual(); };
            _blinkTimer.Start();
            Loaded   += (_, _) => { InvalidateVisual(); };
            SizeChanged += (_, _) => InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            double w = ActualWidth, h = ActualHeight;
            if (w < 10 || h < 10) return;

            DrawBackground(dc, w, h);
            DrawScene(dc, w, h);
        }

        // ── Фон ───────────────────────────────────────────────────────────
        private static void DrawBackground(DrawingContext dc, double w, double h)
        {
            // Ночное небо
            var sky = new LinearGradientBrush();
            sky.GradientStops.Add(new GradientStop(Color.FromRgb(0x08, 0x0C, 0x14), 0));
            sky.GradientStops.Add(new GradientStop(Color.FromRgb(0x12, 0x18, 0x28), 1));
            sky.StartPoint = new Point(0, 0); sky.EndPoint = new Point(0, 1);
            dc.DrawRectangle(sky, null, new Rect(0, 0, w, h));

            // Горы силуэт
            var mtn = Mk(0x1A, 0x20, 0x30);
            var pts = new[]
            {
                new Point(0, h*0.45), new Point(w*0.08, h*0.20), new Point(w*0.18, h*0.35),
                new Point(w*0.28, h*0.10), new Point(w*0.42, h*0.32), new Point(w*0.55, h*0.15),
                new Point(w*0.68, h*0.38), new Point(w*0.82, h*0.18), new Point(w*0.95, h*0.30),
                new Point(w, h*0.42), new Point(w, h*0.55), new Point(0, h*0.55)
            };
            var geo = new StreamGeometry();
            using (var ctx = geo.Open())
            {
                ctx.BeginFigure(pts[0], true, true);
                for (int i = 1; i < pts.Length; i++) ctx.LineTo(pts[i], true, false);
            }
            dc.DrawGeometry(new SolidColorBrush(Color.FromRgb(0x14, 0x1A, 0x28)), null, geo);

            // Тёмная башня / здание справа
            var bldg = Mk(0x0A, 0x0C, 0x12);
            dc.DrawRectangle(new SolidColorBrush(bldg), null, new Rect(w * 0.78, h * 0.18, w * 0.10, h * 0.37));
            dc.DrawRectangle(new SolidColorBrush(bldg), null, new Rect(w * 0.82, h * 0.12, w * 0.04, h * 0.06));

            // Земля / дорога
            var ground = Mk(0x28, 0x2C, 0x38);
            dc.DrawRectangle(new SolidColorBrush(ground), null, new Rect(0, h * 0.55, w, h * 0.45));
            // Полоса дороги
            var road = Mk(0x30, 0x34, 0x44);
            dc.DrawRectangle(new SolidColorBrush(road), null, new Rect(0, h * 0.55, w, h * 0.12));
        }

        // ── Юниты ─────────────────────────────────────────────────────────
        private void DrawScene(DrawingContext dc, double w, double h)
        {
            double groundY = h * 0.62;
            double unitScale = h / 480.0;
            double spriteH = 90 * unitScale;
            double spacing = w / (_scene.Length + 0.5);

            for (int i = 0; i < _scene.Length; i++)
            {
                var (name, hp, maxHp, buffs, active) = _scene[i];
                double cx = spacing * (i + 0.8);
                double unitY = groundY - spriteH * 0.82;

                // Активное кольцо
                if (active && (_blinkTick % 2 == 0))
                {
                    var ringPen = new Pen(new SolidColorBrush(Color.FromRgb(0xC9, 0xA1, 0x4A)) { Opacity = 0.7 }, 1.5);
                    ringPen.DashStyle = DashStyles.Dot;
                    dc.DrawEllipse(null, ringPen,
                        new Point(cx, groundY - 5 * unitScale),
                        25 * unitScale, 7 * unitScale);
                }

                // Рисуем мини-спрайт через трансформ
                DrawMiniSprite(dc, name, buffs, cx, unitY, unitScale, i >= _scene.Length / 2);

                // HP-бар над юнитом
                DrawHpBar(dc, cx, unitY - 16 * unitScale, hp, maxHp, unitScale);

                // Бафф-теги
                DrawBuffTags(dc, cx, unitY - 30 * unitScale, buffs, unitScale);
            }
        }

        private static void DrawMiniSprite(DrawingContext dc, string name, string[] buffs,
            double cx, double y, double scale, bool facingLeft)
        {
            dc.PushTransform(new TranslateTransform(cx - 32 * scale, y));
            dc.PushTransform(new ScaleTransform(scale, scale, 32, 42));

            // Временный canvas — рисуем в него
            var tempCanvas = new Canvas { Width = 64, Height = 84 };
            UnitSpritePainter.Draw(tempCanvas, name, buffs);

            // Отрисовываем элементы canvas через DrawingContext
            RenderCanvasToDrawingContext(dc, tempCanvas, facingLeft, 32);

            dc.Pop(); // scale
            dc.Pop(); // translate
        }

        private static void RenderCanvasToDrawingContext(DrawingContext dc, Canvas canvas,
            bool flipX, double pivotX)
        {
            if (flipX)
                dc.PushTransform(new ScaleTransform(-1, 1, pivotX, 0));

            foreach (UIElement child in canvas.Children)
            {
                double left = Canvas.GetLeft(child);
                double top  = Canvas.GetTop(child);
                if (double.IsNaN(left)) left = 0;
                if (double.IsNaN(top))  top  = 0;

                switch (child)
                {
                    case System.Windows.Shapes.Rectangle rect:
                        dc.DrawRectangle(rect.Fill, null,
                            new Rect(left, top, rect.Width, rect.Height));
                        break;
                    case Ellipse ell:
                        dc.DrawEllipse(ell.Fill, null,
                            new Point(left + ell.Width / 2, top + ell.Height / 2),
                            ell.Width / 2, ell.Height / 2);
                        break;
                    case System.Windows.Shapes.Polygon poly:
                        var pg = new PathGeometry();
                        var pf = new PathFigure { IsClosed = true, IsFilled = true };
                        bool first = true;
                        foreach (var pt in poly.Points)
                        {
                            if (first) { pf.StartPoint = pt; first = false; }
                            else pf.Segments.Add(new LineSegment(pt, true));
                        }
                        pg.Figures.Add(pf);
                        dc.DrawGeometry(poly.Fill, null, pg);
                        break;
                    case System.Windows.Shapes.Line line:
                        var pen = new Pen(line.Stroke, line.StrokeThickness);
                        dc.DrawLine(pen, new Point(line.X1, line.Y1), new Point(line.X2, line.Y2));
                        break;
                    case Canvas nested:
                        // Рекурсивно для вложенных (колёса Гуляй-города)
                        double nl = Canvas.GetLeft(nested);
                        double nt = Canvas.GetTop(nested);
                        if (double.IsNaN(nl)) nl = 0;
                        if (double.IsNaN(nt)) nt = 0;
                        dc.PushTransform(new TranslateTransform(nl, nt));
                        RenderCanvasToDrawingContext(dc, nested, false, 0);
                        dc.Pop();
                        break;
                }
            }

            if (flipX) dc.Pop();
        }

        private static void DrawHpBar(DrawingContext dc, double cx, double y,
            int hp, int maxHp, double scale)
        {
            double bw = 58 * scale, bh = 7 * scale;
            double x = cx - bw / 2;
            // Фон бара
            dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(0x88, 0, 0, 0)), null,
                new Rect(x, y, bw, bh));
            // Заполнение
            double ratio = maxHp > 0 ? (double)hp / maxHp : 0;
            var fillColor = ratio > 0.5
                ? Color.FromRgb(0x44, 0xBB, 0x55)
                : ratio > 0.25 ? Color.FromRgb(0xDD, 0xBB, 0x22)
                               : Color.FromRgb(0xCC, 0x33, 0x22);
            dc.DrawRectangle(new SolidColorBrush(fillColor), null,
                new Rect(x + 1, y + 1, Math.Max(1, (bw - 2) * ratio), bh - 2));
            // Текст
            var tf = new Typeface(new FontFamily("Consolas"), FontStyles.Normal,
                FontWeights.Normal, FontStretches.Normal);
            var ft = new FormattedText($"{hp} / {maxHp}", System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight, tf, 8 * scale,
                new SolidColorBrush(Color.FromRgb(0xC9, 0xA1, 0x4A)),
                1.0);
            dc.DrawText(ft, new Point(cx - ft.Width / 2, y - 13 * scale));
        }

        private static void DrawBuffTags(DrawingContext dc, double cx, double y,
            string[] buffs, double scale)
        {
            if (buffs.Length == 0) return;
            double tagW = 14 * scale, tagH = 12 * scale, gap = 2 * scale;
            double totalW = buffs.Length * (tagW + gap) - gap;
            double startX = cx - totalW / 2;
            var tf = new Typeface("Segoe UI");

            for (int i = 0; i < buffs.Length; i++)
            {
                double tx = startX + i * (tagW + gap);
                dc.DrawRectangle(
                    new SolidColorBrush(Color.FromRgb(0x22, 0x44, 0x88)),
                    new Pen(new SolidColorBrush(Color.FromRgb(0x44, 0x88, 0xFF)), 0.5),
                    new Rect(tx, y, tagW, tagH));

                string label = buffs[i] switch { "Щит" => "Щ", "Шлем" => "Ш", "Конь" => "К", "Копьё" => "К", _ => "?" };
                var ft = new FormattedText(label,
                    System.Globalization.CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight, tf, 7 * scale,
                    new SolidColorBrush(Color.FromRgb(0x44, 0x88, 0xFF)),
                    1.0);
                dc.DrawText(ft, new Point(tx + (tagW - ft.Width) / 2, y + (tagH - ft.Height) / 2));
            }
        }

        private static Color Mk(byte r, byte g, byte b) => Color.FromRgb(r, g, b);
    }
}
