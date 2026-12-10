using System.Drawing;

namespace AirlineFleet.Library
{
    // Декоратор (Decorator): успадковується від Airplane і зберігає посилання
    // на літак, який він "обгортає". За замовчуванням усі виклики передаються
    // загорнутому об'єкту.
    public abstract class AirplaneDecorator : Airplane
    {
        protected Airplane airplane;

        public AirplaneDecorator(Airplane airplane)
        {
            this.airplane = airplane;
        }

        public override string GetDescription()
        {
            return airplane.GetDescription();
        }

        public override decimal GetPrice()
        {
            return airplane.GetPrice();
        }

        public override int GetSeats()
        {
            return airplane.GetSeats();
        }

        public override int GetRangeKm()
        {
            return airplane.GetRangeKm();
        }

        public override void Draw(Graphics g, RectangleF area)
        {
            airplane.Draw(g, area);
        }
    }
}
