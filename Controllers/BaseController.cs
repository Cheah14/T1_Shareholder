using netcore6Project.Config;
using netcore6Project.HelperClass;
using Microsoft.AspNetCore.Mvc;

namespace netcore6Project.Controllers
{
    public class BaseController : Controller
    {
        public UserProfile PROFILE;
        
        public BaseController()
        {
                
        }
        
        public void Init()
        {
            this.InitLoggedUserCredentials();
        }

        // protected void InitLoggedUserCredentials()
        // {
        //     PROFILE = new UserProfile(HttpContext.Session.GetSession<byte[]>(Define.Application.SESSION_KEY));
        // }
        protected void InitLoggedUserCredentials()
        {
            byte[] sessionData = HttpContext.Session.GetSession<byte[]>(Define.Application.SESSION_KEY);

            if (sessionData != null)
            {
                PROFILE = new UserProfile(sessionData);
            }
            else
            {
                // Handle the case when session data is null
                // You can log an error, set default values, or take appropriate action
                // For example:
                PROFILE = new UserProfile(); // Assuming you have a parameterless constructor
            }
        }

        
        #region Alert
        public void Alert(string message, Define.AlertType alert_type)
        {
            TempData[alert_type.ToString()] = message;
        }

        public void AlertWarning (string message)
        {
            this.Alert(message, Define.AlertType.WARNING);
        }

        public void AlertSuccess (string message)
        {
            this.Alert(message, Define.AlertType.SUCCESS);
        }

        public void AlertError (string message)
        {
            this.Alert(message, Define.AlertType.ERROR);
        }
        #endregion Alert
                
    }
}