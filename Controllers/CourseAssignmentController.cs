using System.Linq;
using System.Web.Mvc;
using StudentPerformanceManagementSystem.Helpers;
using StudentPerformanceManagementSystem.Models;

namespace StudentPerformanceManagementSystem.Controllers
{
    public class CourseAssignmentController : Controller
    {
        public ActionResult Index()
        {
            var assignments = JsonHelper.ReadJson<CourseAssignment>("courseassignments.json");

            return View(assignments);
        }


        public ActionResult Create()
        {
            ViewBag.Subjects =
                JsonHelper.ReadJson<Subject>("subjects.json");


            ViewBag.Sections =
                JsonHelper.ReadJson<Section>("sections.json");


            ViewBag.Teachers =
                JsonHelper.ReadJson<Teacher>("teachers.json");


            return View();
        }


        [HttpPost]
        public ActionResult Create(CourseAssignment assignment)
        {
            if (!ModelState.IsValid)
                return View(assignment);


            var assignments =
                JsonHelper.ReadJson<CourseAssignment>("courseassignments.json");


            assignment.AssignmentId =
                assignments.Count == 0
                ? 1
                : assignments.Max(x => x.AssignmentId) + 1;


            assignments.Add(assignment);


            JsonHelper.WriteJson(
                "courseassignments.json",
                assignments
            );


            return RedirectToAction("Index");
        }


        public ActionResult Delete(int id)
        {
            var assignments =
                JsonHelper.ReadJson<CourseAssignment>("courseassignments.json");


            var assignment =
                assignments.FirstOrDefault(x =>
                x.AssignmentId == id);


            if (assignment != null)
            {
                assignments.Remove(assignment);

                JsonHelper.WriteJson(
                    "courseassignments.json",
                    assignments
                );
            }


            return RedirectToAction("Index");
        }
    }
}