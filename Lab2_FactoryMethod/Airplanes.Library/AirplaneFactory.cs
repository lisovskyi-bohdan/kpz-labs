using System;

namespace Airplanes.Library
{
    // Творець - абстрактний виробник літаків
    public abstract class AirplaneFactory
    {
        // Фабричний метод: який саме літак створити, вирішують підкласи
        public abstract Airplane CreateAirplane();

        // Загальний процес виробництва, однаковий для всіх заводів
        public Airplane ProduceAirplane()
        {
            Airplane plane = CreateAirplane();
            Console.WriteLine("1) Створено літак: " + plane.GetInfo());
            Console.WriteLine("2) Збирання фюзеляжу, крил і двигунів завершено.");
            Console.WriteLine("3) Випробувальний політ:");
            plane.TakeOff();
            plane.Land();
            Console.WriteLine("4) Літак передано замовнику.");
            return plane;
        }
    }

    // Конкретні творці - заводи різних виробників

    public class BoeingFactory : AirplaneFactory
    {
        public override Airplane CreateAirplane()
        {
            return new Boeing737();
        }
    }

    public class AirbusFactory : AirplaneFactory
    {
        public override Airplane CreateAirplane()
        {
            return new AirbusA320();
        }
    }

    public class EmbraerFactory : AirplaneFactory
    {
        public override Airplane CreateAirplane()
        {
            return new EmbraerE195();
        }
    }

    public class AntonovFactory : AirplaneFactory
    {
        public override Airplane CreateAirplane()
        {
            return new AntonovAn158();
        }
    }
}
