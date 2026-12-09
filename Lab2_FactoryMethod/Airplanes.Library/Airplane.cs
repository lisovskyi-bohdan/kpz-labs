using System;

namespace Airplanes.Library
{
    // Продукт - пасажирський літак
    public abstract class Airplane
    {
        protected string manufacturer;
        protected string model;
        protected string country;
        protected int passengers;
        protected int rangeKm;

        public string GetInfo()
        {
            return $"{manufacturer} {model} ({country}) - до {passengers} пасажирів, дальність {rangeKm} км";
        }

        public void TakeOff()
        {
            Console.WriteLine($"   {manufacturer} {model}: розбіг по смузі... зліт виконано.");
        }

        public void Land()
        {
            Console.WriteLine($"   {manufacturer} {model}: заходимо на посадку... посадку виконано.");
        }
    }
}
