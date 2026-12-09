using System.Collections.Generic;
using LaptopStore.Library;

namespace LaptopStore.App
{
    // Клієнт прототипу: зберігає всі об'єкти та створює копії обраного
    public class DeviceCatalog
    {
        private List<Device> items = new List<Device>();

        public int Count
        {
            get { return items.Count; }
        }

        public void Add(Device device)
        {
            items.Add(device);
        }

        public Device Get(int index)
        {
            return items[index];
        }

        // Створити count копій об'єкта з номером index.
        // Каталог не знає конкретного класу об'єкта - він просто викликає Clone()
        public List<Device> CloneItem(int index, int count)
        {
            List<Device> copies = new List<Device>();
            Device original = items[index];
            for (int i = 0; i < count; i++)
            {
                Device copy = original.Clone();
                items.Add(copy);
                copies.Add(copy);
            }
            return copies;
        }

        public List<Device> GetAll()
        {
            return new List<Device>(items);
        }
    }
}
