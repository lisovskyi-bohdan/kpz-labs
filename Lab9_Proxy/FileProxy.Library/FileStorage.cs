using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace FileProxy.Library
{
    // Реальний суб'єкт (RealSubject): безпосередньо працює з файлами на диску.
    // Не перевіряє права доступу і коректність даних, не кешує вміст.
    public class FileStorage : IFileStorage
    {
        private readonly string folder;
        private readonly Action<string> log;

        public FileStorage(string folder, Action<string> log)
        {
            this.folder = folder;
            this.log = log;

            Log("Ініціалізація сховища: " + folder);
            Thread.Sleep(500);      // імітація "дорогого" створення об'єкта (підключення до сховища)

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
                CreateSampleFiles();
            }
        }

        public List<string> GetFiles()
        {
            Log("Читання списку файлів з диска");
            List<string> names = new List<string>();
            foreach (string path in Directory.GetFiles(folder, "*.txt"))
            {
                names.Add(Path.GetFileName(path));
            }
            names.Sort();
            return names;
        }

        public string ReadFile(string name)
        {
            Log("Читання файлу з диска: " + name);
            Thread.Sleep(200);      // імітація повільного доступу до диска
            return File.ReadAllText(Path.Combine(folder, name));
        }

        public void WriteFile(string name, string content)
        {
            Log("Запис файлу на диск: " + name);
            File.WriteAllText(Path.Combine(folder, name), content);
        }

        public void DeleteFile(string name)
        {
            Log("Видалення файлу з диска: " + name);
            File.Delete(Path.Combine(folder, name));
        }

        private void CreateSampleFiles()
        {
            File.WriteAllText(Path.Combine(folder, "readme.txt"),
                "Тестова папка лабораторної роботи № 9 (патерн Proxy)." + Environment.NewLine +
                "Файли в цій папці можна читати, створювати, редагувати та видаляти з програми.");
            File.WriteAllText(Path.Combine(folder, "notes.txt"),
                "Proxy перевіряє права доступу, ім'я файлу та розмір вмісту," + Environment.NewLine +
                "створює реальний об'єкт лише за потреби і кешує прочитані файли.");
            File.WriteAllText(Path.Combine(folder, "plan.txt"),
                "1. Здати лабораторну роботу № 8" + Environment.NewLine +
                "2. Здати лабораторну роботу № 9");
            Log("Створено папку з тестовими файлами");
        }

        private void Log(string message)
        {
            if (log != null)
                log("[FileStorage] " + message);
        }
    }
}
