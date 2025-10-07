using ERP.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace ERP.Web
{
    public class AuthLogin : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HttpContext.Session.GetInt32("userid") == null)
            {
                var values = new RouteValueDictionary(new
                {
                    action = "Login",
                    controller = "Login",
                    area = "Login",
                });
                filterContext.Result = new RedirectToRouteResult(values);
            }
            base.OnActionExecuting(filterContext);
        }
    }

    public class AuthAction : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            //string message = filterContext.RouteData.Values["controller"] +
            //                    " & " + filterContext.RouteData.Values["action"] +
            //                    @" = OnResultExecuting     " + DateTime.Now.ToString("F") + Environment.NewLine;
            if (filterContext.HttpContext.Session.GetInt32("usertypeid") != 1)
            {
                string actionname = ((Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor)filterContext.ActionDescriptor).ActionName;
                var objComplex = filterContext.HttpContext.Session.GetObject<List<ViewUserRights>>("ComplexObject");
                var actionrow = objComplex.Find(x => x.MenuAction == actionname);
                if (actionrow == null)
                {
                    var values = new RouteValueDictionary(new
                    {
                        action = "Login",
                        controller = "Login",
                        area = "Login",
                    });
                    filterContext.Result = new RedirectToRouteResult(values);
                }
            }
            base.OnActionExecuting(filterContext);
        }
    }

    public static class SessionExtensions
    {
        public static void SetObject(this ISession session, string key, object value)
        {
            session.SetString(key, JsonConvert.SerializeObject(value));
        }

        public static T GetObject<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default(T) : JsonConvert.DeserializeObject<T>(value);
        }
    }
}
