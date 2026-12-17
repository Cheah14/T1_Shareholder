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
    public class AgentAdjustmentCreditReportController : BaseController
    {
        private readonly LocService SharedLocalizer;

        public AgentAdjustmentCreditReportController(LocService localizer)
        {
            SharedLocalizer = localizer;
        }

        public IActionResult Index(string fromDate, string toDate)
        {
            base.Init();
            var repo = new RepoAdjustmentCreditReport();
            var model = new AgentAdjustmentCreditModel();

            // Store search filters in model
            model.SearchFromDate = string.IsNullOrEmpty(fromDate) ? DateTime.Now.ToString("yyyy-MM-dd") : fromDate;
            model.SearchToDate = string.IsNullOrEmpty(toDate) ? DateTime.Now.ToString("yyyy-MM-dd") : toDate;

            long currentUserId = base.PROFILE.MemberId;  

            // Fetch agent list
            var wallets = repo.GetCreditTransaction(
                $"{model.SearchFromDate} 00:00:00.000",
                $"{model.SearchToDate} 23:59:59.000",
                currentUserId
            );

            // Map to AgentListModel and store in AgentList
            model.agentAdjustmentCreditListModel = wallets.Select(a => new AgentAdjustmentCreditListModel
            {
                TransId = a.TransId,
                DateCreate = a.DateCreate,
                TransTypeDescr = a.TransTypeDescr,
                Description = a.Description,
                Amount = a.Amount,
                Credit = a.Credit,
                Debit = a.Debit,
                MemberId = a.MemberId,
                LoginUsername = a.LoginUsername
            }).ToList();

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

            return View(model); // send model to view
        }

    }
}