using System.Linq;
using System.Web.Mvc;
using StudentPerformanceManagementSystem.Helpers;
using StudentPerformanceManagementSystem.Models;

namespace StudentPerformanceManagementSystem.Controllers
{
    // Assigns a teacher to a section (each section belongs to one subject)
    [RoleAuthorize("Admin")]
    public class CourseAssignmentController : Controller
    {
        public ActionResult Index()
        {
            return View(AcademicService.GetCourses());
        }

        public ActionResult Create(int? sectionId)
        {
            LoadLists();
            return View(new CourseAssignment { SectionId = sectionId ?? 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CourseAssignment assignment)
        {
            var section = JsonHelper.ReadJson<Section>(AcademicService.SectionsFile)
                                    .FirstOrDefault(x => x.SectionId == assignment.SectionId);
            var teacherExists = JsonHelper.ReadJson<Teacher>(AcademicService.TeachersFile)
                                          .Any(x => x.TeacherId == assignment.TeacherId);

            if (section == null)
                ModelState.AddModelError("SectionId", "Please select a valid section.");
            if (!teacherExists)
                ModelState.AddModelError("TeacherId", "Please select a valid teacher.");

            if (!ModelState.IsValid)
            {
                LoadLists();
                return View(assignment);
            }

            var assignments = JsonHelper.ReadJson<CourseAssignment>(AcademicService.AssignmentsFile);

            // One teacher per section: replace any earlier assignment
            assignments.RemoveAll(x => x.SectionId == assignment.SectionId);

            assignment.AssignmentId = AcademicService.NextId(assignments, x => x.AssignmentId);
            assignment.SubjectId = section.SubjectId;
            assignments.Add(assignment);

            JsonHelper.WriteJson(AcademicService.AssignmentsFile, assignments);

            TempData["Success"] = "Teacher assigned.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var assignments = JsonHelper.ReadJson<CourseAssignment>(AcademicService.AssignmentsFile);

            if (assignments.RemoveAll(x => x.AssignmentId == id) > 0)
            {
                JsonHelper.WriteJson(AcademicService.AssignmentsFile, assignments);
                TempData["Success"] = "Teacher removed from the section.";
            }

            return RedirectToAction("Index");
        }

        private void LoadLists()
        {
            ViewBag.Sections = AcademicService.GetCourses()
                .Select(x => new SelectListItem
                {
                    Value = x.SectionId.ToString(),
                    Text = x.SubjectCode + " - " + x.SubjectName + " (Section " + x.SectionName + ")"
                }).ToList();

            ViewBag.Teachers = JsonHelper.ReadJson<Teacher>(AcademicService.TeachersFile)
                .OrderBy(x => x.TeacherName)
                .Select(x => new SelectListItem
                {
                    Value = x.TeacherId.ToString(),
                    Text = x.TeacherName + " (" + x.Department + ")"
                }).ToList();
        }
    }
}
