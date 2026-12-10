using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace AirlineFleet.Library
{
    // Компонент (Component): спільний інтерфейс для літаків і декораторів
    public abstract class Airplane
    {
        public abstract string GetDescription();
        public abstract decimal GetPrice();       // ціна, млн $
        public abstract int GetSeats();
        public abstract int GetRangeKm();
        public abstract void Draw(Graphics g, RectangleF area);

        // ---------- Спільна геометрія літака (вигляд збоку, ніс праворуч) ----------

        // Фюзеляж
        protected static RectangleF Body(RectangleF area)
        {
            float h = area.Height * 0.17f;
            return new RectangleF(area.X + area.Width * 0.04f, area.Y + area.Height * 0.45f - h / 2,
                                  area.Width * 0.92f, h);
        }

        // Ілюмінатори пасажирського салону (від хвоста до носа)
        protected static List<RectangleF> Windows(RectangleF area)
        {
            RectangleF b = Body(area);
            List<RectangleF> list = new List<RectangleF>();
            float w = b.Height * 0.15f;
            float h = b.Height * 0.22f;
            float y = b.Y + b.Height * 0.28f;
            float start = b.X + b.Width * 0.21f;
            float end = b.X + b.Width * 0.865f;
            for (float x = start; x + w <= end; x += w * 2.1f)
            {
                list.Add(new RectangleF(x, y, w, h));
            }
            return list;
        }

        protected static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            float d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected static Color Darken(Color c, float k)
        {
            return Color.FromArgb(c.A, (int)(c.R * k), (int)(c.G * k), (int)(c.B * k));
        }

        // Малювання планера літака у фірмових кольорах моделі
        protected static void DrawAirframe(Graphics g, RectangleF area, Color bodyColor, Color tailColor,
                                           Color stripeColor, string tailMark)
        {
            RectangleF b = Body(area);
            float top = b.Y;
            float bottom = b.Bottom;
            float tailStart = b.X + b.Width * 0.18f;
            float noseStart = b.Right - b.Width * 0.08f;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Крило (дальнє) та двигун
            PointF[] wing =
            {
                new PointF(b.X + b.Width * 0.44f, top + b.Height * 0.75f),
                new PointF(b.X + b.Width * 0.60f, top + b.Height * 0.75f),
                new PointF(b.X + b.Width * 0.42f, bottom + b.Height * 0.95f),
                new PointF(b.X + b.Width * 0.35f, bottom + b.Height * 0.95f)
            };
            using (SolidBrush wingBrush = new SolidBrush(Color.FromArgb(150, 155, 165)))
            using (Pen outline = new Pen(Color.FromArgb(90, 95, 105), 1.5f))
            {
                g.FillPolygon(wingBrush, wing);
                g.DrawPolygon(outline, wing);
            }

            // Горизонтальний стабілізатор
            PointF[] stabilizer =
            {
                new PointF(b.X + b.Width * 0.05f, top + b.Height * 0.45f),
                new PointF(b.X + b.Width * 0.15f, top + b.Height * 0.45f),
                new PointF(b.X + b.Width * 0.06f, top + b.Height * 0.65f),
                new PointF(b.X + b.Width * 0.01f, top + b.Height * 0.65f)
            };

            // Кіль
            PointF[] fin =
            {
                new PointF(b.X + b.Width * 0.03f, top + 1),
                new PointF(b.X + b.Width * 0.17f, top + 1),
                new PointF(b.X + b.Width * 0.075f, top - b.Height * 1.8f),
                new PointF(b.X + b.Width * 0.015f, top - b.Height * 1.8f)
            };
            using (SolidBrush tailBrush = new SolidBrush(tailColor))
            {
                g.FillPolygon(tailBrush, fin);
            }
            using (Font markFont = new Font("Segoe UI", b.Height * 0.45f, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                g.DrawString(tailMark, markFont, Brushes.White, b.X + b.Width * 0.045f, top - b.Height * 1.05f);
            }

            // Фюзеляж
            using (GraphicsPath body = new GraphicsPath())
            {
                body.AddLine(b.X + b.Width * 0.01f, top, noseStart, top);
                body.AddBezier(noseStart, top, noseStart + (b.Right - noseStart) * 0.7f, top,
                               b.Right, top + b.Height * 0.3f, b.Right, top + b.Height * 0.62f);
                body.AddBezier(b.Right, top + b.Height * 0.62f, b.Right, bottom,
                               noseStart + (b.Right - noseStart) * 0.4f, bottom, noseStart, bottom);
                body.AddLine(noseStart, bottom, tailStart, bottom);
                body.AddLine(tailStart, bottom, b.X, top + b.Height * 0.3f);
                body.CloseFigure();

                using (LinearGradientBrush bodyBrush = new LinearGradientBrush(
                    new PointF(0, top), new PointF(0, bottom), bodyColor, Darken(bodyColor, 0.85f)))
                {
                    g.FillPath(bodyBrush, body);
                }

                // Смуга лівреї
                Region old = g.Clip;
                g.SetClip(body);
                using (SolidBrush stripe = new SolidBrush(stripeColor))
                {
                    g.FillRectangle(stripe, b.X, top + b.Height * 0.62f, b.Width, b.Height * 0.14f);
                }
                g.Clip = old;

                using (Pen outline = new Pen(Color.FromArgb(70, 75, 85), 1.5f))
                {
                    g.DrawPath(outline, body);
                }
            }

            using (SolidBrush stabBrush = new SolidBrush(Darken(tailColor, 0.75f)))
            {
                g.FillPolygon(stabBrush, stabilizer);
            }

            // Кабіна пілотів
            PointF[] cockpit =
            {
                new PointF(noseStart + (b.Right - noseStart) * 0.25f, top + b.Height * 0.22f),
                new PointF(noseStart + (b.Right - noseStart) * 0.75f, top + b.Height * 0.25f),
                new PointF(noseStart + (b.Right - noseStart) * 0.85f, top + b.Height * 0.42f),
                new PointF(noseStart + (b.Right - noseStart) * 0.25f, top + b.Height * 0.42f)
            };
            using (SolidBrush glass = new SolidBrush(Color.FromArgb(35, 45, 70)))
            {
                g.FillPolygon(glass, cockpit);
            }

            // Двері
            using (Pen doorPen = new Pen(Color.FromArgb(120, 125, 135), 1.2f))
            {
                g.DrawRectangle(doorPen, noseStart - b.Width * 0.03f, top + b.Height * 0.15f,
                                b.Width * 0.022f, b.Height * 0.62f);
            }

            // Ілюмінатори
            using (SolidBrush windowBrush = new SolidBrush(Color.FromArgb(40, 55, 85)))
            {
                foreach (RectangleF w in Windows(area))
                {
                    using (GraphicsPath p = RoundRect(w, w.Width / 2.5f))
                    {
                        g.FillPath(windowBrush, p);
                    }
                }
            }

            // Двигун під крилом
            RectangleF engine = new RectangleF(b.X + b.Width * 0.50f, bottom + b.Height * 0.05f,
                                               b.Width * 0.11f, b.Height * 0.55f);
            using (GraphicsPath p = RoundRect(engine, engine.Height / 2.2f))
            using (LinearGradientBrush engineBrush = new LinearGradientBrush(
                new PointF(0, engine.Top), new PointF(0, engine.Bottom), Color.FromArgb(225, 228, 235), Color.FromArgb(150, 155, 165)))
            using (Pen outline = new Pen(Color.FromArgb(90, 95, 105), 1.2f))
            {
                g.FillPath(engineBrush, p);
                g.DrawPath(outline, p);
            }
            using (SolidBrush intake = new SolidBrush(Color.FromArgb(60, 65, 75)))
            {
                g.FillEllipse(intake, engine.Right - engine.Height * 0.3f, engine.Top + engine.Height * 0.1f,
                              engine.Height * 0.3f, engine.Height * 0.8f);
            }
        }
    }
}
