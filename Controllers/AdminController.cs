using System.Web.Mvc;
using StudentPerformanceManagementSystem.Helpers;
using StudentPerformanceManagementSystem.Models;

namespace StudentPerformanceManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        public ActionResult Dashboard()
        {
            var students = JsonHelper.ReadJson<Student>("students.json");
            var teachers = JsonHelper.ReadJson<Teacher>("teachers.json");
            var subjects = JsonHelper.ReadJson<Subject>("subjects.json");
            var sections = JsonHelper.ReadJson<Section>("sections.json");


            ViewBag.TotalStudents = students.Count;
            ViewBag.TotalTeachers = teachers.Count;
            ViewBag.TotalSubjects = subjects.Count;
            ViewBag.TotalSections = sections.Count;


            return View();
        }
    }
}