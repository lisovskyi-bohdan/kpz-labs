using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace AirlineFleet.Library
{
    // Конкретні декоратори (ConcreteDecorator): кожен додає літаку одну опцію,
    // доповнюючи результат загорнутого об'єкта

    // Супутниковий Wi-Fi: антенний обтічник на фюзеляжі
    public class WiFiDecorator : AirplaneDecorator
    {
        public WiFiDecorator(Airplane airplane) : base(airplane)
        {
        }

        public override string GetDescription()
        {
            return airplane.GetDescription() + ", Wi-Fi на борту";
        }

        public override decimal GetPrice()
        {
            return airplane.GetPrice() + 0.45m;
        }

        public override void Draw(Graphics g, RectangleF area)
        {
            base.Draw(g, area);

            RectangleF b = Body(area);
            float cx = b.X + b.Width * 0.45f;
            float dw = b.Width * 0.07f;
            float dh = b.Height * 0.32f;
            using (SolidBrush dome = new SolidBrush(Color.FromArgb(175, 180, 190)))
            using (Pen outline = new Pen(Color.FromArgb(90, 95, 105), 1.2f))
            {
                g.FillPie(dome, cx - dw / 2, b.Y - dh, dw, dh * 2, 180, 180);
                g.DrawArc(outline, cx - dw / 2, b.Y - dh, dw, dh * 2, 180, 180);
            }

            // Значок Wi-Fi над обтічником
            float cy = b.Y - dh - b.Height * 0.15f;
            using (Pen wave = new Pen(Color.FromArgb(0, 120, 215), b.Height * 0.08f))
            {
                wave.StartCap = LineCap.Round;
                wave.EndCap = LineCap.Round;
                for (int i = 1; i <= 3; i++)
                {
                    float r = b.Height * 0.2f * i;
                    g.DrawArc(wave, cx - r, cy - r, r * 2, r * 2, 225, 90);
                }
            }
            using (SolidBrush dot = new SolidBrush(Color.FromArgb(0, 120, 215)))
            {
                float d = b.Height * 0.1f;
                g.FillEllipse(dot, cx - d / 2, cy - d / 2, d, d);
            }
        }
    }

    // Салон бізнес-класу: менше місць, золоте оформлення передньої частини салону
    public class BusinessClassDecorator : AirplaneDecorator
    {
        private const int BusinessWindows = 6;

        public BusinessClassDecorator(Airplane airplane) : base(airplane)
        {
        }

        public override string GetDescription()
        {
            return airplane.GetDescription() + ", салон бізнес-класу";
        }

        public override decimal GetPrice()
        {
            return airplane.GetPrice() + 2.3m;
        }

        public override int GetSeats()
        {
            return airplane.GetSeats() - 20;      // широкі крісла займають місце економ-класу
        }

        public override void Draw(Graphics g, RectangleF area)
        {
            base.Draw(g, area);

            List<RectangleF> windows = Windows(area);
            List<RectangleF> front = windows.GetRange(windows.Count - BusinessWindows, BusinessWindows);
            Color gold = Color.FromArgb(212, 160, 23);

            using (Pen frame = new Pen(gold, 2f))
            {
                foreach (RectangleF w in front)
                {
                    RectangleF r = RectangleF.Inflate(w, 2, 2);
                    using (GraphicsPath p = RoundRect(r, r.Width / 2.5f))
                    {
                        g.DrawPath(frame, p);
                    }
                }
            }

            RectangleF first = front[0];
            RectangleF last = front[front.Count - 1];
            using (SolidBrush band = new SolidBrush(gold))
            {
                g.FillRectangle(band, first.X - 4, first.Y - 7, last.Right - first.X + 8, 3);
            }
        }
    }

    // Додатковий паливний бак: збільшує дальність польоту
    public class ExtraFuelTankDecorator : AirplaneDecorator
    {
        public ExtraFuelTankDecorator(Airplane airplane) : base(airplane)
        {
        }

        public override string GetDescription()
        {
            return airplane.GetDescription() + ", додатковий паливний бак";
        }

        public override decimal GetPrice()
        {
            return airplane.GetPrice() + 1.2m;
        }

        public override int GetRangeKm()
        {
            return airplane.GetRangeKm() + 800;
        }

        public override void Draw(Graphics g, RectangleF area)
        {
            base.Draw(g, area);

            RectangleF b = Body(area);
            RectangleF tank = new RectangleF(b.X + b.Width * 0.66f, b.Bottom - b.Height * 0.02f,
                                             b.Width * 0.14f, b.Height * 0.34f);
            using (GraphicsPath p = RoundRect(tank, tank.Height / 2.1f))
            using (LinearGradientBrush brush = new LinearGradientBrush(
                new PointF(0, tank.Top), new PointF(0, tank.Bottom), Color.FromArgb(150, 175, 95), Color.FromArgb(90, 110, 50)))
            using (Pen outline = new Pen(Color.FromArgb(60, 75, 35), 1.2f))
            {
                g.FillPath(brush, p);
                g.DrawPath(outline, p);
            }
            using (Font f = new Font("Segoe UI", b.Height * 0.2f, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                g.DrawString("FUEL", f, Brushes.White, tank.X + tank.Width * 0.3f, tank.Y + tank.Height * 0.18f);
            }
        }
    }

    // Розважальна система: екрани в кріслах, салон підсвічується
    public class EntertainmentDecorator : AirplaneDecorator
    {
        public EntertainmentDecorator(Airplane airplane) : base(airplane)
        {
        }

        public override string GetDescription()
        {
            return airplane.GetDescription() + ", розважальна система";
        }

        public override decimal GetPrice()
        {
            return airplane.GetPrice() + 0.9m;
        }

        public override void Draw(Graphics g, RectangleF area)
        {
            base.Draw(g, area);

            using (SolidBrush glow = new SolidBrush(Color.FromArgb(90, 120, 220, 255)))
            using (SolidBrush screen = new SolidBrush(Color.FromArgb(120, 220, 255)))
            {
                foreach (RectangleF w in Windows(area))
                {
                    g.FillEllipse(glow, RectangleF.Inflate(w, w.Width * 0.6f, w.Height * 0.35f));
                    using (GraphicsPath p = RoundRect(w, w.Width / 2.5f))
                    {
                        g.FillPath(screen, p);
                    }
                }
            }
        }
    }
}
