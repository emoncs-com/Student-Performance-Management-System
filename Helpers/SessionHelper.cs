using System.Web;
using StudentPerformanceManagementSystem.Models;

namespace StudentPerformanceManagementSystem.Helpers
{
    public static class SessionHelper
    {
        public const string CurrentUserKey = "CurrentUser";

        public static void SetSession(string key, object value)
        {
            HttpContext.Current.Session[key] = value;
        }

        public static object GetSession(string key)
        {
            return HttpContext.Current.Session[key];
        }

        public static void RemoveSession(string key)
        {
            HttpContext.Current.Session.Remove(key);
        }

        public static void ClearSession()
        {
            HttpContext.Current.Session.Clear();
            HttpContext.Current.Session.Abandon();
        }

        /// <summary>The logged-in user, or null.</summary>
        public static User CurrentUser
        {
            get
            {
                var context = HttpContext.Current;
                if (context == null || context.Session == null)
                    return null;

                return context.Session[CurrentUserKey] as User;
            }
        }

        /// <summary>Logs the user out but keeps the session (so TempData messages survive).</summary>
        public static void SignOut()
        {
            RemoveSession(CurrentUserKey);
        }

        /// <summary>Stores the user in session without the password hash.</summary>
        public static void SignIn(User user)
        {
            SetSession(CurrentUserKey, new User
            {
                UserId = user.UserId,
                ReferenceId = user.ReferenceId,
                Username = user.Username,
                Role = user.Role
            });
        }
    }
}
