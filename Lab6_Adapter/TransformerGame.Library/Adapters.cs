namespace TransformerGame.Library
{
    // Адаптери: реалізують ITransport і переводять виклики та одиниці виміру
    // у формат, який розуміє адаптований клас

    public class CarAdapter : ITransport
    {
        private Car car;

        public CarAdapter(Car car)
        {
            this.car = car;
        }

        public string Move(double distanceKm)
        {
            return car.Drive(distanceKm);                 // одиниці збігаються
        }

        public double GetSpeed()
        {
            return car.SpeedKmh;
        }

        public string GetLook()
        {
            return car.ShowWheels();
        }
    }

    public class BoatAdapter : ITransport
    {
        private Boat boat;

        public BoatAdapter(Boat boat)
        {
            this.boat = boat;
        }

        public string Move(double distanceKm)
        {
            return boat.Sail(distanceKm / 1.852);          // км -> морські милі
        }

        public double GetSpeed()
        {
            return boat.SpeedKnots * 1.852;                // вузли -> км/год
        }

        public string GetLook()
        {
            return boat.ShowHull();
        }
    }

    public class BuggyAdapter : ITransport
    {
        private DuneBuggy buggy;

        public BuggyAdapter(DuneBuggy buggy)
        {
            this.buggy = buggy;
        }

        public string Move(double distanceKm)
        {
            return buggy.Ride((int)(distanceKm * 1000));   // км -> метри
        }

        public double GetSpeed()
        {
            return buggy.SpeedMs * 3.6;                    // м/с -> км/год
        }

        public string GetLook()
        {
            return buggy.ShowTires();
        }
    }

    public class CrawlerAdapter : ITransport
    {
        private Crawler crawler;

        public CrawlerAdapter(Crawler crawler)
        {
            this.crawler = crawler;
        }

        public string Move(double distanceKm)
        {
            double minutes = distanceKm / crawler.SpeedKmh * 60;   // відстань -> хвилини роботи гусениць
            return crawler.RunTracks(minutes);
        }

        public double GetSpeed()
        {
            return crawler.SpeedKmh;
        }

        public string GetLook()
        {
            return crawler.ShowTracks();
        }
    }
}
