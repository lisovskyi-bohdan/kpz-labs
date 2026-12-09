namespace TransformerGame.Library
{
    // Адаптовані класи (Adaptee): готовий транспорт з власними методами та одиницями виміру.
    // Ці класи не реалізують ITransport і не змінюються

    // Автомобіль: рух у кілометрах, швидкість у км/год
    public class Car
    {
        public double SpeedKmh { get; } = 120;

        public string Drive(double km)
        {
            return $"Car.Drive({km:F3} км)";
        }

        public string ShowWheels()
        {
            return "Автомобіль: низькі колеса, обтічний кузов";
        }
    }

    // Катер: рух у морських милях, швидкість у вузлах
    public class Boat
    {
        public double SpeedKnots { get; } = 30;

        public string Sail(double nauticalMiles)
        {
            return $"Boat.Sail({nauticalMiles:F3} мор. миль)";
        }

        public string ShowHull()
        {
            return "Катер: колеса складено, з'явились корпус-поплавець і гвинт";
        }
    }

    // Баггі: рух у метрах, швидкість у м/с
    public class DuneBuggy
    {
        public double SpeedMs { get; } = 15;

        public string Ride(int meters)
        {
            return $"DuneBuggy.Ride({meters} м)";
        }

        public string ShowTires()
        {
            return "Баггі: широкі шини низького тиску, високий кліренс";
        }
    }

    // Гусеничний всюдихід: працює задану кількість хвилин, швидкість у км/год
    public class Crawler
    {
        public double SpeedKmh { get; } = 25;

        public string RunTracks(double minutes)
        {
            return $"Crawler.RunTracks({minutes:F2} хв)";
        }

        public string ShowTracks()
        {
            return "Всюдихід: колеса замінено гусеницями";
        }
    }
}
