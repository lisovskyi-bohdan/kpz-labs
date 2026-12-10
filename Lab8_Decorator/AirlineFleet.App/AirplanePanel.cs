using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AirlineFleet.Library;

namespace AirlineFleet.App
{
    // Панель, на якій малюється поточна конфігурація літака
    public class AirplanePanel : Panel
    {
        public Airplane Plane { get; set; }

        public AirplanePanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Небо
            using (LinearGradientBrush sky = new LinearGradientBrush(ClientRectangle,
                Color.FromArgb(110, 170, 230), Color.FromArgb(205, 230, 250), LinearGradientMode.Vertical))
            {
                g.FillRectangle(sky, ClientRectangle);
            }

            // Хмари
            using (SolidBrush cloud = new SolidBrush(Color.FromArgb(150, 255, 255, 255)))
            {
                DrawCloud(g, cloud, Width * 0.08f, Height * 0.12f, 1.0f);
                DrawCloud(g, cloud, Width * 0.62f, Height * 0.07f, 0.8f);
                DrawCloud(g, cloud, Width * 0.78f, Height * 0.78f, 1.2f);
                DrawCloud(g, cloud, Width * 0.15f, Height * 0.82f, 0.9f);
            }

            if (Plane != null)
            {
                RectangleF area = new RectangleF(20, 25, Width - 40, Height - 35);
                Plane.Draw(g, area);
            }
        }

        private static void DrawCloud(Graphics g, Brush brush, float x, float y, float k)
        {
            g.FillEllipse(brush, x, y + 10 * k, 60 * k, 28 * k);
            g.FillEllipse(brush, x + 25 * k, y, 60 * k, 40 * k);
            g.FillEllipse(brush, x + 60 * k, y + 12 * k, 55 * k, 26 * k);
        }
    }
}
