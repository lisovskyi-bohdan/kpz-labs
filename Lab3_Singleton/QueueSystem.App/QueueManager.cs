using System;
using System.Collections.Generic;
using QueueSystem.Library;

namespace QueueSystem.App
{
    // Клієнт: логіка електронної черги. Кожна форма створює свій QueueManager,
    // але всі вони працюють з тими самими екземплярами DbManager та Logger
    public class QueueManager
    {
        public static readonly string[] ServiceTypes = { "Кредити", "Депозити", "Платежі", "Консультація" };

        private static readonly Dictionary<string, string> codes = new Dictionary<string, string>
        {
            { "Кредити", "К" },
            { "Депозити", "Д" },
            { "Платежі", "П" },
            { "Консультація", "С" }
        };

        private DbManager db;
        private Logger logger;

        public QueueManager()
        {
            db = DbManager.GetInstance();
            logger = Logger.GetInstance();
            db.Connect();
        }

        public Ticket CreateTicket(string serviceType)
        {
            Ticket ticket = new Ticket
            {
                ServiceType = serviceType,
                ServiceCode = codes[serviceType],
                Status = Ticket.Waiting,
                CreatedAt = DateTime.Now
            };
            db.AddTicket(ticket);
            logger.Log($"Термінал: клієнт отримав талон {ticket.Number}");
            return ticket;
        }

        public Ticket CallNext(int window, string serviceType)
        {
            Ticket ticket = db.GetNextTicket(serviceType);
            if (ticket == null)
            {
                logger.Log($"Вікно {window}: черга «{serviceType}» порожня");
                return null;
            }
            ticket.Window = window;
            db.UpdateStatus(ticket.Id, Ticket.Called);
            logger.Log($"Вікно {window}: викликано талон {ticket.Number}");
            return ticket;
        }

        public void CompleteService(Ticket ticket)
        {
            db.UpdateStatus(ticket.Id, Ticket.Served);
            logger.Log($"Вікно {ticket.Window}: обслуговування талона {ticket.Number} завершено");
        }

        public List<Ticket> GetWaiting()
        {
            List<Ticket> result = new List<Ticket>();
            foreach (Ticket t in db.GetTickets())
                if (t.Status == Ticket.Waiting)
                    result.Add(t);
            return result;
        }
    }
}
