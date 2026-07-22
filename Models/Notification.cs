using System;

namespace StudentPerformanceManagementSystem.Models
{
    public class Notification
    {
        public int NotificationId { get; set; }

        public int StudentId { get; set; }

        public string Title { get; set; }

        public string Message { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsRead { get; set; }
    }
}