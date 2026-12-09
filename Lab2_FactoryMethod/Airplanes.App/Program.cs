using System;
using System.Text;
using Airplanes.Library;

namespace Airplanes.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Airline airline = new Airline("Дніпро Ейр");

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== Каталог виробників пасажирських літаків =====");
                Console.WriteLine("1 - Boeing (США)");
                Console.WriteLine("2 - Airbus (Європа)");
                Console.WriteLine("3 - Embraer (Бразилія)");
                Console.WriteLine("4 - Антонов (Україна)");
                Console.WriteLine("5 - Показати парк авіакомпанії");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                AirplaneFactory factory = null;

                // Тільки тут програма знає про конкретні заводи
                switch (choice)
                {
                    case "1": factory = new BoeingFactory(); break;
                    case "2": factory = new AirbusFactory(); break;
                    case "3": factory = new EmbraerFactory(); break;
                    case "4": factory = new AntonovFactory(); break;
                    case "5": airline.ShowFleet(); break;
                    case "0":
                    case null:
                        return;
                    default:
                        Console.WriteLine("Немає такого пункту.");
                        break;
                }

                if (factory != null)
                    airline.OrderAirplane(factory);
            }
        }
    }
}
