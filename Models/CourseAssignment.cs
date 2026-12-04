using System.ComponentModel.DataAnnotations;

namespace StudentPerformanceManagementSystem.Models
{
    public class CourseAssignment
    {
        public int AssignmentId { get; set; }

        public int SubjectId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a section.")]
        [Display(Name = "Section")]
        public int SectionId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a teacher.")]
        [Display(Name = "Teacher")]
        public int TeacherId { get; set; }
    }
}