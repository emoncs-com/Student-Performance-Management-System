using System.Linq;
using System.Web.Mvc;
using StudentPerformanceManagementSystem.Helpers;
using StudentPerformanceManagementSystem.Models;

namespace StudentPerformanceManagementSystem.Controllers
{
    // Admin: add, list and remove teachers (with their login accounts)
    [RoleAuthorize("Admin")]
    public class ManageTeacherController : Controller
    {
        public ActionResult Index()
        {
            var teachers = JsonHelper.ReadJson<Teacher>(AcademicService.TeachersFile)
                                     .OrderBy(x => x.TeacherName).ToList();
            var assignments = JsonHelper.ReadJson<CourseAssignment>(AcademicService.AssignmentsFile);
            var users = JsonHelper.ReadJson<User>(AcademicService.UsersFile);

            ViewBag.SectionCounts = teachers.ToDictionary(
                t => t.TeacherId, t => assignments.Count(x => x.TeacherId == t.TeacherId));
            ViewBag.Usernames = teachers.ToDictionary(
                t => t.TeacherId,
                t => users.Where(u => u.Role == "Teacher" && u.ReferenceId == t.TeacherId)
                          .Select(u => u.Username).FirstOrDefault() ?? "-");

            return View(teachers);
        }

        public ActionResult Create()
        {
            return View(new NewTeacherViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(NewTeacherViewModel model)
        {
            if (ModelState.IsValid && AcademicService.UsernameTaken(model.Username))
                ModelState.AddModelError("Username", "This username is already taken.");

            if (!ModelState.IsValid)
                return View(model);

            var teachers = JsonHelper.ReadJson<Teacher>(AcademicService.TeachersFile);

            var teacher = new Teacher
            {
                TeacherId = AcademicService.NextId(teachers, x => x.TeacherId),
                TeacherName = model.TeacherName.Trim(),
                TeacherEmail = model.TeacherEmail.Trim(),
                Department = model.Department.Trim()
            };

            teachers.Add(teacher);
            JsonHelper.WriteJson(AcademicService.TeachersFile, teachers);

            AcademicService.CreateUser(model.Username, model.Password, "Teacher", teacher.TeacherId);

            TempData["Success"] = teacher.TeacherName + " added. They can log in as \"" + model.Username.Trim() + "\".";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var teachers = JsonHelper.ReadJson<Teacher>(AcademicService.TeachersFile);
            var teacher = teachers.FirstOrDefault(x => x.TeacherId == id);

            if (teacher == null)
                return RedirectToAction("Index");

            teachers.Remove(teacher);
            JsonHelper.WriteJson(AcademicService.TeachersFile, teachers);

            // Their sections become "Not assigned"; marks already entered are kept
            var assignments = JsonHelper.ReadJson<CourseAssignment>(AcademicService.AssignmentsFile);
            if (assignments.RemoveAll(x => x.TeacherId == id) > 0)
                JsonHelper.WriteJson(AcademicService.AssignmentsFile, assignments);

            AcademicService.DeleteUser("Teacher", id);

            TempData["Success"] = teacher.TeacherName + " removed.";
            return RedirectToAction("Index");
        }
    }
}
