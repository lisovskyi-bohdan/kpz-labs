using System.Collections.Generic;

namespace FileProxy.Library
{
    // Суб'єкт (Subject): спільний інтерфейс для реального сховища файлів і проксі,
    // завдяки якому клієнт працює з ними однаково
    public interface IFileStorage
    {
        List<string> GetFiles();
        string ReadFile(string name);
        void WriteFile(string name, string content);
        void DeleteFile(string name);
    }
}
