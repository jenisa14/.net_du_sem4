using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;

namespace Quizmanagement
{
    public static class CommonVariables
    {
        private static IHttpContextAccessor _httpContextAccessor;

        static CommonVariables()
        {
            _httpContextAccessor = new HttpContextAccessor();
        }

        public static int? UserID()
        {
            int? userID = null;
            if (_httpContextAccessor.HttpContext.Session.GetString("UserID") != null)
            {
                userID = Convert.ToInt32(_httpContextAccessor.HttpContext.Session.GetString("UserID"));
            }
            return userID;
        }

        public static string? UserName()
        {
            string? userName = null;
            if (_httpContextAccessor.HttpContext.Session.GetString("UserName") != null)
            {
                userName = _httpContextAccessor.HttpContext.Session.GetString("UserName");
            }
            return userName;
        }

        public static string? Email()
        {
            return _httpContextAccessor.HttpContext.Session.GetString("Email");
        }
    }

    public class CheckAccess : ActionFilterAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext filterContext)
        {
            if (filterContext.HttpContext.Session.GetString("UserID") == null)
            {
                filterContext.Result = new RedirectResult("~/MST_User/MST_UserList");
            }
        }

        public override void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.HttpContext.Session.GetString("UserID") == null)
            {
                context.HttpContext.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
                context.HttpContext.Response.Headers["Expires"] = "-1";
                context.HttpContext.Response.Headers["Pragma"] = "no-cache";
            }
            base.OnResultExecuting(context);
        }
    }
    
}