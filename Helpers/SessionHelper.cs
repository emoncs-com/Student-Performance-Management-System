using System.Web;

namespace StudentPerformanceManagementSystem.Helpers
{
    public static class SessionHelper
    {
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
        }
    }
}