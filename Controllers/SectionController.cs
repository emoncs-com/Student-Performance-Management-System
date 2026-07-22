using System.Linq;
using System.Web.Mvc;
using StudentPerformanceManagementSystem.Helpers;
using StudentPerformanceManagementSystem.Models;

namespace StudentPerformanceManagementSystem.Controllers
{
    public class SectionController : Controller
    {
        // GET: Section
        public ActionResult Index()
        {
            var sections = JsonHelper.ReadJson<Section>("sections.json");

            return View(sections);
        }


        // GET: Section/Create
        public ActionResult Create()
        {
            var subjects = JsonHelper.ReadJson<Subject>("subjects.json");

            ViewBag.Subjects = subjects;

            return View();
        }


        // POST: Section/Create
        [HttpPost]
        public ActionResult Create(Section section)
        {
            if (!ModelState.IsValid)
                return View(section);


            var sections = JsonHelper.ReadJson<Section>("sections.json");


            section.SectionId = sections.Count == 0
                ? 1
                : sections.Max(x => x.SectionId) + 1;


            sections.Add(section);


            JsonHelper.WriteJson("sections.json", sections);


            return RedirectToAction("Index");
        }



        // Delete Section
        public ActionResult Delete(int id)
        {
            var sections = JsonHelper.ReadJson<Section>("sections.json");


            var section = sections.FirstOrDefault(x => x.SectionId == id);


            if (section != null)
            {
                sections.Remove(section);

                JsonHelper.WriteJson("sections.json", sections);
            }


            return RedirectToAction("Index");
        }
    }
}