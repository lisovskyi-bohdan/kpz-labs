using System.Collections.Generic;
using AirlineFleet.Library;

namespace AirlineFleet.App
{
    // Клієнт: авіакомпанія працює з усіма літаками через базовий тип Airplane
    // і не знає, чи це базова модель, чи модель з декораторами
    public class Airline
    {
        private readonly List<Airplane> fleet = new List<Airplane>();

        public IReadOnlyList<Airplane> Fleet
        {
            get { return fleet; }
        }

        public void AddToFleet(Airplane airplane)
        {
            fleet.Add(airplane);
        }

        public void Clear()
        {
            fleet.Clear();
        }

        public decimal TotalPrice()
        {
            decimal sum = 0;
            foreach (Airplane a in fleet)
                sum += a.GetPrice();
            return sum;
        }

        public int TotalSeats()
        {
            int sum = 0;
            foreach (Airplane a in fleet)
                sum += a.GetSeats();
            return sum;
        }
    }
}
