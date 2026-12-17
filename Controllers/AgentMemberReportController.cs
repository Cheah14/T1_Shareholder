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
    public class AgentMemberReportController : BaseController
    {
        private readonly LocService SharedLocalizer;

        public AgentMemberReportController(LocService localizer)
        {
            SharedLocalizer = localizer;
        }

        public IActionResult Index(MemberReportModel type)
        {
            base.Init();
            var BaseCurrencyname = base.PROFILE.BaseCurrencyName;
            var memberreportmodel = new MemberReportModel();
            var repoGame = new RepoGame();
            var repoGameCategory = new RepoGameCategory();
            var repousername = new RepoMemberReport();
            var repousernamese = new RepoMessageSetting();
            memberreportmodel.BaseCurrencyName = BaseCurrencyname;
            memberreportmodel.gameVendorModel = repoGame.GetVendorName();
            memberreportmodel.gameCategoryModel = repoGameCategory.GetAllName();
            memberreportmodel.memberModel = repousername.GetUsernameByParent(base.PROFILE.MemberId);
            string localizedText1 = SharedLocalizer.GetLocalizedHtmlString("vue_text1");
            ViewBag.LocalizedText1 = localizedText1;
            string localizedText2 = SharedLocalizer.GetLocalizedHtmlString("vue_text2");
            ViewBag.LocalizedText2 = localizedText2;
            long userId = base.PROFILE.MemberId;
            ViewBag.CurrentUserId = userId;
            
            return View(memberreportmodel);
        }

        public IActionResult GetUsernameByParent()
        {
            base.Init();
            var repo = new RepoMemberReport();
            var usernames = repo.GetUsernameByParent(base.PROFILE.MemberId);
    
            return Json(usernames);
        }

        public IActionResult GetUsername2ByParent(string searchQuery)
        {
            base.Init();
            var repo = new RepoMemberReport();
            var usernames = repo.GetUsername2ByParent(base.PROFILE.MemberId,searchQuery);
    
            return Json(usernames);
        }

        public IActionResult GetUsernameByParentAll(string searchQuery)
        {
            base.Init();
            var repo = new RepoMemberReport();
            var usernames = repo.GetUsernameByParentAll(searchQuery);
    
            return Json(usernames);
        }
    }
}