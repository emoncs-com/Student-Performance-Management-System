using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Routing;

namespace StudentPerformanceManagementSystem.Helpers
{
    /// <summary>
    /// Allows an action only for logged-in users with one of the given roles.
    /// Not logged in -> login page. Wrong role -> that user's own dashboard.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class RoleAuthorizeAttribute : FilterAttribute, IAuthorizationFilter
    {
        private readonly string[] _roles;

        public RoleAuthorizeAttribute(params string[] roles)
        {
            _roles = roles ?? new string[0];
        }

        public void OnAuthorization(AuthorizationContext filterContext)
        {
            var user = SessionHelper.CurrentUser;

            if (user == null)
            {
                var returnUrl = filterContext.HttpContext.Request.RawUrl;
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                {
                    { "controller", "Account" },
                    { "action", "Login" },
                    { "returnUrl", returnUrl }
                });
                return;
            }

            if (_roles.Length > 0 && !_roles.Contains(user.Role))
            {
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                {
                    { "controller", user.Role },
                    { "action", "Dashboard" }
                });
            }
        }
    }
}
