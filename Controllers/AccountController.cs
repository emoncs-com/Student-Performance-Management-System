using System.Collections.Generic;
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

            // Find user by username, then verify the hashed password
            var user = users.FirstOrDefault(x => x.Username == model.Username);

            if (user == null || !CheckPassword(user, model.Password, users))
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

        // Verifies a password. Old plain-text passwords still work once,
        // and are upgraded to a hash automatically on successful login.
        private static bool CheckPassword(User user, string password, List<User> users)
        {
            if (PasswordHelper.IsHashed(user.Password))
                return PasswordHelper.VerifyPassword(password, user.Password);

            if (user.Password != password)
                return false;

            user.Password = PasswordHelper.HashPassword(password);
            JsonHelper.WriteJson("users.json", users);
            return true;
        }

        // Logout
        public ActionResult Logout()
        {
            SessionHelper.ClearSession();

            return RedirectToAction("Login");
        }
    }
}