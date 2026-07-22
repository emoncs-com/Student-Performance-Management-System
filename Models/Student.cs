namespace StudentPerformanceManagementSystem.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        public string StudentName { get; set; }

        public string StudentEmail { get; set; }

        public string Department { get; set; }

        public string Semester { get; set; }

        public int TeacherId { get; set; }
    }
}