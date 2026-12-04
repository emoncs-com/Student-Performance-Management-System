using System.ComponentModel.DataAnnotations;

namespace StudentPerformanceManagementSystem.Models
{
    public class Section
    {
        public int SectionId { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Section Name")]
        public string SectionName { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a subject.")]
        [Display(Name = "Subject")]
        public int SubjectId { get; set; }
    }
}