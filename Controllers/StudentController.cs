using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using StudentPerformanceManagementSystem.Helpers;
using StudentPerformanceManagementSystem.Models;

namespace StudentPerformanceManagementSystem.Controllers
{
    [RoleAuthorize("Student")]
    public class StudentController : Controller
    {
        private int StudentId
        {
            get { return SessionHelper.CurrentUser.ReferenceId; }
        }

        public ActionResult Dashboard()
        {
            var student = JsonHelper.ReadJson<Student>(AcademicService.StudentsFile)
                                    .FirstOrDefault(x => x.StudentId == StudentId);

            if (student == null)
            {
                SessionHelper.SignOut();
                TempData["Error"] = "Your student profile was not found. Please contact the admin.";
                return RedirectToAction("Login", "Account");
            }

            var sectionIds = JsonHelper.ReadJson<StudentSection>(AcademicService.EnrollmentsFile)
                .Where(x => x.StudentId == StudentId).Select(x => x.SectionId).ToList();
            var marks = JsonHelper.ReadJson<Marks>(AcademicService.MarksFile);

            var results = new List<StudentCourseResult>();
            foreach (var course in AcademicService.GetCourses().Where(c => sectionIds.Contains(c.SectionId)))
            {
                var m = marks.FirstOrDefault(x => x.StudentId == StudentId && x.SectionId == course.SectionId);
                results.Add(AcademicService.BuildResult(course, m));
            }

            var completed = results.Where(r => r.IsComplete).ToList();

            var model = new StudentDashboardViewModel
            {
                Student = student,
                Results = results,
                Notifications = JsonHelper.ReadJson<Notification>(AcademicService.NotificationsFile)
                    .Where(x => x.StudentId == StudentId)
                    .OrderByDescending(x => x.CreatedAt)
                    .Take(8)
                    .ToList(),
                Average = completed.Count == 0 ? (double?)null : System.Math.Round(completed.Average(r => r.CurrentTotal), 2),
                AtRiskCount = results.Count(r => r.IsAtRisk)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MarkNotificationsRead()
        {
            var notifications = JsonHelper.ReadJson<Notification>(AcademicService.NotificationsFile);
            bool changed = false;

            foreach (var n in notifications.Where(x => x.StudentId == StudentId && !x.IsRead))
            {
                n.IsRead = true;
                changed = true;
            }

            if (changed)
                JsonHelper.WriteJson(AcademicService.NotificationsFile, notifications);

            return RedirectToAction("Dashboard");
        }
    }
}
