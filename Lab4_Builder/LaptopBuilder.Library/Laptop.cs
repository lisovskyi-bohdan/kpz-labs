using System;

namespace LaptopBuilder.Library
{
    // Продукт - ноутбук, який збирається покроково
    public class Laptop
    {
        public string Type { get; set; } = "-";
        public string Processor { get; set; } = "-";
        public string Ram { get; set; } = "-";
        public string Storage { get; set; } = "-";
        public string Gpu { get; set; } = "-";
        public string Display { get; set; } = "-";
        public string Battery { get; set; } = "-";
        public string Os { get; set; } = "без ОС";
        public decimal Price { get; set; }

        public string ShowInfo()
        {
            return "Тип:          " + Type + Environment.NewLine +
                   "Процесор:     " + Processor + Environment.NewLine +
                   "ОЗП:          " + Ram + Environment.NewLine +
                   "Накопичувач:  " + Storage + Environment.NewLine +
                   "Відеокарта:   " + Gpu + Environment.NewLine +
                   "Екран:        " + Display + Environment.NewLine +
                   "Батарея:      " + Battery + Environment.NewLine +
                   "ОС:           " + Os + Environment.NewLine +
                   Environment.NewLine +
                   $"Ціна:         {Price:N0} грн";
        }
    }
}
