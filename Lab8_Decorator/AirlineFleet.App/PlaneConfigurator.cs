using System;
using System.Collections.Generic;
using System.Text;
using AirlineFleet.Library;

namespace AirlineFleet.App
{
    // Клієнт: збирає конфігурацію літака, по черзі "обгортаючи"
    // базову модель обраними декораторами
    public class PlaneConfigurator
    {
        public static readonly string[] Models = { "Boeing 737-800", "Airbus A320neo", "Embraer E195" };
        public static readonly string[] Options = { "Wi-Fi на борту", "Бізнес-клас", "Додатковий паливний бак", "Розважальна система" };

        private readonly List<string> applied = new List<string>();

        public string Model { get; private set; } = Models[0];

        public IReadOnlyList<string> Applied
        {
            get { return applied; }
        }

        public void SetModel(string model)
        {
            Model = model;
        }

        public bool AddOption(string option)
        {
            if (applied.Contains(option))
                return false;
            applied.Add(option);
            return true;
        }

        public void RemoveLast()
        {
            if (applied.Count > 0)
                applied.RemoveAt(applied.Count - 1);
        }

        public void Reset()
        {
            applied.Clear();
        }

        // Побудова об'єкта: базовий літак + декоратори в порядку додавання
        public Airplane Build()
        {
            Airplane plane = CreateBase(Model);
            foreach (string option in applied)
            {
                plane = Wrap(plane, option);
            }
            return plane;
        }

        // Структура вкладеності об'єктів (від зовнішнього декоратора до базового літака)
        public string GetChain()
        {
            List<string> names = new List<string>();
            Airplane plane = CreateBase(Model);
            names.Add(plane.GetType().Name);
            foreach (string option in applied)
            {
                plane = Wrap(plane, option);
                names.Add(plane.GetType().Name);
            }

            StringBuilder sb = new StringBuilder();
            int level = 0;
            for (int i = names.Count - 1; i >= 0; i--)
            {
                if (level > 0)
                    sb.Append(new string(' ', (level - 1) * 3)).Append("└─ ");
                sb.AppendLine(names[i]);
                level++;
            }
            return sb.ToString();
        }

        private static Airplane CreateBase(string model)
        {
            switch (model)
            {
                case "Boeing 737-800": return new Boeing737();
                case "Airbus A320neo": return new AirbusA320();
                case "Embraer E195": return new EmbraerE195();
                default: throw new ArgumentException("Невідома модель: " + model);
            }
        }

        private static Airplane Wrap(Airplane plane, string option)
        {
            switch (option)
            {
                case "Wi-Fi на борту": return new WiFiDecorator(plane);
                case "Бізнес-клас": return new BusinessClassDecorator(plane);
                case "Додатковий паливний бак": return new ExtraFuelTankDecorator(plane);
                case "Розважальна система": return new EntertainmentDecorator(plane);
                default: throw new ArgumentException("Невідома опція: " + option);
            }
        }
    }
}
