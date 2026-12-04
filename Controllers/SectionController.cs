using System;
using System.Linq;
using System.Web.Mvc;
using StudentPerformanceManagementSystem.Helpers;
using StudentPerformanceManagementSystem.Models;

namespace StudentPerformanceManagementSystem.Controllers
{
    [RoleAuthorize("Admin")]
    public class SectionController : Controller
    {
        public ActionResult Index()
        {
            return View(AcademicService.GetCourses());
        }

        public ActionResult Create()
        {
            LoadSubjects();
            return View(new Section());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Section section)
        {
            var sections = JsonHelper.ReadJson<Section>(AcademicService.SectionsFile);

            if (ModelState.IsValid && sections.Any(x => x.SubjectId == section.SubjectId &&
                    string.Equals(x.SectionName, section.SectionName.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError("SectionName", "This subject already has a section with this name.");
            }

            if (!ModelState.IsValid)
            {
                LoadSubjects();
                return View(section);
            }

            section.SectionId = AcademicService.NextId(sections, x => x.SectionId);
            section.SectionName = section.SectionName.Trim().ToUpperInvariant();
            sections.Add(section);

            JsonHelper.WriteJson(AcademicService.SectionsFile, sections);

            TempData["Success"] = "Section " + section.SectionName + " added.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var enrollments = JsonHelper.ReadJson<StudentSection>(AcademicService.EnrollmentsFile);

            if (enrollments.Any(x => x.SectionId == id))
            {
                TempData["Error"] = "This section has enrolled students. Remove them first.";
                return RedirectToAction("Index");
            }

            var sections = JsonHelper.ReadJson<Section>(AcademicService.SectionsFile);
            var section = sections.FirstOrDefault(x => x.SectionId == id);

            if (section != null)
            {
                sections.Remove(section);
                JsonHelper.WriteJson(AcademicService.SectionsFile, sections);

                // A deleted section no longer needs a teacher
                var assignments = JsonHelper.ReadJson<CourseAssignment>(AcademicService.AssignmentsFile);
                if (assignments.RemoveAll(x => x.SectionId == id) > 0)
                    JsonHelper.WriteJson(AcademicService.AssignmentsFile, assignments);

                TempData["Success"] = "Section deleted.";
            }

            return RedirectToAction("Index");
        }

        private void LoadSubjects()
        {
            ViewBag.Subjects = JsonHelper.ReadJson<Subject>(AcademicService.SubjectsFile)
                .OrderBy(x => x.SubjectCode)
                .Select(x => new SelectListItem
                {
                    Value = x.SubjectId.ToString(),
                    Text = x.SubjectCode + " - " + x.SubjectName
                }).ToList();
        }
    }
}
