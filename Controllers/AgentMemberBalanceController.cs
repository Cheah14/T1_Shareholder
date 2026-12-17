using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using netcore6Project.Models;
using netcore6Project.Repo;
using netcore6Project.Config;
using Microsoft.Extensions.Logging;
using netcore6Project.HelperClass;
using System.Data;
using netcore6Project.Resources;


namespace netcore6Project.Controllers
{
    public class AgentMemberBalanceController : BaseController
    {
        private readonly LocService SharedLocalizer;
        
        public AgentMemberBalanceController(LocService localizer)
        {
            SharedLocalizer = localizer;
        }
        
        public IActionResult Index()
        {
            base.Init();
            var basecurrency = base.PROFILE.BaseCurrency;
            var BaseCurrencyname = base.PROFILE.BaseCurrencyName;
            var memberBalanceModel = new MemberBalanceModel();
            memberBalanceModel.BaseCurrencyName = BaseCurrencyname;
            string localizedText1 = SharedLocalizer.GetLocalizedHtmlString("vue_text1");
            ViewBag.LocalizedText1 = localizedText1;
            string localizedText2 = SharedLocalizer.GetLocalizedHtmlString("vue_text2");
            ViewBag.LocalizedText2 = localizedText2;
            long id = base.PROFILE.MemberId;
            if (id == 9)
            {
                ViewBag.MemberId = "";
            }
            else {
                ViewBag.MemberId = id;
            }

            return View(memberBalanceModel);
        }
        
    }
}
