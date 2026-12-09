namespace Airplanes.Library
{
    // Конкретні продукти - моделі літаків різних виробників

    public class Boeing737 : Airplane
    {
        public Boeing737()
        {
            manufacturer = "Boeing";
            model = "737-800";
            country = "США";
            passengers = 189;
            rangeKm = 5436;
        }
    }

    public class AirbusA320 : Airplane
    {
        public AirbusA320()
        {
            manufacturer = "Airbus";
            model = "A320neo";
            country = "Європа";
            passengers = 194;
            rangeKm = 6300;
        }
    }

    public class EmbraerE195 : Airplane
    {
        public EmbraerE195()
        {
            manufacturer = "Embraer";
            model = "E195-E2";
            country = "Бразилія";
            passengers = 146;
            rangeKm = 4815;
        }
    }

    public class AntonovAn158 : Airplane
    {
        public AntonovAn158()
        {
            manufacturer = "Антонов";
            model = "Ан-158";
            country = "Україна";
            passengers = 99;
            rangeKm = 2500;
        }
    }
}
