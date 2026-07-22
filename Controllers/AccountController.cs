using System.Linq;
using System.Web.Mvc;
using StudentPerformanceManagementSystem.Helpers;
using StudentPerformanceManagementSystem.Models;

namespace StudentPerformanceManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        // GET: Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Read users from JSON
            var users = JsonHelper.ReadJson<User>("users.json");

            // Check username and password
            var user = users.FirstOrDefault(x =>
                x.Username == model.Username &&
                x.Password == model.Password);

            if (user == null)
            {
                ViewBag.Error = "Invalid Username or Password";
                return View(model);
            }

            // Save user in session
            SessionHelper.SetSession("CurrentUser", user);

            // Redirect based on role
            switch (user.Role)
            {
                case "Admin":
                    return RedirectToAction("Dashboard", "Admin");

                case "Teacher":
                    return RedirectToAction("Dashboard", "Teacher");

                case "Student":
                    return RedirectToAction("Dashboard", "Student");

                default:
                    ViewBag.Error = "Invalid User Role";
                    return View(model);
            }
        }

        // Logout
        public ActionResult Logout()
        {
            SessionHelper.ClearSession();

            return RedirectToAction("Login");
        }
    }
}