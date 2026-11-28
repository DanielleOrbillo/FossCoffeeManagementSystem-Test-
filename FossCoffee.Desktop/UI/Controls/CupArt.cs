using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FossCoffee.UI.Controls
{
    public class CupArt : Control
    {
        private readonly Color drinkColor;
        private readonly bool hasWhippedTop;

        public CupArt(string category, string drinkName)
        {
            DoubleBuffered = true;
            BackColor = Theme.Cream;
            drinkColor = PickColor(category, drinkName.ToLowerInvariant());
            hasWhippedTop = category.Contains("Frappe") || category == "Matcha";
        }

        private static Color PickColor(string category, string name)
        {
            if (category == "Matcha") return Color.FromArgb(146, 175, 110);
            if (name.Contains("blueberr")) return Color.FromArgb(137, 126, 181);
            if (name.Contains("strawberr") || name.Contains("berries")) return Color.FromArgb(221, 129, 153);
            if (name.Contains("mango")) return Color.FromArgb(242, 183, 90);
            if (name.Contains("vanilla") || name.Contains("white")) return Color.FromArgb(222, 205, 172);
            return Color.FromArgb(150, 102, 73);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float scale = Math.Min(Width / 150f, Height / 112f);
            g.TranslateTransform(Width / 2f, Height / 2f);
            g.ScaleTransform(scale, scale);

            using (var shadow = new SolidBrush(Color.FromArgb(25, 0, 0, 0)))
                g.FillEllipse(shadow, -40, 43, 80, 10);
            using (var drink = new SolidBrush(drinkColor))
                g.FillPolygon(drink, new[] { new PointF(-35, -28), new PointF(35, -28), new PointF(25, 43), new PointF(-25, 43) });
            using (var shine = new SolidBrush(Color.FromArgb(90, Color.White)))
                g.FillPolygon(shine, new[] { new PointF(-30, -25), new PointF(-16, -25), new PointF(-9, 39), new PointF(-21, 39) });
            using (var white = new SolidBrush(Color.White))
            {
                if (hasWhippedTop)
                {
                    g.FillEllipse(white, -29, -47, 58, 26);
                    g.FillEllipse(white, -14, -55, 28, 20);
                }
                g.FillRectangle(white, -38, -30, 76, 8);
                g.FillEllipse(white, -19, -8, 38, 38);
            }
            using (var badge = new SolidBrush(Theme.Deep))
                g.FillEllipse(badge, -16, -5, 32, 32);
            using (Font font = Theme.Font(7, FontStyle.Bold))
                g.DrawString("FOSS", font, Brushes.White, -13, 3);
        }
    }
}
