using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentPerformanceManagementSystem.Models
{
    // Admin: create a student together with a login account
    public class NewStudentViewModel
    {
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

        [Required, StringLength(30, MinimumLength = 3)]
        [RegularExpression(@"^[a-zA-Z0-9_.-]+$", ErrorMessage = "Use letters, numbers, dot, dash or underscore only.")]
        public string Username { get; set; }

        [Required, StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }

    // Admin: create a teacher together with a login account
    public class NewTeacherViewModel
    {
        [Required, StringLength(80)]
        [Display(Name = "Full Name")]
        public string TeacherName { get; set; }

        [Required, EmailAddress]
        [Display(Name = "Email")]
        public string TeacherEmail { get; set; }

        [Required, StringLength(40)]
        public string Department { get; set; }

        [Required, StringLength(30, MinimumLength = 3)]
        [RegularExpression(@"^[a-zA-Z0-9_.-]+$", ErrorMessage = "Use letters, numbers, dot, dash or underscore only.")]
        public string Username { get; set; }

        [Required, StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }

    // One subject + section (+ teacher), with display names resolved
    public class CourseInfo
    {
        public int AssignmentId { get; set; }
        public int SubjectId { get; set; }
        public int SectionId { get; set; }
        public int TeacherId { get; set; }
        public string SubjectCode { get; set; }
        public string SubjectName { get; set; }
        public string SectionName { get; set; }
        public string TeacherName { get; set; }
        public int StudentCount { get; set; }
        public int MarksCompleted { get; set; }

        public string Title
        {
            get { return SubjectCode + " - " + SubjectName + " (Section " + SectionName + ")"; }
        }
    }

    // Teacher: one row of the marks entry sheet
    public class MarksEntryRow
    {
        public int StudentId { get; set; }

        public string StudentName { get; set; }

        [Range(0, 100)]
        public double? MidExam { get; set; }

        [Range(0, 100)]
        public double? ClassTest { get; set; }

        [Range(0, 100)]
        public double? Assignment { get; set; }

        [Range(0, 100)]
        public double? Attendance { get; set; }

        [Range(0, 100)]
        public double? FinalExam { get; set; }

        public double Total { get; set; }
        public string Grade { get; set; }
        public bool IsComplete { get; set; }
    }

    public class MarksEntryViewModel
    {
        public CourseInfo Course { get; set; }
        public List<MarksEntryRow> Rows { get; set; }
    }

    // Student: result for one enrolled course
    public class StudentCourseResult
    {
        public CourseInfo Course { get; set; }
        public Marks Marks { get; set; }

        // Weighted total of the components entered so far (out of 100)
        public double CurrentTotal { get; set; }

        // Weight (out of 100) already covered by entered components
        public double WeightCovered { get; set; }

        public bool IsComplete { get; set; }
        public string Grade { get; set; }
        public string Status { get; set; }
        public bool IsAtRisk { get; set; }

        // Final exam score (0-100) needed to reach an A+ (80); null if not applicable
        public double? FinalNeededForAPlus { get; set; }
    }

    public class StudentDashboardViewModel
    {
        public Student Student { get; set; }
        public List<StudentCourseResult> Results { get; set; }
        public List<Notification> Notifications { get; set; }
        public double? Average { get; set; }
        public int AtRiskCount { get; set; }
    }

    public class TeacherDashboardViewModel
    {
        public Teacher Teacher { get; set; }
        public List<CourseInfo> Courses { get; set; }
        public int TotalStudents { get; set; }
        public int AtRiskStudents { get; set; }
    }

    public class EnrollmentRow
    {
        public int Id { get; set; }
        public string StudentName { get; set; }
        public string CourseTitle { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalSubjects { get; set; }
        public int TotalSections { get; set; }
        public int TotalEnrollments { get; set; }
        public int AtRiskCount { get; set; }
        public List<CourseInfo> Courses { get; set; }
        public Dictionary<string, int> GradeDistribution { get; set; }
    }
}
