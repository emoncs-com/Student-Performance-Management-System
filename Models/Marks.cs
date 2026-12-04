namespace StudentPerformanceManagementSystem.Models
{
    public class Marks
    {
        public int MarkId { get; set; }

        public int StudentId { get; set; }

        // Section the marks belong to (a section belongs to one subject)
        public int SectionId { get; set; }

        public double? MidExam { get; set; }

        public double? ClassTest { get; set; }

        public double? Assignment { get; set; }

        public double? Attendance { get; set; }

        public double? FinalExam { get; set; }
    }
}