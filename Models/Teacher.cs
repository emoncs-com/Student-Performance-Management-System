using System.ComponentModel.DataAnnotations;

namespace StudentPerformanceManagementSystem.Models
{
    public class Teacher
    {
        public int TeacherId { get; set; }

        [Required, StringLength(80)]
        [Display(Name = "Full Name")]
        public string TeacherName { get; set; }

        [Required, EmailAddress]
        [Display(Name = "Email")]
        public string TeacherEmail { get; set; }

        [Required, StringLength(40)]
        public string Department { get; set; }
    }
}