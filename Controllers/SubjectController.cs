using System;
using System.Linq;
using System.Web.Mvc;
using StudentPerformanceManagementSystem.Helpers;
using StudentPerformanceManagementSystem.Models;

namespace StudentPerformanceManagementSystem.Controllers
{
    [RoleAuthorize("Admin")]
    public class SubjectController : Controller
    {
        public ActionResult Index()
        {
            var subjects = JsonHelper.ReadJson<Subject>(AcademicService.SubjectsFile)
                                     .OrderBy(x => x.SubjectCode).ToList();

            var sections = JsonHelper.ReadJson<Section>(AcademicService.SectionsFile);
            ViewBag.SectionCounts = subjects.ToDictionary(
                s => s.SubjectId, s => sections.Count(x => x.SubjectId == s.SubjectId));

            return View(subjects);
        }

        public ActionResult Create()
        {
            return View(new Subject());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Subject subject)
        {
            var subjects = JsonHelper.ReadJson<Subject>(AcademicService.SubjectsFile);

            if (ModelState.IsValid && subjects.Any(x =>
                    string.Equals(x.SubjectCode, subject.SubjectCode.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError("SubjectCode", "A subject with this code already exists.");
            }

            if (!ModelState.IsValid)
                return View(subject);

            subject.SubjectId = AcademicService.NextId(subjects, x => x.SubjectId);
            subject.SubjectCode = subject.SubjectCode.Trim().ToUpperInvariant();
            subject.SubjectName = subject.SubjectName.Trim();
            subjects.Add(subject);

            JsonHelper.WriteJson(AcademicService.SubjectsFile, subjects);

            TempData["Success"] = "Subject " + subject.SubjectCode + " added.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var sections = JsonHelper.ReadJson<Section>(AcademicService.SectionsFile);

            if (sections.Any(x => x.SubjectId == id))
            {
                TempData["Error"] = "Delete this subject's sections first.";
                return RedirectToAction("Index");
            }

            var subjects = JsonHelper.ReadJson<Subject>(AcademicService.SubjectsFile);
            var subject = subjects.FirstOrDefault(x => x.SubjectId == id);

            if (subject != null)
            {
                subjects.Remove(subject);
                JsonHelper.WriteJson(AcademicService.SubjectsFile, subjects);
                TempData["Success"] = "Subject deleted.";
            }

            return RedirectToAction("Index");
        }
    }
}
