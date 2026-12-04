using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using StudentPerformanceManagementSystem.Helpers;
using StudentPerformanceManagementSystem.Models;

namespace StudentPerformanceManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        // GET: /Account/Login
        public ActionResult Login(string returnUrl)
        {
            var current = SessionHelper.CurrentUser;
            if (current != null)
                return RedirectToAction("Dashboard", current.Role);

            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            var users = JsonHelper.ReadJson<User>(AcademicService.UsersFile);

            // Find user by username, then verify the hashed password
            var user = users.FirstOrDefault(x =>
                string.Equals(x.Username, model.Username.Trim(), StringComparison.OrdinalIgnoreCase));

            if (user == null || !CheckPassword(user, model.Password, users))
            {
                ViewBag.Error = "Invalid username or password.";
                return View(model);
            }

            if (user.Role != "Admin" && user.Role != "Teacher" && user.Role != "Student")
            {
                ViewBag.Error = "This account has an unknown role.";
                return View(model);
            }

            SessionHelper.SignIn(user);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Dashboard", user.Role);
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
            JsonHelper.WriteJson(AcademicService.UsersFile, users);
            return true;
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            SessionHelper.ClearSession();

            return RedirectToAction("Login");
        }
    }
}
