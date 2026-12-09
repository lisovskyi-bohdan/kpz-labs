namespace LaptopStore.Library
{
    // Прототип: базовий клас пристрою з конструктором копіювання та абстрактним методом Clone()
    public abstract class Device
    {
        private static int lastSerial = 1000;

        public string Type { get; set; }
        public string SerialNumber { get; private set; }
        public string ClonedFrom { get; private set; }
        public decimal Price { get; set; }

        protected Device()
        {
            Type = "-";
            SerialNumber = NewSerialNumber();
            ClonedFrom = "-";
        }

        // Конструктор копіювання: переносить дані з іншого об'єкта.
        // Копія отримує власний серійний номер і запам'ятовує, з якого об'єкта її створено
        protected Device(Device source)
        {
            Type = source.Type;
            Price = source.Price;
            SerialNumber = NewSerialNumber();
            ClonedFrom = source.SerialNumber;
        }

        public abstract Device Clone();

        public abstract string ShowInfo();

        private static string NewSerialNumber()
        {
            lastSerial++;
            return "SN-" + lastSerial;
        }
    }
}
