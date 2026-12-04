using System;

namespace StudentPerformanceManagementSystem.Models
{
    [Serializable]
    public class User
    {
        public int UserId { get; set; }

        public int ReferenceId { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public string Role { get; set; }
    }
}