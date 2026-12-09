using System;
using System.IO;
using System.Text;

namespace QueueSystem.Library
{
    // Одинак: глобальна точка доступу до репозиторію документів
    public class DocumentSaver
    {
        private static DocumentSaver instance;
        private static readonly object locker = new object();

        private string repositoryPath;

        private DocumentSaver()
        {
            repositoryPath = Path.Combine(AppContext.BaseDirectory, "Documents");
            Directory.CreateDirectory(repositoryPath);
        }

        public static DocumentSaver GetInstance()
        {
            lock (locker)
            {
                if (instance == null)
                    instance = new DocumentSaver();
                return instance;
            }
        }

        public string RepositoryPath
        {
            get { return repositoryPath; }
        }

        // Записати файл повністю
        public void Save(string fileName, string text)
        {
            lock (locker)
            {
                File.WriteAllText(GetFullPath(fileName), text, Encoding.UTF8);
            }
        }

        // Дописати рядок у кінець файлу
        public void Append(string fileName, string text)
        {
            lock (locker)
            {
                File.AppendAllText(GetFullPath(fileName), text + Environment.NewLine, Encoding.UTF8);
            }
        }

        // Прочитати файл (якщо його ще немає - повертається порожній рядок)
        public string Load(string fileName)
        {
            lock (locker)
            {
                string path = GetFullPath(fileName);
                if (!File.Exists(path))
                    return "";
                return File.ReadAllText(path, Encoding.UTF8);
            }
        }

        private string GetFullPath(string fileName)
        {
            return Path.Combine(repositoryPath, fileName);
        }
    }
}
