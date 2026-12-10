using System.Drawing;

namespace Autobahn.Library
{
    // Контекст: окрема машина на дорозі. Зберігає тільки зовнішній (унікальний) стан
    // та посилання на спільний об'єкт CarType
    public class Car
    {
        public const int ExtrinsicBytes = 4 * 4 + 8;   // X, Lane, Speed, DesiredSpeed + посилання

        public float X { get; set; }
        public int Lane { get; private set; }
        public float Speed { get; set; }                // поточна швидкість, км/год
        public float DesiredSpeed { get; private set; } // бажана швидкість водія, км/год
        public CarType Type { get; private set; }

        public Car(CarType type, int lane, float x, float desiredSpeed)
        {
            Type = type;
            Lane = lane;
            X = x;
            DesiredSpeed = desiredSpeed;
            Speed = desiredSpeed;
        }

        // Смуги 0-2 - рух ліворуч, смуги 3-5 - рух праворуч
        public bool ToRight
        {
            get { return Lane >= 3; }
        }

        public void Move(float seconds, float pixelsPerKmh)
        {
            float dx = Speed * pixelsPerKmh * seconds;
            X += ToRight ? dx : -dx;
        }

        public void Draw(Graphics g, float laneY)
        {
            Type.Draw(g, X, laneY, ToRight);
        }
    }
}
