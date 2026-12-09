namespace LaptopBuilder.Library
{
    // Інтерфейс будівельника: кроки збирання ноутбука
    public interface ILaptopBuilder
    {
        void Reset();
        void BuildProcessor();
        void BuildRam();
        void BuildStorage();
        void BuildGpu();
        void BuildDisplay();
        void BuildBattery();
        void InstallOs();
        Laptop GetResult();
    }
}
