using System.Linq;
using System.Web.Mvc;
using StudentPerformanceManagementSystem.Helpers;
using StudentPerformanceManagementSystem.Models;

namespace StudentPerformanceManagementSystem.Controllers
{
    // Admin: put students into sections
    [RoleAuthorize("Admin")]
    public class EnrollmentController : Controller
    {
        public ActionResult Index()
        {
            var students = JsonHelper.ReadJson<Student>(AcademicService.StudentsFile);
            var courses = AcademicService.GetCourses();
            var enrollments = JsonHelper.ReadJson<StudentSection>(AcademicService.EnrollmentsFile);

            var rows = enrollments
                .Select(e => new EnrollmentRow
                {
                    Id = e.Id,
                    StudentName = students.Where(s => s.StudentId == e.StudentId)
                                          .Select(s => s.StudentName).FirstOrDefault() ?? "(deleted student)",
                    CourseTitle = courses.Where(c => c.SectionId == e.SectionId)
                                         .Select(c => c.Title).FirstOrDefault() ?? "(deleted section)"
                })
                .OrderBy(r => r.StudentName).ThenBy(r => r.CourseTitle)
                .ToList();

            ViewBag.Students = students.OrderBy(s => s.StudentName)
                .Select(s => new SelectListItem { Value = s.StudentId.ToString(), Text = s.StudentName + " (" + s.Department + ")" })
                .ToList();
            ViewBag.Sections = courses
                .Select(c => new SelectListItem { Value = c.SectionId.ToString(), Text = c.Title })
                .ToList();

            return View(rows);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(int? studentId, int? sectionId)
        {
            var student = JsonHelper.ReadJson<Student>(AcademicService.StudentsFile)
                                    .FirstOrDefault(x => x.StudentId == studentId);
            var sections = JsonHelper.ReadJson<Section>(AcademicService.SectionsFile);
            var section = sections.FirstOrDefault(x => x.SectionId == sectionId);

            if (student == null || section == null)
            {
                TempData["Error"] = "Please choose a student and a section.";
                return RedirectToAction("Index");
            }

            var enrollments = JsonHelper.ReadJson<StudentSection>(AcademicService.EnrollmentsFile);
            int sid = student.StudentId;

            // A student may take a subject in only one section
            bool sameSubject = enrollments.Any(e => e.StudentId == sid &&
                sections.Any(s => s.SectionId == e.SectionId && s.SubjectId == section.SubjectId));

            if (sameSubject)
            {
                TempData["Error"] = student.StudentName + " is already enrolled in this subject.";
                return RedirectToAction("Index");
            }

            enrollments.Add(new StudentSection
            {
                Id = AcademicService.NextId(enrollments, x => x.Id),
                StudentId = sid,
                SectionId = section.SectionId
            });
            JsonHelper.WriteJson(AcademicService.EnrollmentsFile, enrollments);

            var subject = JsonHelper.ReadJson<Subject>(AcademicService.SubjectsFile)
                                    .FirstOrDefault(x => x.SubjectId == section.SubjectId);
            if (subject != null)
            {
                AcademicService.Notify(sid, "New course",
                    "You have been enrolled in " + subject.SubjectCode + " " + subject.SubjectName +
                    " (Section " + section.SectionName + ").");
            }

            TempData["Success"] = student.StudentName + " enrolled.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var enrollments = JsonHelper.ReadJson<StudentSection>(AcademicService.EnrollmentsFile);
            var enrollment = enrollments.FirstOrDefault(x => x.Id == id);

            if (enrollment != null)
            {
                enrollments.Remove(enrollment);
                JsonHelper.WriteJson(AcademicService.EnrollmentsFile, enrollments);

                var marks = JsonHelper.ReadJson<Marks>(AcademicService.MarksFile);
                if (marks.RemoveAll(x => x.StudentId == enrollment.StudentId && x.SectionId == enrollment.SectionId) > 0)
                    JsonHelper.WriteJson(AcademicService.MarksFile, marks);

                TempData["Success"] = "Enrollment removed.";
            }

            return RedirectToAction("Index");
        }
    }
}
