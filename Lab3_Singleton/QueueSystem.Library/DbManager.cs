using System.Collections.Generic;

namespace QueueSystem.Library
{
    // Одинак: глобальна точка доступу до бази даних талонів.
    // Для навчального проєкту база даних імітується списком у пам'яті.
    public class DbManager
    {
        private static DbManager instance;
        private static readonly object locker = new object();

        private string connectionString = "Data Source=queue.db";
        private bool isConnected;
        private Logger logger;          // DbManager логує операції за допомогою Logger

        private List<Ticket> tickets = new List<Ticket>();
        private int lastId;

        private DbManager()
        {
            logger = Logger.GetInstance();
        }

        public static DbManager GetInstance()
        {
            lock (locker)
            {
                if (instance == null)
                    instance = new DbManager();
                return instance;
            }
        }

        public bool IsConnected
        {
            get { return isConnected; }
        }

        public void Connect()
        {
            if (isConnected)
                return;
            isConnected = true;
            logger.Log($"БД: підключення ({connectionString})");
        }

        public void Disconnect()
        {
            if (!isConnected)
                return;
            isConnected = false;
            logger.Log("БД: відключення");
        }

        public void AddTicket(Ticket ticket)
        {
            CheckConnection();
            lock (locker)
            {
                lastId++;
                ticket.Id = lastId;
                tickets.Add(ticket);
            }
            logger.Log($"БД: додано талон {ticket.Number} ({ticket.ServiceType})");
        }

        // Перший талон, що очікує, для вказаної послуги (або null, якщо черга порожня)
        public Ticket GetNextTicket(string serviceType)
        {
            CheckConnection();
            Ticket result = null;
            lock (locker)
            {
                foreach (Ticket t in tickets)
                {
                    if (t.Status == Ticket.Waiting && t.ServiceType == serviceType)
                    {
                        result = t;
                        break;
                    }
                }
            }
            logger.Log(result == null
                ? $"БД: для послуги «{serviceType}» талонів у черзі немає"
                : $"БД: наступний талон для послуги «{serviceType}» - {result.Number}");
            return result;
        }

        public void UpdateStatus(int ticketId, string status)
        {
            CheckConnection();
            Ticket found = null;
            lock (locker)
            {
                foreach (Ticket t in tickets)
                {
                    if (t.Id == ticketId)
                    {
                        t.Status = status;
                        found = t;
                        break;
                    }
                }
            }
            if (found == null)
                logger.LogError($"БД: талон з Id={ticketId} не знайдено");
            else
                logger.Log($"БД: статус талона {found.Number} змінено на «{status}»");
        }

        // Копія списку талонів для відображення у формах
        public List<Ticket> GetTickets()
        {
            CheckConnection();
            lock (locker)
            {
                return new List<Ticket>(tickets);
            }
        }

        private void CheckConnection()
        {
            if (!isConnected)
            {
                logger.LogError("БД: звернення без підключення, виконується автоматичне підключення");
                Connect();
            }
        }
    }
}
