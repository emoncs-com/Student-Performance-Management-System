using System.ComponentModel.DataAnnotations;

namespace StudentPerformanceManagementSystem.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [Required, StringLength(80)]
        [Display(Name = "Full Name")]
        public string StudentName { get; set; }

        [Required, EmailAddress]
        [Display(Name = "Email")]
        public string StudentEmail { get; set; }

        [Required, StringLength(40)]
        public string Department { get; set; }

        [Required, StringLength(40)]
        public string Semester { get; set; }
    }
}