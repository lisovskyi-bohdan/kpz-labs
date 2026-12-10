using System;
using System.Collections.Generic;
using System.Drawing;
using Autobahn.Library;

namespace Autobahn.App
{
    // Клієнт: автобан, на якому рухаються машини. Отримує моделі тільки через фабрику легковаговиків
    public class Highway
    {
        public const int LaneCount = 6;
        public const float PixelsPerKmh = 1.2f;

        private List<Car> cars = new List<Car>();
        private CarTypeFactory factory = new CarTypeFactory();
        private Random random = new Random();

        public int RoadWidth { get; set; } = 1000;

        public int CarCount
        {
            get { return cars.Count; }
        }

        public CarTypeFactory Factory
        {
            get { return factory; }
        }

        public void AddCars(int count, List<string> models)
        {
            if (models.Count == 0)
                return;

            for (int i = 0; i < count; i++)
            {
                string model = models[random.Next(models.Count)];
                CarType type = factory.GetCarType(model);          // спільний об'єкт моделі
                int lane = random.Next(LaneCount);
                float desired = (float)(type.MaxSpeedKmh * (0.75 + 0.25 * random.NextDouble()));
                float x = FindSpawnX(lane, type.Length);
                cars.Add(new Car(type, lane, x, desired));
            }
        }

        public void Clear()
        {
            cars.Clear();
            factory = new CarTypeFactory();
        }

        public void Update(float seconds)
        {
            for (int lane = 0; lane < LaneCount; lane++)
            {
                List<Car> laneCars = GetLaneCars(lane);
                for (int i = 0; i < laneCars.Count; i++)
                {
                    Car car = laneCars[i];
                    if (i == 0)
                    {
                        car.Speed = car.DesiredSpeed;
                        continue;
                    }
                    Car ahead = laneCars[i - 1];
                    float gap = car.ToRight
                        ? ahead.X - (car.X + car.Type.Length)
                        : car.X - (ahead.X + ahead.Type.Length);

                    if (gap < 25)
                        car.Speed = Math.Min(car.DesiredSpeed, ahead.Speed * 0.9f);
                    else if (gap < 70)
                        car.Speed = Math.Min(car.DesiredSpeed, ahead.Speed);
                    else
                        car.Speed = car.DesiredSpeed;
                }
            }

            foreach (Car car in cars)
            {
                car.Move(seconds, PixelsPerKmh);
                // машина виїхала за межі екрана - повертаємо її в кінець черги на своїй смузі
                if (car.ToRight && car.X > RoadWidth + 20)
                    car.X = Math.Min(MinX(car.Lane, car), 0) - car.Type.Length - 40;
                else if (!car.ToRight && car.X + car.Type.Length < -20)
                    car.X = Math.Max(MaxRight(car.Lane, car), RoadWidth) + 40;
            }
        }

        public void Draw(Graphics g, Func<int, float> laneY)
        {
            foreach (Car car in cars)
                car.Draw(g, laneY(car.Lane));
        }

        public int CountUsage(CarType type)
        {
            int n = 0;
            foreach (Car car in cars)
                if (car.Type == type)
                    n++;
            return n;
        }

        // Пам'ять з патерном: кожна модель зберігається один раз
        public long MemoryWithFlyweight()
        {
            long bytes = (long)cars.Count * Car.ExtrinsicBytes;
            foreach (CarType t in factory.GetAll())
                bytes += t.SpriteBytes;
            return bytes;
        }

        // Пам'ять без патерну: кожна машина мала б власну копію зображень
        public long MemoryWithoutFlyweight()
        {
            long bytes = 0;
            foreach (Car car in cars)
                bytes += car.Type.SpriteBytes + Car.ExtrinsicBytes;
            return bytes;
        }

        // Машини смуги в порядку руху: першою йде та, що попереду
        private List<Car> GetLaneCars(int lane)
        {
            List<Car> list = new List<Car>();
            foreach (Car c in cars)
                if (c.Lane == lane)
                    list.Add(c);
            bool toRight = lane >= 3;
            list.Sort((a, b) => toRight ? b.X.CompareTo(a.X) : a.X.CompareTo(b.X));
            return list;
        }

        // Спробувати поставити машину у вільне місце на екрані, інакше - в чергу за екраном
        private float FindSpawnX(int lane, int length)
        {
            for (int attempt = 0; attempt < 15; attempt++)
            {
                float x = random.Next(0, Math.Max(1, RoadWidth - length));
                if (IsFree(lane, x, length))
                    return x;
            }
            return lane >= 3
                ? Math.Min(MinX(lane, null), 0) - length - 40
                : Math.Max(MaxRight(lane, null), RoadWidth) + 40;
        }

        private bool IsFree(int lane, float x, int length)
        {
            foreach (Car c in cars)
                if (c.Lane == lane && x < c.X + c.Type.Length + 30 && c.X < x + length + 30)
                    return false;
            return true;
        }

        private float MinX(int lane, Car except)
        {
            float min = float.MaxValue;
            foreach (Car c in cars)
                if (c.Lane == lane && c != except && c.X < min)
                    min = c.X;
            return min;
        }

        private float MaxRight(int lane, Car except)
        {
            float max = float.MinValue;
            foreach (Car c in cars)
                if (c.Lane == lane && c != except && c.X + c.Type.Length > max)
                    max = c.X + c.Type.Length;
            return max;
        }
    }
}
