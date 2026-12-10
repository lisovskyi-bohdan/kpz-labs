using System.Drawing;
using System.Drawing.Drawing2D;

namespace Autobahn.Library
{
    // Легковаговик (Flyweight): спільний (внутрішній) стан моделі машини.
    // Найважча частина - готові зображення машини (спрайти), які створюються один раз
    // і використовуються всіма машинами цієї моделі
    public class CarType
    {
        private Bitmap sprite;          // машина, що їде праворуч
        private Bitmap spriteFlipped;   // машина, що їде ліворуч

        public string Name { get; private set; }
        public string Kind { get; private set; }
        public Color BodyColor { get; private set; }
        public int Length { get; private set; }
        public int Width { get; private set; }
        public int MaxSpeedKmh { get; private set; }

        public CarType(string name, string kind, Color bodyColor, int length, int width, int maxSpeedKmh)
        {
            Name = name;
            Kind = kind;
            BodyColor = bodyColor;
            Length = length;
            Width = width;
            MaxSpeedKmh = maxSpeedKmh;

            sprite = CreateSprite();
            spriteFlipped = (Bitmap)sprite.Clone();
            spriteFlipped.RotateFlip(RotateFlipType.RotateNoneFlipX);
        }

        // Скільки байтів пам'яті займають зображення цієї моделі (4 байти на піксель)
        public int SpriteBytes
        {
            get { return Length * Width * 4 * 2; }
        }

        // Зовнішній стан (координати та напрямок) передається ззовні
        public void Draw(Graphics g, float x, float y, bool toRight)
        {
            g.DrawImage(toRight ? sprite : spriteFlipped, x, y - Width / 2f, Length, Width);
        }

        private Bitmap CreateSprite()
        {
            Bitmap bmp = new Bitmap(Length, Width);
            using (Graphics g = Graphics.FromImage(bmp))
            using (SolidBrush body = new SolidBrush(BodyColor))
            using (SolidBrush glass = new SolidBrush(Color.LightSkyBlue))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // колеса
                int wheel = Width / 4;
                g.FillRectangle(Brushes.Black, Length / 6, 0, wheel * 2, wheel);
                g.FillRectangle(Brushes.Black, Length * 4 / 6 - wheel, 0, wheel * 2, wheel);
                g.FillRectangle(Brushes.Black, Length / 6, Width - wheel, wheel * 2, wheel);
                g.FillRectangle(Brushes.Black, Length * 4 / 6 - wheel, Width - wheel, wheel * 2, wheel);

                // кузов
                g.FillRectangle(body, 2, 3, Length - 4, Width - 6);
                g.DrawRectangle(Pens.Black, 2, 3, Length - 5, Width - 7);

                switch (Kind)
                {
                    case "Вантажівка":
                        g.FillRectangle(Brushes.WhiteSmoke, 3, 4, Length * 2 / 3, Width - 8);      // кузов-фургон
                        g.DrawRectangle(Pens.Gray, 3, 4, Length * 2 / 3, Width - 8);
                        g.FillRectangle(glass, Length - 12, 6, 6, Width - 12);                    // вікно кабіни
                        break;
                    case "Автобус":
                        for (int x = 8; x < Length - 16; x += 14)
                            g.FillRectangle(glass, x, 5, 10, Width - 10);                         // ряд вікон
                        g.FillRectangle(glass, Length - 10, 5, 6, Width - 10);
                        break;
                    default:
                        g.FillRectangle(glass, Length / 3, 6, Length / 3, Width - 12);            // дах з вікнами
                        g.FillRectangle(glass, Length * 2 / 3 + 2, 6, 5, Width - 12);             // лобове скло
                        break;
                }

                // фари спереду
                g.FillRectangle(Brushes.Yellow, Length - 4, 5, 3, 4);
                g.FillRectangle(Brushes.Yellow, Length - 4, Width - 9, 3, 4);
            }
            return bmp;
        }
    }
}
