using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using TransformerGame.Library;

namespace TransformerGame.App
{
    // Панель, на якій малюється траса з чотирьох ділянок і трансформер
    public class TrackPanel : Panel
    {
        public const double SegmentKm = 2;
        public const double TotalKm = 8;
        public static readonly RoadType[] Segments = { RoadType.Asphalt, RoadType.Water, RoadType.Sand, RoadType.Ground };

        public double PositionKm { get; set; }
        public RoadType Road { get; set; }

        public TrackPanel()
        {
            DoubleBuffered = true;
        }

        public static RoadType RoadAt(double km)
        {
            int index = (int)(km / SegmentKm);
            if (index > 3) index = 3;
            if (index < 0) index = 0;
            return Segments[index];
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int segW = Width / 4;
            Color[] colors = { Color.DimGray, Color.DeepSkyBlue, Color.Khaki, Color.Peru };
            using (Font font = new Font("Segoe UI", 10, FontStyle.Bold))
            {
                for (int i = 0; i < 4; i++)
                {
                    Rectangle r = new Rectangle(i * segW, 0, i == 3 ? Width - 3 * segW : segW, Height);
                    using (SolidBrush b = new SolidBrush(colors[i]))
                        g.FillRectangle(b, r);
                    g.DrawString($"{Transformer.RoadName(Segments[i])} ({i * 2}-{i * 2 + 2} км)", font, Brushes.White, r.X + 6, 6);
                }
            }

            int x = (int)(PositionKm / TotalKm * (Width - 90)) + 10;
            int y = Height / 2;
            DrawVehicle(g, x, y);
        }

        // Зовнішній вигляд трансформера залежить від дороги
        private void DrawVehicle(Graphics g, int x, int y)
        {
            switch (Road)
            {
                case RoadType.Asphalt:     // автомобіль
                    g.FillRectangle(Brushes.Red, x, y - 10, 70, 22);
                    g.FillRectangle(Brushes.DarkRed, x + 15, y - 24, 35, 16);
                    g.FillEllipse(Brushes.Black, x + 8, y + 6, 16, 16);
                    g.FillEllipse(Brushes.Black, x + 46, y + 6, 16, 16);
                    break;
                case RoadType.Water:       // катер
                    g.FillPolygon(Brushes.White, new[] { new Point(x, y - 4), new Point(x + 75, y - 4), new Point(x + 60, y + 16), new Point(x + 10, y + 16) });
                    g.FillRectangle(Brushes.Red, x + 20, y - 20, 25, 16);
                    g.DrawLine(new Pen(Color.Navy, 3), x - 6, y + 10, x + 2, y + 10);
                    break;
                case RoadType.Sand:        // баггі
                    g.FillRectangle(Brushes.OrangeRed, x + 5, y - 14, 60, 18);
                    g.DrawRectangle(new Pen(Color.Black, 3), x + 20, y - 30, 25, 16);
                    g.FillEllipse(Brushes.Black, x - 2, y - 2, 26, 26);
                    g.FillEllipse(Brushes.Black, x + 46, y - 2, 26, 26);
                    break;
                default:                   // гусеничний всюдихід
                    g.FillRectangle(Brushes.DarkOliveGreen, x + 5, y - 22, 60, 22);
                    using (GraphicsPath track = RoundedRect(new Rectangle(x, y, 72, 18), 9))
                        g.FillPath(Brushes.Black, track);
                    for (int i = 0; i < 4; i++)
                        g.FillEllipse(Brushes.Gray, x + 6 + i * 16, y + 4, 10, 10);
                    break;
            }
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
