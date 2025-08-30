using System;

namespace Audit.Models
{
    public class AuditEntry
    {
        public DateTime Timestamp { get; set; }
        public string Action { get; set; }
        public string User { get; set; }

        public AuditEntry(DateTime timestamp, string action, string user)
        {
            Timestamp = timestamp;
            Action = action;
            User = user;
        }
    }
}