using System;

namespace QueueSystem.Library
{
    // Талон електронної черги
    public class Ticket
    {
        public const string Waiting = "Очікує";
        public const string Called = "Викликано";
        public const string Served = "Обслуговано";

        public int Id { get; set; }
        public string ServiceCode { get; set; }   // літера послуги, наприклад "К"
        public string ServiceType { get; set; }
        public string Status { get; set; }
        public int Window { get; set; }
        public DateTime CreatedAt { get; set; }

        // Номер талона, наприклад К-015
        public string Number
        {
            get { return $"{ServiceCode}-{Id:D3}"; }
        }
    }
}
