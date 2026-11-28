using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FossCoffee.Models;

namespace FossCoffee.UI.Controls
{
    public class SalesChart : Control
    {
        private const int MaxBars = 14;
        private List<DailySales> days = new List<DailySales>();

        public SalesChart()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
        }

        public void SetData(IEnumerable<DailySales> data)
        {
            days = data.ToList();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            using (Font titleFont = Theme.Font(10, FontStyle.Bold))
            using (var titleBrush = new SolidBrush(Theme.Deep))
                g.DrawString("Sales trend · last " + MaxBars + " days with sales", titleFont, titleBrush, 12, 10);

            using (Font font = Theme.Font(8))
            using (var muted = new SolidBrush(Theme.Muted))
            {
                if (days.Count == 0)
                {
                    g.DrawString("No completed sales for this period.", font, muted, 12, 45);
                    return;
                }

                DailySales[] shown = days.Skip(Math.Max(0, days.Count - MaxBars)).ToArray();
                decimal max = shown.Max(d => d.GrossSales);
                if (max <= 0) return;

                float step = (Width - 30f) / shown.Length;
                float chartHeight = Math.Max(15, Height - 66);
                using (var bar = new SolidBrush(Theme.Green))
                {
                    for (int i = 0; i < shown.Length; i++)
                    {
                        float height = (float)(shown[i].GrossSales / max) * chartHeight;
                        float x = 15 + i * step;
                        g.FillRectangle(bar, x + 4, Height - 24 - height, Math.Max(6, step - 10), height);
                        if (step >= 34)
                            g.DrawString(shown[i].Date.ToString("MM/dd"), font, muted, x + 2, Height - 20);
                    }
                }
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }
    }
}
