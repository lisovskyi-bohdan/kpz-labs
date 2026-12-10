using System.Drawing;

namespace AirlineFleet.Library
{
    // Конкретні компоненти (ConcreteComponent): базові моделі літаків

    public class Boeing737 : Airplane
    {
        public override string GetDescription()
        {
            return "Boeing 737-800";
        }

        public override decimal GetPrice()
        {
            return 106.1m;
        }

        public override int GetSeats()
        {
            return 189;
        }

        public override int GetRangeKm()
        {
            return 5600;
        }

        public override void Draw(Graphics g, RectangleF area)
        {
            DrawAirframe(g, area, Color.White, Color.FromArgb(0, 51, 141), Color.FromArgb(0, 51, 141), "B");
        }
    }

    public class AirbusA320 : Airplane
    {
        public override string GetDescription()
        {
            return "Airbus A320neo";
        }

        public override decimal GetPrice()
        {
            return 110.6m;
        }

        public override int GetSeats()
        {
            return 180;
        }

        public override int GetRangeKm()
        {
            return 6300;
        }

        public override void Draw(Graphics g, RectangleF area)
        {
            DrawAirframe(g, area, Color.FromArgb(245, 245, 248), Color.FromArgb(200, 30, 45), Color.FromArgb(200, 30, 45), "A");
        }
    }

    public class EmbraerE195 : Airplane
    {
        public override string GetDescription()
        {
            return "Embraer E195";
        }

        public override decimal GetPrice()
        {
            return 66.6m;
        }

        public override int GetSeats()
        {
            return 120;
        }

        public override int GetRangeKm()
        {
            return 4200;
        }

        public override void Draw(Graphics g, RectangleF area)
        {
            DrawAirframe(g, area, Color.FromArgb(240, 242, 238), Color.FromArgb(0, 120, 90), Color.FromArgb(240, 170, 0), "E");
        }
    }
}
