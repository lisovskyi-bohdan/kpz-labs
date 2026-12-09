using System;
using System.Collections.Generic;

namespace LaptopStore.Library
{
    // Продукт будівельника і одночасно конкретний прототип
    public class Laptop : Device
    {
        public string Processor { get; set; } = "-";
        public string Ram { get; set; } = "-";
        public string Storage { get; set; } = "-";
        public string Gpu { get; set; } = "-";
        public string Display { get; set; } = "-";
        public string Battery { get; set; } = "-";
        public string Os { get; set; } = "без ОС";
        public List<string> Accessories { get; private set; }

        public Laptop()
        {
            Accessories = new List<string>();
        }

        // Конструктор копіювання
        public Laptop(Laptop source) : base(source)
        {
            Processor = source.Processor;
            Ram = source.Ram;
            Storage = source.Storage;
            Gpu = source.Gpu;
            Display = source.Display;
            Battery = source.Battery;
            Os = source.Os;
            // Глибоке копіювання: у копії свій власний список аксесуарів
            Accessories = new List<string>(source.Accessories);
        }

        public override Device Clone()
        {
            return new Laptop(this);
        }

        public override string ShowInfo()
        {
            string accessories = Accessories.Count == 0 ? "немає" : string.Join(", ", Accessories);
            return "Серійний номер: " + SerialNumber + Environment.NewLine +
                   "Скопійовано з:  " + ClonedFrom + Environment.NewLine +
                   Environment.NewLine +
                   "Тип:            " + Type + Environment.NewLine +
                   "Процесор:       " + Processor + Environment.NewLine +
                   "ОЗП:            " + Ram + Environment.NewLine +
                   "Накопичувач:    " + Storage + Environment.NewLine +
                   "Відеокарта:     " + Gpu + Environment.NewLine +
                   "Екран:          " + Display + Environment.NewLine +
                   "Батарея:        " + Battery + Environment.NewLine +
                   "ОС:             " + Os + Environment.NewLine +
                   "Аксесуари:      " + accessories + Environment.NewLine +
                   Environment.NewLine +
                   $"Ціна:           {Price:N0} грн";
        }
    }
}
