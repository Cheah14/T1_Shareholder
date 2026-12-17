using System.Data;
using Microsoft.AspNetCore.Mvc;
using netcore6Project.DTO;
using netcore6Project.Repo;
using netcore6Project.HelperClass;
using netcore6Project.Config;
using netcore6Project.Resources;
using Microsoft.Extensions.Options;
using System.Net;
using System.Linq;

namespace netcore6Project.Controllers
{
    public class LoginController : BaseController
    {
        
        private readonly LocService SharedLocalizer;

        private readonly bool IS_ADMIN;

        public LoginController(LocService localizer, IOptions<GlobalSettings> options)
        {
            SharedLocalizer = localizer;
            IS_ADMIN = options.Value.IS_ADMIN;
        }

        // [HttpGet]
        // public IActionResult Login()
        // {
        //     // if(HttpContext.Session.Get(Define.Application.SESSION_KEY) != null) {
        //     //     return Redirect("~/Home/Index");
        //     // }
        //     // //HttpContext.Session.Remove(Define.Application.SESSION_KEY);
        //     // HttpContext.Session.Clear();
        //     return View();
        // }
        [HttpGet]
        public IActionResult Login()
        {
            // If already logged in, go to home
            if (HttpContext.Session.Get(Define.Application.SESSION_KEY) != null)
            {
                return RedirectToAction("Index", "Home");
            }
            bool AUTO_LOGIN_ENABLED = false;
            if (AUTO_LOGIN_ENABLED)
            {
                return AutomateLogin();
            }
            TempData.Remove("ERROR");
            return View();
        }

        [HttpPost]
        public IActionResult Login([FromForm] LoginDTO Login)
        {
            Guid g = Guid.NewGuid();

            string Username = Login.Username;
            string Password = Login.Password;
            string SessionCode = g.ToString().Replace("-", "") ?? "";
            //string RemoteIPAddress = HttpContext.Connection.RemoteIpAddress.ToString() ?? "";
            string ip = HttpContext.Request.Headers["CF-Connecting-IP"].FirstOrDefault() ?? HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(ip))
            {
                ip = ip.Split(',')[0].Trim();
            }
            else
            {
                ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            }

            // Convert IPv6 → IPv4 if needed
            if (System.Net.IPAddress.TryParse(ip, out var address))
            {
                if (address.IsIPv4MappedToIPv6)
                {
                    address = address.MapToIPv4();
                }
                ip = address.ToString();
            }
            if (ip == "::1")
            {
                ip = "127.0.0.1";
            }

            string RemoteIPAddress = ip ?? "";
            string RemoteIPAddr      = Login.RemoteIPAddr ?? "";
            string RemoteAgent = HttpContext.Request.Headers["User-Agent"].ToString() ?? "";
            string ClientIdentifier = Login.ClientIdentifier ?? "";    
            string RemoteLocation = Login.RemoteLocation ?? "";
            string RemoteCordinate = Login.RemoteCordinate ?? "";
            string RemoteTimezone = Login.RemoteTimezone ?? "";
            string RemoteISP = Login.RemoteISP ?? "";
      

            var repo = new RepoLogin();
            DTO.LoginDTO userTBL = repo.getBaseCurrency();
            DataTable userTbl = repo.SignIn(Username, Password, SessionCode, RemoteIPAddress, RemoteAgent, ClientIdentifier,RemoteLocation,RemoteCordinate,RemoteTimezone,RemoteISP);
            if (userTbl != null && userTbl.Rows.Count > 0)
            {
                if (userTbl.Columns.Contains("Id") && Int64.Parse(userTbl.Rows[0]["Id"].ToString()) == Define.Database.ERROR_ID)
                {
                    string ErrorMessage = userTbl.Rows[0]["Msg"].ToString() ?? "";
                    base.AlertError(SharedLocalizer.GetLocalizedHtmlString(ErrorMessage));
                    return View();
                }

                long Id           = Int64.Parse(userTbl.Rows[0]["MemberId"].ToString());
                int MemberId      = Int32.Parse(userTbl.Rows[0]["MemberId"].ToString());
                int AccType       = Int32.Parse(userTbl.Rows[0]["_AccType"].ToString());
                string AccMode    = userTbl.Rows[0]["_AccMode"].ToString();
                string MemberRank = userTbl.Rows[0]["MemberRank"].ToString();
                string Status     = userTbl.Rows[0]["Status"].ToString();
                int BaseCurrency  = Int32.Parse(userTBL.CurrencyId.ToString());
                string BaseCurrencyName = userTBL.Name.ToString();
                //long MainId = Int64.Parse(userTbl.Rows[0]["OriginMemberId"].ToString());

                // if (IS_ADMIN && AccType != Define.AccType.ADMIN)
                // {
                //     base.AlertError(SharedLocalizer.GetLocalizedHtmlString("dberror_identityNotFound"));
                //     return View();
                // }
                ////-----------for Agent only-------------------------
                if (AccType == 9)
                {
                    base.AlertError(SharedLocalizer.GetLocalizedHtmlString("dberror_identityNotFound"));
                    return View();
                }

                UserProfile userProfile = new()
                {
                    ID = MemberId,
                    MemberId = MemberId,
                    AccType = AccType,
                    Username = Login.Username,
                    BaseCurrency = BaseCurrency,
                    BaseCurrencyName = BaseCurrencyName
                };

                HttpContext.Session.SetSession(Define.Application.SESSION_KEY, userProfile.ToByteArray());
            }
            
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            //HttpContext.Session.Remove(Define.Application.SESSION_KEY);
            return Redirect("~/Login/Login");
        }

        private IActionResult AutomateLogin()
        {
            // 🔹 Fixed credentials
            //string Username = "1agent";
            //string Password = "123456";
            string Username = "admin";
            string Password = "123456";

            // Create a fake LoginDTO to reuse your existing POST Login logic
            var autoLoginDTO = new LoginDTO
            {
                Username = Username,
                Password = Password,
                ClientIdentifier = "AUTOLOGIN"
            };

            // 🔹 Call your existing Login([FromForm] LoginDTO Login) method directly
            return Login(autoLoginDTO);
        }

    }
}