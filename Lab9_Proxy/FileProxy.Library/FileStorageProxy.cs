using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace FileProxy.Library
{
    // Замісник (Proxy): реалізує той самий інтерфейс, що й FileStorage, і контролює доступ до нього:
    //  - лінива ініціалізація: реальний об'єкт створюється лише при першому зверненні;
    //  - захист: перевірка прав ролі користувача;
    //  - перевірка вхідних даних: ім'я файлу та розмір вмісту;
    //  - кешування: повторне читання файлу без звернення до диска.
    public class FileStorageProxy : IFileStorage
    {
        private const int MaxContentLength = 10000;
        private static readonly Regex NamePattern = new Regex(@"^[\w\- ]+\.txt$");

        private readonly string folder;
        private readonly Action<string> log;
        private readonly Dictionary<string, string> cache = new Dictionary<string, string>();
        private FileStorage realStorage;
        private UserRole role;

        public FileStorageProxy(string folder, UserRole role, Action<string> log)
        {
            this.folder = folder;
            this.role = role;
            this.log = log;
            Log("Створено замісник. Реальний об'єкт FileStorage ще не створено");
        }

        public UserRole Role
        {
            get { return role; }
            set
            {
                role = value;
                Log("Поточна роль: " + RoleName(role));
            }
        }

        public bool IsRealCreated
        {
            get { return realStorage != null; }
        }

        public int DiskReads { get; private set; }
        public int CacheHits { get; private set; }
        public int DeniedCount { get; private set; }

        public List<string> GetFiles()
        {
            return GetRealStorage().GetFiles();
        }

        public string ReadFile(string name)
        {
            CheckName(name);

            string content;
            if (cache.TryGetValue(name, out content))
            {
                CacheHits++;
                Log("Файл «" + name + "» повернуто з кешу без звернення до диска");
                return content;
            }

            content = GetRealStorage().ReadFile(name);
            DiskReads++;
            cache[name] = content;
            Log("Файл «" + name + "» збережено в кеш");
            return content;
        }

        public void WriteFile(string name, string content)
        {
            CheckAccess(UserRole.User, "створення та редагування файлів");
            CheckName(name);
            if (content == null)
                content = "";
            if (content.Length > MaxContentLength)
                Deny(new ArgumentException("Вміст файлу перевищує " + MaxContentLength + " символів."));

            GetRealStorage().WriteFile(name, content);
            cache[name] = content;
            Log("Файл «" + name + "» записано, кеш оновлено");
        }

        public void DeleteFile(string name)
        {
            CheckAccess(UserRole.Admin, "видалення файлів");
            CheckName(name);

            GetRealStorage().DeleteFile(name);
            cache.Remove(name);
            Log("Файл «" + name + "» видалено з кешу");
        }

        public static string RoleName(UserRole role)
        {
            switch (role)
            {
                case UserRole.Guest: return "Гість";
                case UserRole.User: return "Користувач";
                case UserRole.Admin: return "Адміністратор";
                default: return role.ToString();
            }
        }

        // Лінива ініціалізація реального об'єкта
        private FileStorage GetRealStorage()
        {
            if (realStorage == null)
            {
                Log("Перше звернення — створюю реальний об'єкт FileStorage");
                realStorage = new FileStorage(folder, log);
            }
            return realStorage;
        }

        private void CheckAccess(UserRole required, string action)
        {
            if (role < required)
            {
                Deny(new UnauthorizedAccessException(
                    "Роль «" + RoleName(role) + "» не має права на " + action + "."));
            }
        }

        private void CheckName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || !NamePattern.IsMatch(name))
            {
                Deny(new ArgumentException("Некоректне ім'я файлу «" + name + "». Дозволено літери, цифри, " +
                                           "пробіл, «_» та «-», розширення — .txt."));
            }
        }

        private void Deny(Exception error)
        {
            DeniedCount++;
            Log("Відмовлено: " + error.Message);
            throw error;
        }

        private void Log(string message)
        {
            if (log != null)
                log("[Proxy] " + message);
        }
    }
}
