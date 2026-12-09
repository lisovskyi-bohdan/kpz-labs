using TransformerGame.Library;

namespace TransformerGame.App
{
    // Клієнт: трансформер працює з будь-яким транспортом тільки через інтерфейс ITransport
    public class Transformer
    {
        private string name;
        private RoadType road;
        private ITransport transport;

        public Transformer(string name)
        {
            this.name = name;
            ChangeRoad(RoadType.Asphalt);
        }

        public RoadType Road
        {
            get { return road; }
        }

        public ITransport Transport
        {
            get { return transport; }
        }

        // При зміні дороги трансформер перетворюється: підставляється потрібний адаптер
        public string ChangeRoad(RoadType road)
        {
            this.road = road;
            switch (road)
            {
                case RoadType.Water: transport = new BoatAdapter(new Boat()); break;
                case RoadType.Sand: transport = new BuggyAdapter(new DuneBuggy()); break;
                case RoadType.Ground: transport = new CrawlerAdapter(new Crawler()); break;
                default: transport = new CarAdapter(new Car()); break;
            }
            return $"Дорога «{RoadName(road)}» - {name} перетворюється: {transport.GetLook()}";
        }

        public string Move(double distanceKm)
        {
            return transport.Move(distanceKm);
        }

        public string ShowInfo()
        {
            return $"{name}: {transport.GetLook()}. Швидкість {transport.GetSpeed():F1} км/год";
        }

        public static string RoadName(RoadType road)
        {
            switch (road)
            {
                case RoadType.Water: return "Вода";
                case RoadType.Sand: return "Пісок";
                case RoadType.Ground: return "Ґрунт";
                default: return "Асфальт";
            }
        }
    }
}
