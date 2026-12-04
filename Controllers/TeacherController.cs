using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using StudentPerformanceManagementSystem.Helpers;
using StudentPerformanceManagementSystem.Models;

namespace StudentPerformanceManagementSystem.Controllers
{
    [RoleAuthorize("Teacher")]
    public class TeacherController : Controller
    {
        private int TeacherId
        {
            get { return SessionHelper.CurrentUser.ReferenceId; }
        }

        public ActionResult Dashboard()
        {
            var teacher = JsonHelper.ReadJson<Teacher>(AcademicService.TeachersFile)
                                    .FirstOrDefault(x => x.TeacherId == TeacherId);

            if (teacher == null)
                return ProfileMissing();

            var courses = AcademicService.GetCourses().Where(x => x.TeacherId == TeacherId).ToList();
            var enrollments = JsonHelper.ReadJson<StudentSection>(AcademicService.EnrollmentsFile);
            var marks = JsonHelper.ReadJson<Marks>(AcademicService.MarksFile);

            int atRisk = 0;
            foreach (var course in courses)
            {
                foreach (var e in enrollments.Where(x => x.SectionId == course.SectionId))
                {
                    var m = marks.FirstOrDefault(x => x.StudentId == e.StudentId && x.SectionId == course.SectionId);
                    if (AcademicService.BuildResult(course, m).IsAtRisk)
                        atRisk++;
                }
            }

            var model = new TeacherDashboardViewModel
            {
                Teacher = teacher,
                Courses = courses,
                TotalStudents = enrollments.Where(e => courses.Any(c => c.SectionId == e.SectionId))
                                           .Select(e => e.StudentId).Distinct().Count(),
                AtRiskStudents = atRisk
            };

            return View(model);
        }

        // GET: /Teacher/Marks/{sectionId}
        public ActionResult Marks(int id)
        {
            var course = GetOwnCourse(id);
            if (course == null)
                return HttpNotFound();

            return View(BuildSheet(course));
        }

        // POST: /Teacher/Marks/{sectionId}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Marks(int id, [Bind(Prefix = "Rows")] List<MarksEntryRow> rows)
        {
            var course = GetOwnCourse(id);
            if (course == null)
                return HttpNotFound();

            rows = rows ?? new List<MarksEntryRow>();

            if (!ModelState.IsValid)
            {
                var sheet = BuildSheet(course);

                // Keep what the teacher typed so they can fix the wrong cell
                foreach (var row in sheet.Rows)
                {
                    var posted = rows.FirstOrDefault(r => r.StudentId == row.StudentId);
                    if (posted == null) continue;
                    row.MidExam = posted.MidExam;
                    row.ClassTest = posted.ClassTest;
                    row.Assignment = posted.Assignment;
                    row.Attendance = posted.Attendance;
                    row.FinalExam = posted.FinalExam;
                }

                ViewBag.Error = "Every mark must be between 0 and 100. Please check the highlighted cells.";
                return View(sheet);
            }

            var enrolledIds = JsonHelper.ReadJson<StudentSection>(AcademicService.EnrollmentsFile)
                .Where(x => x.SectionId == id).Select(x => x.StudentId).ToList();
            var marks = JsonHelper.ReadJson<Marks>(AcademicService.MarksFile);
            var changedStudents = new List<int>();

            foreach (var row in rows.Where(r => enrolledIds.Contains(r.StudentId)))
            {
                var m = marks.FirstOrDefault(x => x.StudentId == row.StudentId && x.SectionId == id);

                if (m == null)
                {
                    if (!row.MidExam.HasValue && !row.ClassTest.HasValue && !row.Assignment.HasValue &&
                        !row.Attendance.HasValue && !row.FinalExam.HasValue)
                        continue;

                    m = new Marks { MarkId = AcademicService.NextId(marks, x => x.MarkId), StudentId = row.StudentId, SectionId = id };
                    marks.Add(m);
                }

                bool changed = m.MidExam != row.MidExam || m.ClassTest != row.ClassTest ||
                               m.Assignment != row.Assignment || m.Attendance != row.Attendance ||
                               m.FinalExam != row.FinalExam;

                m.MidExam = row.MidExam;
                m.ClassTest = row.ClassTest;
                m.Assignment = row.Assignment;
                m.Attendance = row.Attendance;
                m.FinalExam = row.FinalExam;

                if (changed)
                    changedStudents.Add(row.StudentId);
            }

            JsonHelper.WriteJson(AcademicService.MarksFile, marks);

            foreach (var studentId in changedStudents)
            {
                AcademicService.Notify(studentId, "Marks updated",
                    "New marks were published for " + course.SubjectCode + " " + course.SubjectName + ".");
            }

            TempData["Success"] = changedStudents.Count == 0
                ? "No changes to save."
                : "Marks saved for " + changedStudents.Count + " student(s).";

            return RedirectToAction("Marks", new { id });
        }

        private CourseInfo GetOwnCourse(int sectionId)
        {
            return AcademicService.GetCourses()
                .FirstOrDefault(x => x.SectionId == sectionId && x.TeacherId == TeacherId);
        }

        private static MarksEntryViewModel BuildSheet(CourseInfo course)
        {
            var students = JsonHelper.ReadJson<Student>(AcademicService.StudentsFile);
            var marks = JsonHelper.ReadJson<Marks>(AcademicService.MarksFile);
            var studentIds = JsonHelper.ReadJson<StudentSection>(AcademicService.EnrollmentsFile)
                .Where(x => x.SectionId == course.SectionId).Select(x => x.StudentId).ToList();

            var rows = new List<MarksEntryRow>();

            foreach (var student in students.Where(s => studentIds.Contains(s.StudentId)).OrderBy(s => s.StudentName))
            {
                var m = marks.FirstOrDefault(x => x.StudentId == student.StudentId && x.SectionId == course.SectionId);
                var result = AcademicService.BuildResult(course, m);

                rows.Add(new MarksEntryRow
                {
                    StudentId = student.StudentId,
                    StudentName = student.StudentName,
                    MidExam = result.Marks.MidExam,
                    ClassTest = result.Marks.ClassTest,
                    Assignment = result.Marks.Assignment,
                    Attendance = result.Marks.Attendance,
                    FinalExam = result.Marks.FinalExam,
                    Total = result.CurrentTotal,
                    Grade = result.Grade,
                    IsComplete = result.IsComplete
                });
            }

            return new MarksEntryViewModel { Course = course, Rows = rows };
        }

        private ActionResult ProfileMissing()
        {
            SessionHelper.SignOut();
            TempData["Error"] = "Your teacher profile was not found. Please contact the admin.";
            return RedirectToAction("Login", "Account");
        }
    }
}
