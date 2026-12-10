using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Autobahn.App
{
    // Панель, на якій малюється автобан: 3 смуги в кожному напрямку
    public class HighwayPanel : Panel
    {
        private const int RoadTop = 25;
        private const int LaneHeight = 48;
        private const int MedianHeight = 14;

        public Highway Highway { get; set; }

        public HighwayPanel()
        {
            DoubleBuffered = true;
        }

        public float LaneY(int lane)
        {
            float y = RoadTop + LaneHeight / 2f + lane * LaneHeight;
            if (lane >= 3)
                y += MedianHeight;
            return y;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            int roadHeight = LaneHeight * 6 + MedianHeight;

            g.Clear(Color.ForestGreen);                                              // узбіччя
            g.FillRectangle(Brushes.DimGray, 0, RoadTop, Width, roadHeight);         // асфальт
            g.FillRectangle(Brushes.DarkGray, 0, RoadTop + LaneHeight * 3, Width, MedianHeight);  // розділювач

            using (Pen dash = new Pen(Color.White, 2))
            {
                dash.DashStyle = DashStyle.Dash;
                for (int i = 1; i < 3; i++)
                {
                    g.DrawLine(dash, 0, RoadTop + i * LaneHeight, Width, RoadTop + i * LaneHeight);
                    int y2 = RoadTop + MedianHeight + (i + 3) * LaneHeight;
                    g.DrawLine(dash, 0, y2, Width, y2);
                }
            }
            g.DrawLine(Pens.White, 0, RoadTop, Width, RoadTop);
            g.DrawLine(Pens.White, 0, RoadTop + roadHeight, Width, RoadTop + roadHeight);

            using (Font f = new Font("Segoe UI", 9, FontStyle.Bold))
            {
                g.DrawString("← рух ліворуч", f, Brushes.White, 5, 4);
                g.DrawString("рух праворуч →", f, Brushes.White, 5, RoadTop + roadHeight + 4);
            }

            if (Highway != null)
                Highway.Draw(g, LaneY);
        }
    }
}
