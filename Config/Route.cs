using Microsoft.AspNetCore.Mvc;


namespace netcore6Project.Config
{
    public static class Route
    {
        public static RedirectToRouteResult FailureRoute
        {
            get
            {
                return new RedirectToRouteResult(new RouteValueDictionary(new
                {
                    controller = "Login",
                    action = "Login"
                }));
            }
        }

        //add code
        public static RedirectToRouteResult NoPermissionRoute
        {
            get
            {
                return new RedirectToRouteResult(new RouteValueDictionary(new
                {
                    controller = "Home",
                    action = "Index"
                }));
            }
        }
    }
}