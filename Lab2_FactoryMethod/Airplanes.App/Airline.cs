using System;
using System.Collections.Generic;
using Airplanes.Library;

namespace Airplanes.App
{
    // Клієнт - авіакомпанія, яка замовляє літаки
    public class Airline
    {
        private string name;
        private List<Airplane> fleet;

        public Airline(string name)
        {
            this.name = name;
            fleet = new List<Airplane>();
        }

        // Авіакомпанія працює з будь-яким заводом через абстрактний клас
        public void OrderAirplane(AirplaneFactory factory)
        {
            Console.WriteLine();
            Console.WriteLine($"Авіакомпанія «{name}» оформила замовлення.");
            Airplane plane = factory.ProduceAirplane();
            fleet.Add(plane);
            Console.WriteLine($"Літак додано до парку. Усього літаків: {fleet.Count}");
        }

        public void ShowFleet()
        {
            Console.WriteLine();
            Console.WriteLine($"Парк авіакомпанії «{name}»:");
            if (fleet.Count == 0)
            {
                Console.WriteLine("   Літаків поки немає.");
                return;
            }
            for (int i = 0; i < fleet.Count; i++)
                Console.WriteLine($"   {i + 1}. {fleet[i].GetInfo()}");
        }
    }
}
