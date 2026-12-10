using System.Collections.Generic;
using System.Drawing;

namespace Autobahn.Library
{
    // Фабрика легковаговиків: повертає вже створений об'єкт CarType
    // або створює новий, якщо такої моделі ще не було
    public class CarTypeFactory
    {
        public static readonly string[] Models = { "Седан", "Хетчбек", "Спорткар", "Мінівен", "Вантажівка", "Автобус" };

        private Dictionary<string, CarType> types = new Dictionary<string, CarType>();

        public int Count
        {
            get { return types.Count; }
        }

        public CarType GetCarType(string name)
        {
            CarType type;
            if (types.TryGetValue(name, out type))
                return type;                      // використовуємо вже існуючий об'єкт

            type = Create(name);                  // створюємо тільки один раз
            types.Add(name, type);
            return type;
        }

        public List<CarType> GetAll()
        {
            return new List<CarType>(types.Values);
        }

        private static CarType Create(string name)
        {
            switch (name)
            {
                case "Хетчбек": return new CarType(name, "Легковик", Color.SeaGreen, 52, 26, 120);
                case "Спорткар": return new CarType(name, "Легковик", Color.Red, 62, 24, 190);
                case "Мінівен": return new CarType(name, "Легковик", Color.Silver, 68, 28, 115);
                case "Вантажівка": return new CarType(name, "Вантажівка", Color.DarkSlateGray, 110, 32, 85);
                case "Автобус": return new CarType(name, "Автобус", Color.Gold, 120, 32, 95);
                default: return new CarType("Седан", "Легковик", Color.RoyalBlue, 60, 26, 135);
            }
        }
    }
}
