namespace LaptopBuilder.Library
{
    // Конкретні будівельники. Ціни комплектуючих умовні (у гривнях)

    public class OfficeLaptopBuilder : ILaptopBuilder
    {
        private Laptop laptop;

        public OfficeLaptopBuilder() { Reset(); }

        public void Reset() { laptop = new Laptop { Type = "Офісний ноутбук" }; }
        public void BuildProcessor() { laptop.Processor = "Intel Core i5-1235U"; laptop.Price += 6000; }
        public void BuildRam() { laptop.Ram = "8 ГБ DDR4"; laptop.Price += 1000; }
        public void BuildStorage() { laptop.Storage = "SSD 512 ГБ"; laptop.Price += 1500; }
        public void BuildGpu() { laptop.Gpu = "Intel Iris Xe (вбудована)"; }
        public void BuildDisplay() { laptop.Display = "15,6\" Full HD IPS"; laptop.Price += 3000; }
        public void BuildBattery() { laptop.Battery = "41 Вт·год"; laptop.Price += 1200; }
        public void InstallOs() { laptop.Os = "Windows 11 Home"; laptop.Price += 4000; }
        public Laptop GetResult() { return laptop; }
    }

    public class GamingLaptopBuilder : ILaptopBuilder
    {
        private Laptop laptop;

        public GamingLaptopBuilder() { Reset(); }

        public void Reset() { laptop = new Laptop { Type = "Ігровий ноутбук" }; }
        public void BuildProcessor() { laptop.Processor = "Intel Core i7-13700H"; laptop.Price += 12000; }
        public void BuildRam() { laptop.Ram = "16 ГБ DDR5"; laptop.Price += 2500; }
        public void BuildStorage() { laptop.Storage = "SSD 1 ТБ"; laptop.Price += 3000; }
        public void BuildGpu() { laptop.Gpu = "NVIDIA GeForce RTX 4060, 8 ГБ"; laptop.Price += 15000; }
        public void BuildDisplay() { laptop.Display = "15,6\" Full HD IPS, 144 Гц"; laptop.Price += 5000; }
        public void BuildBattery() { laptop.Battery = "90 Вт·год"; laptop.Price += 2000; }
        public void InstallOs() { laptop.Os = "Windows 11 Home"; laptop.Price += 4000; }
        public Laptop GetResult() { return laptop; }
    }

    public class UltrabookBuilder : ILaptopBuilder
    {
        private Laptop laptop;

        public UltrabookBuilder() { Reset(); }

        public void Reset() { laptop = new Laptop { Type = "Ультрабук" }; }
        public void BuildProcessor() { laptop.Processor = "AMD Ryzen 7 7840U"; laptop.Price += 11000; }
        public void BuildRam() { laptop.Ram = "16 ГБ LPDDR5"; laptop.Price += 3000; }
        public void BuildStorage() { laptop.Storage = "SSD 1 ТБ"; laptop.Price += 3000; }
        public void BuildGpu() { laptop.Gpu = "AMD Radeon 780M (вбудована)"; }
        public void BuildDisplay() { laptop.Display = "14\" 2,8K OLED"; laptop.Price += 9000; }
        public void BuildBattery() { laptop.Battery = "75 Вт·год"; laptop.Price += 2500; }
        public void InstallOs() { laptop.Os = "Windows 11 Pro"; laptop.Price += 7000; }
        public Laptop GetResult() { return laptop; }
    }
}
