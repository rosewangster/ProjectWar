using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace BattleOfKingdoms.Controls
{
    /// <summary>
    /// Статический рисовальщик спрайтов юнитов.
    /// Используется и в UnitSpriteControl (бой), и в CatalogUnitCard (каталог).
    /// </summary>
    public static class UnitSpritePainter
    {
        /// <summary>Нарисовать спрайт юнита на канвасе по имени типа.</summary>
        public static void Draw(Canvas canvas, string unitName, IReadOnlyList<string>? buffs = null)
        {
            canvas.Children.Clear();
            switch (unitName)
            {
                case "Тяжёлый пехотинец": DrawHeavyInfantry(canvas); break;
                case "Лёгкий пехотинец":  DrawLightInfantry(canvas);  break;
                case "Лучник":             DrawArcher(canvas);          break;
                case "Целитель":           DrawHealer(canvas);          break;
                case "Маг":                DrawWizard(canvas);          break;
                case "Гуляй-город":        DrawGulyayGorod(canvas);     break;
                default:                   DrawGenericUnit(canvas);     break;
            }
            if (buffs != null && buffs.Count > 0)
                ApplyBuffOverlays(canvas, buffs);
        }

        // ── Спрайты ───────────────────────────────────────────────────────
        private static void DrawHeavyInfantry(Canvas c)
        {
            var cc = new[] {
                Color.FromRgb(0x88,0x88,0x98), Color.FromRgb(0x66,0x66,0x76),
                Color.FromRgb(0xC9,0xA1,0x4A), Color.FromRgb(0xCC,0x33,0x33),
            };
            A(c, Rect(22,66,10,18,cc[1])); A(c, Rect(32,66,10,18,cc[1]));
            A(c, Rect(16,36,32,32,cc[0]));
            A(c, Rect(29,38, 6,28,cc[2],0.4));
            A(c, Rect(20,18,24,20,cc[0]));
            A(c, Rect(24,24,16, 8,cc[1]));
            A(c, Rect(10,38, 8,12,cc[0])); A(c, Rect(46,38,8,12,cc[0]));
            A(c, Rect( 4,32,12,28,cc[3]));
            A(c, Rect( 6,34, 8, 2,cc[2]));
            A(c, Rect(54,28, 4,30,cc[2]));
            A(c, Rect(50,36,12, 4,cc[1]));
        }

        private static void DrawLightInfantry(Canvas c)
        {
            var cc = new[] { Color.FromRgb(0x8B,0x5E,0x2E), Color.FromRgb(0x6B,0x4E,0x22), Color.FromRgb(0xE8,0xD9,0xB0) };
            A(c, Rect(24,66,10,18,cc[1])); A(c, Rect(34,66,10,18,cc[1]));
            A(c, Rect(18,40,28,28,cc[0]));
            A(c, Ell2(20,20,24,20,cc[2]));
            A(c, Rect(18,18,28,10,cc[0]));
            A(c, Rect(54, 4, 4,74,Color.FromRgb(0x8B,0x65,0x3A)));
            A(c, Poly(new[]{54.0,4, 58,4, 56,0}, Color.FromRgb(0xAA,0xAA,0xBB)));
        }

        private static void DrawArcher(Canvas c)
        {
            var cloak = Color.FromRgb(0x3A,0x6A,0x3A);
            var skin  = Color.FromRgb(0xE8,0xD9,0xB0);
            A(c, Rect(26,66,10,18,cloak)); A(c, Rect(36,66,10,18,cloak));
            A(c, Rect(20,38,24,30,cloak));
            A(c, Ell2(22,18,20,20,skin));
            A(c, Rect(18,16,28,12,cloak));
            var arc = new System.Windows.Shapes.Path { Data=Geometry.Parse("M 54,18 Q 62,40 54,62"),
                Stroke=new SolidColorBrush(Color.FromRgb(0x8B,0x65,0x3A)), StrokeThickness=3, Fill=Brushes.Transparent };
            c.Children.Add(arc);
            A(c, Ln(54,18,54,62,Color.FromRgb(0xE8,0xD9,0xB0),1));
            A(c, Ln(26,40,54,40,Color.FromRgb(0x8B,0x65,0x3A),2));
            A(c, Poly(new[]{54.0,40, 60,37, 60,43}, Color.FromRgb(0xAA,0xAA,0xBB)));
        }

        private static void DrawHealer(Canvas c)
        {
            var robe=Color.FromRgb(0xF0,0xE8,0xD0);
            var skin=Color.FromRgb(0xE8,0xD9,0xB0);
            var gold=Color.FromRgb(0xC9,0xA1,0x4A);
            A(c, Poly(new[]{18.0,38, 46,38, 52,84, 12,84}, robe));
            A(c, Rect(8,40,12,18,robe)); A(c, Rect(44,40,12,18,robe));
            A(c, Ell2(20,16,24,22,skin));
            var halo=new Ellipse{Width=30,Height=8,Stroke=new SolidColorBrush(gold),StrokeThickness=2,Fill=Brushes.Transparent};
            Canvas.SetLeft(halo,17); Canvas.SetTop(halo,7); c.Children.Add(halo);
            A(c, Ln(10,20,10,84,Color.FromRgb(0x8B,0x65,0x3A),3));
            A(c, Rect(5,22,10,3,gold));
            A(c, Ell2(5,18,10,10,Color.FromRgb(0x88,0xCC,0xFF),0.8));
        }

        private static void DrawWizard(Canvas c)
        {
            var robe=Color.FromRgb(0x5A,0x33,0x88);
            var hat =Color.FromRgb(0x44,0x22,0x66);
            var star=Color.FromRgb(0xFF,0xDD,0x44);
            var skin=Color.FromRgb(0xE8,0xD9,0xB0);
            A(c, Poly(new[]{16.0,40, 48,40, 54,84, 10,84}, robe));
            A(c, Rect(6,42,12,20,robe)); A(c, Rect(46,42,12,20,robe));
            A(c, Ell2(20,32,24,20,skin));
            A(c, Poly(new[]{32.0,4, 14,38, 50,38}, hat));
            A(c, Rect(14,34,36,5,robe));
            DrawStar(c, 20,50,5,star); DrawStar(c, 38,60,4,star);
            A(c, Ln(54,20,54,80,Color.FromRgb(0x8B,0x65,0x3A),3));
            A(c, Ell2(50,16,8,8,Color.FromRgb(0xAA,0x44,0xFF)));
        }

        private static void DrawGulyayGorod(Canvas c)
        {
            var wood =Color.FromRgb(0x8B,0x65,0x3A);
            var dark =Color.FromRgb(0x6B,0x4E,0x2A);
            var metal=Color.FromRgb(0x88,0x88,0x98);
            A(c, Rect(8,30,48,42,wood));
            for (int y=34;y<70;y+=8) A(c, Ln(8,y,56,y,dark,1));
            A(c, Rect(8,26,6,46,dark)); A(c, Rect(50,26,6,46,dark));
            for (int x=12;x<56;x+=8) A(c, Poly(new[]{(double)x,28,x+4,28,x+2,18},metal));
            A(c, MakeWheel(10,72)); A(c, MakeWheel(42,72));
        }
        private static FrameworkElement MakeWheel(double cx, double cy)
        {
            var wc=new Canvas{Width=20,Height=20};
            var o=new Ellipse{Width=20,Height=20,Fill=new SolidColorBrush(Color.FromRgb(0x5A,0x3A,0x18)),
                Stroke=new SolidColorBrush(Color.FromRgb(0xAA,0xAA,0xBB)),StrokeThickness=2};
            var i=new Ellipse{Width=8,Height=8,Fill=new SolidColorBrush(Color.FromRgb(0x8B,0x65,0x3A))};
            Canvas.SetLeft(i,6);Canvas.SetTop(i,6);
            wc.Children.Add(o);wc.Children.Add(i);
            Canvas.SetLeft(wc,cx);Canvas.SetTop(wc,cy);
            return wc;
        }
        private static void DrawGenericUnit(Canvas c)
        {
            A(c, Ell2(22,20,20,20,Color.FromRgb(0xE8,0xD9,0xB0)));
            A(c, Rect(18,40,28,36,Color.FromRgb(0x66,0x66,0x76)));
        }

        // ── Буффы ─────────────────────────────────────────────────────────
        public static void ApplyBuffOverlays(Canvas canvas, IReadOnlyList<string> buffs)
        {
            if (HasBuff(buffs, "Конь"))
            {
                InsertAt(canvas, 0, Ell2(6,54,52,20,Color.FromRgb(0x8B,0x6F,0x3A)));
                for (int leg=0;leg<4;leg++) InsertAt(canvas,0,Rect(10+leg*12,72,7,16,Color.FromRgb(0x6A,0x52,0x28)));
                InsertAt(canvas,0,Rect(50,42,14,16,Color.FromRgb(0x8B,0x6F,0x3A)));
                InsertAt(canvas,0,Rect(52,38,8,8,Color.FromRgb(0x2C,0x1A,0x08)));
            }
            if (HasBuff(buffs, "Шлем"))
            {
                A(canvas, Rect(18,16,28,12,Color.FromRgb(0x77,0x88,0xCC)));
                A(canvas, Rect(16,24,32,5,Color.FromRgb(0x55,0x66,0xAA)));
                A(canvas, Rect(20,18,24,10,Color.FromRgb(0x88,0x88,0xCC),0.6));
            }
            if (HasBuff(buffs, "Щит"))
            {
                A(canvas, Poly(new[]{0.0,28,0,56,6,62,12,56,12,28},Color.FromRgb(0x44,0x88,0xCC)));
                A(canvas, Rect(2,38,8,2,Color.FromRgb(0xC9,0xA1,0x4A)));
                A(canvas, Ell2(4,42,4,4,Color.FromRgb(0xC9,0xA1,0x4A)));
            }
            if (HasBuff(buffs, "Копьё"))
            {
                A(canvas, Rect(58,2,4,76,Color.FromRgb(0x8B,0x65,0x3A)));
                A(canvas, Poly(new[]{56.0,2,64,2,60,-8},Color.FromRgb(0xCC,0xCC,0xDD)));
            }
        }

        // ── Примитивы ─────────────────────────────────────────────────────
        private static void A(Canvas c, FrameworkElement el) => c.Children.Add(el);
        private static void InsertAt(Canvas c, int i, FrameworkElement el) => c.Children.Insert(Math.Min(i, c.Children.Count), el);

        public static Rectangle Rect(double l, double t, double w, double h, Color fill, double opacity=1)
        { var r=new Rectangle{Width=w,Height=h,Fill=new SolidColorBrush(fill),Opacity=opacity};Canvas.SetLeft(r,l);Canvas.SetTop(r,t);return r; }

        public static Ellipse Ell2(double l, double t, double w, double h, Color fill, double opacity=1)
        { var e=new Ellipse{Width=w,Height=h,Fill=new SolidColorBrush(fill),Opacity=opacity};Canvas.SetLeft(e,l);Canvas.SetTop(e,t);return e; }

        public static Line Ln(double x1,double y1,double x2,double y2,Color c,double thick)
            => new(){X1=x1,Y1=y1,X2=x2,Y2=y2,Stroke=new SolidColorBrush(c),StrokeThickness=thick};

        public static Polygon Poly(double[] coords, Color fill)
        { var pts=new PointCollection(); for(int i=0;i<coords.Length-1;i+=2)pts.Add(new Point(coords[i],coords[i+1])); return new Polygon{Points=pts,Fill=new SolidColorBrush(fill)}; }

        private static void DrawStar(Canvas c, double cx, double cy, double r, Color fill)
        { var pts=new PointCollection(); for(int i=0;i<10;i++){double a=Math.PI/2-i*Math.PI/5,rd=(i%2==0)?r:r*0.4;pts.Add(new Point(cx+rd*Math.Cos(a),cy-rd*Math.Sin(a)));} c.Children.Add(new Polygon{Points=pts,Fill=new SolidColorBrush(fill)}); }

        private static bool HasBuff(IReadOnlyList<string> list, string item) { foreach(var s in list) if(s==item) return true; return false; }
    }
}
