using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using netcore6Project.Models;
using netcore6Project.Repo;
using netcore6Project.HelperClass;
using netcore6Project.Resources;

namespace netcore6Project.Controllers
{
    [netcore6Project.Filters.RoutePermissionFilter]
    public class AgentFirstRechargeReportController : BaseController
    {
        private readonly LocService SharedLocalizer;

        public AgentFirstRechargeReportController(LocService localizer)
        {
            SharedLocalizer = localizer;
        }

        public IActionResult Index(FirstRechargeReportModel model)
        {
            base.Init();
            var BaseCurrencyname = base.PROFILE.BaseCurrencyName;
            var firstrechargereport = new FirstRechargeReportModel();
            firstrechargereport.BaseCurrencyName = BaseCurrencyname;
            string localizedText1 = SharedLocalizer.GetLocalizedHtmlString("vue_text1");
            ViewBag.LocalizedText1 = localizedText1;
            string localizedText2 = SharedLocalizer.GetLocalizedHtmlString("vue_text2");
            ViewBag.LocalizedText2 = localizedText2;
            long userId = base.PROFILE.MemberId;
            ViewBag.Memberparentid = userId;
            
            return View(firstrechargereport);
        }
    }
}