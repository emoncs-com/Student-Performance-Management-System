using System.Linq;
using System.Web.Mvc;
using StudentPerformanceManagementSystem.Helpers;
using StudentPerformanceManagementSystem.Models;

namespace StudentPerformanceManagementSystem.Controllers
{
    public class SubjectController : Controller
    {
        public ActionResult Index()
        {
            var subjects = JsonHelper.ReadJson<Subject>("subjects.json");

            return View(subjects);
        }


        public ActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public ActionResult Create(Subject subject)
        {
            if (!ModelState.IsValid)
                return View(subject);


            var subjects = JsonHelper.ReadJson<Subject>("subjects.json");


            subject.SubjectId = subjects.Count == 0
                ? 1
                : subjects.Max(x => x.SubjectId) + 1;


            subjects.Add(subject);


            JsonHelper.WriteJson("subjects.json", subjects);


            return RedirectToAction("Index");
        }


        public ActionResult Delete(int id)
        {
            var subjects = JsonHelper.ReadJson<Subject>("subjects.json");


            var subject = subjects.FirstOrDefault(x => x.SubjectId == id);


            if (subject != null)
            {
                subjects.Remove(subject);

                JsonHelper.WriteJson("subjects.json", subjects);
            }


            return RedirectToAction("Index");
        }
    }
}