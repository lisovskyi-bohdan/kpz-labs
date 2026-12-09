using System;

namespace QueueSystem.Library
{
    // Одинак: журнал дій користувачів. Записи зберігаються у файл через DocumentSaver
    public class Logger
    {
        private static Logger instance;
        private static readonly object locker = new object();

        private string logFileName = "queue_log.txt";
        private DocumentSaver saver;   // Logger зберігає лог за допомогою DocumentSaver

        private Logger()
        {
            saver = DocumentSaver.GetInstance();
        }

        public static Logger GetInstance()
        {
            lock (locker)
            {
                if (instance == null)
                    instance = new Logger();
                return instance;
            }
        }

        public string LogFileName
        {
            get { return logFileName; }
        }

        public void Log(string message)
        {
            saver.Append(logFileName, $"{DateTime.Now:dd.MM.yyyy HH:mm:ss} | INFO  | {message}");
        }

        public void LogError(string message)
        {
            saver.Append(logFileName, $"{DateTime.Now:dd.MM.yyyy HH:mm:ss} | ERROR | {message}");
        }
    }
}
