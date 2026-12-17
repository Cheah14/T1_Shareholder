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
    public class AgentWalletTransferLogController : BaseController
    {
        private readonly LocService SharedLocalizer;

        public AgentWalletTransferLogController(LocService localizer)
        {
            SharedLocalizer = localizer;
        }

        public IActionResult Index(string fromDate, string toDate)
        {
            base.Init();
            var repo = new RepoWalletTransferLog();
            var model = new WalletTransferLogModel();

            // Store search filters in model
            model.SearchFromDate = string.IsNullOrEmpty(fromDate) ? DateTime.Now.ToString("yyyy-MM-dd") : fromDate;
            model.SearchToDate = string.IsNullOrEmpty(toDate) ? DateTime.Now.ToString("yyyy-MM-dd") : toDate;
            string sendername = "";
            string receivedname = "" ;

            long currentUserId = base.PROFILE.MemberId;  

            // Fetch agent list
            var wallets = repo.GetWalletTransfer(
                sendername,
                receivedname,
                $"{model.SearchFromDate} 00:00:00.000",
                $"{model.SearchToDate} 23:59:59.000",
                currentUserId
            );

            // Map to AgentListModel and store in AgentList
            model.walletTransferLogList = wallets.Select(a => new WalletTransferLogListModel
            {
                TransId = a.TransId,
                DateCreate = a.DateCreate,
                TransTypeDescr = a.TransTypeDescr,
                CurrencyName = a.CurrencyName,
                Amount = a.Amount,
                SenderMobileNo = a.SenderMobileNo,
                SenderAccTypeDescr = a.SenderAccTypeDescr,
                SenderBalBefore = a.SenderBalBefore,
                SenderBalAfter = a.SenderBalAfter,
                ReceiverMobileNo = a. ReceiverMobileNo,
                ReceiverAccTypeDescr = a.ReceiverAccTypeDescr,
                ReceiverBalBefore = a.ReceiverBalBefore,
                ReceiverBalAfter = a.ReceiverBalAfter,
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

        // public IActionResult Index()
        // {
        //     base.Init();
        //     var repo = new RepoWalletTransferLog();
        //     var model = new WalletTransferLogModel();
        //     string localizedText1 = SharedLocalizer.GetLocalizedHtmlString("vue_text1");
        //     ViewBag.LocalizedText1 = localizedText1;
        //     string localizedText2 = SharedLocalizer.GetLocalizedHtmlString("vue_text2");
        //     ViewBag.LocalizedText2 = localizedText2;
        //     long id = base.PROFILE.MemberId;
        //     if (id == 9)
        //     {
        //         ViewBag.MemberId = "";
        //     }
        //     else {
        //         ViewBag.MemberId = id;
        //     }
            
        //     return View(model);
        // }

    }
}