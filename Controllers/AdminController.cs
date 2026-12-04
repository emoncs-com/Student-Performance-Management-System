using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using StudentPerformanceManagementSystem.Helpers;
using StudentPerformanceManagementSystem.Models;

namespace StudentPerformanceManagementSystem.Controllers
{
    [RoleAuthorize("Admin")]
    public class AdminController : Controller
    {
        public ActionResult Dashboard()
        {
            var courses = AcademicService.GetCourses();
            var marks = JsonHelper.ReadJson<Marks>(AcademicService.MarksFile);
            var enrollments = JsonHelper.ReadJson<StudentSection>(AcademicService.EnrollmentsFile);

            var grades = new Dictionary<string, int>();
            foreach (var g in new[] { "A+", "A", "A-", "B+", "B", "B-", "C+", "C", "D", "F" })
                grades[g] = 0;

            int atRisk = 0;

            foreach (var e in enrollments)
            {
                var course = courses.FirstOrDefault(c => c.SectionId == e.SectionId);
                if (course == null)
                    continue;

                var m = marks.FirstOrDefault(x => x.StudentId == e.StudentId && x.SectionId == e.SectionId);
                var result = AcademicService.BuildResult(course, m);

                if (result.IsAtRisk)
                    atRisk++;

                if (result.IsComplete && grades.ContainsKey(result.Grade))
                    grades[result.Grade]++;
            }

            var model = new AdminDashboardViewModel
            {
                TotalStudents = JsonHelper.ReadJson<Student>(AcademicService.StudentsFile).Count,
                TotalTeachers = JsonHelper.ReadJson<Teacher>(AcademicService.TeachersFile).Count,
                TotalSubjects = JsonHelper.ReadJson<Subject>(AcademicService.SubjectsFile).Count,
                TotalSections = courses.Count,
                TotalEnrollments = enrollments.Count,
                AtRiskCount = atRisk,
                Courses = courses,
                GradeDistribution = grades
            };

            return View(model);
        }
    }
}
