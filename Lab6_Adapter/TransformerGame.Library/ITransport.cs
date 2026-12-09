namespace TransformerGame.Library
{
    // Цільовий інтерфейс: так трансформер хоче працювати з будь-яким транспортом
    public interface ITransport
    {
        // Рух на відстань у кілометрах. Повертає опис того, що виконав транспорт
        string Move(double distanceKm);

        // Швидкість у км/год
        double GetSpeed();

        // Опис зовнішнього вигляду
        string GetLook();
    }

    // Типи дороги
    public enum RoadType
    {
        Asphalt,
        Water,
        Sand,
        Ground
    }
}
