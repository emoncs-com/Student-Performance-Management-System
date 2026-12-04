using System.ComponentModel.DataAnnotations;

namespace StudentPerformanceManagementSystem.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Course Code")]
        public string SubjectCode { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Course Name")]
        public string SubjectName { get; set; }
    }
}