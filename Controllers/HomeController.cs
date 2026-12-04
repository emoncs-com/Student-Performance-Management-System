using System.Web.Mvc;
using StudentPerformanceManagementSystem.Helpers;

namespace StudentPerformanceManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        // Landing page; logged-in users go straight to their dashboard
        public ActionResult Index()
        {
            var user = SessionHelper.CurrentUser;
            if (user != null)
                return RedirectToAction("Dashboard", user.Role);

            return View();
        }
    }
}
