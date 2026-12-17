using System;
using Microsoft.AspNetCore.Mvc;
using netcore6Project.Models;
using System.Collections.Generic;
using netcore6Project.Config;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json.Linq;
using netcore6Project.HelperClass;
using Microsoft.AspNetCore.Http;
using netcore6Project.Resources;

using System.Net;

namespace netcore6Project.Filters
{
    public class RoutePermissionFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string [] requestValues = context.HttpContext.Request.Path.ToString().Split(new char[] {'/'}, StringSplitOptions.RemoveEmptyEntries);
            string requestController = requestValues.Length >=1 ? requestValues[0].ToUpper().Trim() : "";
            string requestAction = requestValues.Length >=2 ? requestValues[1].ToUpper().Trim() : "";
            string requestMethod = context.HttpContext.Request.Method.ToUpper().Trim();
            bool isAjaxRequestAction = (requestController.Equals("API")) ? true : false;

            UserProfile sessionProfile = null;
            
            try {
            sessionProfile = new UserProfile(context.HttpContext.Session.GetSession<byte[]>(Define.Application.SESSION_KEY));
                if(sessionProfile == null ) {
                    context.Result = netcore6Project.Config.Route.FailureRoute; 
                }
            }
            catch (Exception ex) {
                String Message = ex.ToString();
                // Prompt user session ended
                if (requestController.Equals("API")) {
                    ((Controller)context.Controller).TempData["ERROR"] = Config.AppLocale.SessionExpired;
                    context.Result = new StatusCodeResult((int)HttpStatusCode.Unauthorized);
                }
                else {
                    ((Controller)context.Controller).TempData["INFO"] = Config.AppLocale.SessionDisplay;
                    context.Result = netcore6Project.Config.Route.FailureRoute;
                }
                // else {
                //     ((Controller)context.Controller).TempData["ERROR"] = Config.AppLocale.SessionExpired;
                //     context.Result = netcore6Project.Config.Route.FailureRoute;
                // }
                
                //((Controller)context.Controller).TempData["ERROR"] = AppLocale.SessionExpired;
                return;
            }
           
        }
    }
}

