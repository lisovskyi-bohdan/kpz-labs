using LaptopBuilder.Library;

namespace LaptopBuilder.App
{
    // Клієнт: інтернет-магазин, який замовляє збирання ноутбука
    public class LaptopShop
    {
        public static readonly string[] Types = { "Офісний ноутбук", "Ігровий ноутбук", "Ультрабук" };

        private LaptopDirector director;

        public LaptopShop()
        {
            director = new LaptopDirector(new OfficeLaptopBuilder());
        }

        public static ILaptopBuilder CreateBuilder(string type)
        {
            switch (type)
            {
                case "Ігровий ноутбук": return new GamingLaptopBuilder();
                case "Ультрабук": return new UltrabookBuilder();
                default: return new OfficeLaptopBuilder();
            }
        }

        // Збирання одразу, без покрокового показу
        public Laptop OrderLaptop(string type, bool withOs)
        {
            ILaptopBuilder builder = CreateBuilder(type);
            director.SetBuilder(builder);
            if (withOs)
                director.BuildFull();
            else
                director.BuildWithoutOs();
            return builder.GetResult();
        }
    }
}
