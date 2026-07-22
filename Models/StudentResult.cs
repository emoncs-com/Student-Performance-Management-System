namespace StudentPerformanceManagementSystem.Models
{
    public class StudentResult
    {
        public Student Student { get; set; }

        public Marks Marks { get; set; }

        public double TotalMarks { get; set; }

        public string Grade { get; set; }

        public string Status { get; set; }
    }
}