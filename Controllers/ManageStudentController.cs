using System.Linq;
using System.Web.Mvc;
using StudentPerformanceManagementSystem.Helpers;
using StudentPerformanceManagementSystem.Models;

namespace StudentPerformanceManagementSystem.Controllers
{
    // Admin: add, list and remove students (with their login accounts)
    [RoleAuthorize("Admin")]
    public class ManageStudentController : Controller
    {
        public ActionResult Index()
        {
            var students = JsonHelper.ReadJson<Student>(AcademicService.StudentsFile)
                                     .OrderBy(x => x.StudentName).ToList();
            var enrollments = JsonHelper.ReadJson<StudentSection>(AcademicService.EnrollmentsFile);
            var users = JsonHelper.ReadJson<User>(AcademicService.UsersFile);

            ViewBag.CourseCounts = students.ToDictionary(
                s => s.StudentId, s => enrollments.Count(x => x.StudentId == s.StudentId));
            ViewBag.Usernames = students.ToDictionary(
                s => s.StudentId,
                s => users.Where(u => u.Role == "Student" && u.ReferenceId == s.StudentId)
                          .Select(u => u.Username).FirstOrDefault() ?? "-");

            return View(students);
        }

        public ActionResult Create()
        {
            return View(new NewStudentViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(NewStudentViewModel model)
        {
            if (ModelState.IsValid && AcademicService.UsernameTaken(model.Username))
                ModelState.AddModelError("Username", "This username is already taken.");

            if (!ModelState.IsValid)
                return View(model);

            var students = JsonHelper.ReadJson<Student>(AcademicService.StudentsFile);

            var student = new Student
            {
                StudentId = AcademicService.NextId(students, x => x.StudentId),
                StudentName = model.StudentName.Trim(),
                StudentEmail = model.StudentEmail.Trim(),
                Department = model.Department.Trim(),
                Semester = model.Semester.Trim()
            };

            students.Add(student);
            JsonHelper.WriteJson(AcademicService.StudentsFile, students);

            AcademicService.CreateUser(model.Username, model.Password, "Student", student.StudentId);
            AcademicService.Notify(student.StudentId, "Welcome",
                "Your SPMS account is ready. Your courses and results will appear here.");

            TempData["Success"] = student.StudentName + " added. They can log in as \"" + model.Username.Trim() + "\".";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var students = JsonHelper.ReadJson<Student>(AcademicService.StudentsFile);
            var student = students.FirstOrDefault(x => x.StudentId == id);

            if (student == null)
                return RedirectToAction("Index");

            students.Remove(student);
            JsonHelper.WriteJson(AcademicService.StudentsFile, students);

            // Remove everything that belongs to this student
            var enrollments = JsonHelper.ReadJson<StudentSection>(AcademicService.EnrollmentsFile);
            if (enrollments.RemoveAll(x => x.StudentId == id) > 0)
                JsonHelper.WriteJson(AcademicService.EnrollmentsFile, enrollments);

            var marks = JsonHelper.ReadJson<Marks>(AcademicService.MarksFile);
            if (marks.RemoveAll(x => x.StudentId == id) > 0)
                JsonHelper.WriteJson(AcademicService.MarksFile, marks);

            var notifications = JsonHelper.ReadJson<Notification>(AcademicService.NotificationsFile);
            if (notifications.RemoveAll(x => x.StudentId == id) > 0)
                JsonHelper.WriteJson(AcademicService.NotificationsFile, notifications);

            AcademicService.DeleteUser("Student", id);

            TempData["Success"] = student.StudentName + " removed.";
            return RedirectToAction("Index");
        }
    }
}
