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
using Microsoft.AspNetCore.Routing.Constraints;
using netcore6Project.Filters;

namespace netcore6Project.Controllers
{
    [RoutePermissionFilter]
    public class AgentTransferController : BaseController
    {
        private readonly LocService SharedLocalizer;

        public AgentTransferController(LocService localizer)
        {
            SharedLocalizer = localizer;
        }

        // public IActionResult Index()
        // {
        //     base.Init();
        //     long id = base.PROFILE.MemberId;
        //     var repoMemberBalance = new RepoMemberBalance();
        //     var userprofileModel = new UserProfileModel();
        //     userprofileModel.memberWalletBalanceModel = repoMemberBalance.GetTotalBalance2(id);
        //     userprofileModel.memberbalancemodel2 = repoMemberBalance.GetTotalAsset2(id);
                    
        //     //return Json(userprofileModel);
        //     return View(userprofileModel);
        // }
        public IActionResult Index()
        {
            base.Init();
            long id = base.PROFILE.MemberId;

            var repoMemberBalance = new RepoMemberBalance();
            var userprofileModel = new UserProfileModel();

            // Fetch all wallet balances
            userprofileModel.memberWalletBalanceModel = repoMemberBalance.GetTotalBalance2(id);

            // Find the AvailableBalance row
            var availableBalance = userprofileModel.memberWalletBalanceModel
                                    .FirstOrDefault(x => x.Type == "CashBalance");

            // Ensure MemberBalanceModel2 exists
            if (userprofileModel.memberbalancemodel2 == null)
                userprofileModel.memberbalancemodel2 = new MemberBalanceModel();

            // Assign value if found
            userprofileModel.memberbalancemodel2.TotalAsset2 = availableBalance != null
                                                                ? availableBalance.Value
                                                                : 0;

            return View(userprofileModel);
        }

        [HttpPost]
        public IActionResult Index(string MobileNo, decimal Amount, string SecurePin)
        {
            base.Init();
            var repo = new RepoAgent();
            string error = string.Empty;
            string mobileno = MobileNo;
            decimal amount = Amount;
            int currencyId = base.PROFILE.BaseCurrency;
            //request.CurrencyId;
            string securePin = SecurePin;
            long id = repo.UpdateAdjustmentValueAgent(mobileno, Amount, securePin, currencyId, base.PROFILE.ID);

            if (id == Config.Define.Database.ERROR_ID)
            {
                error = @SharedLocalizer.GetLocalizedHtmlString(repo.GetErrorMessage);
                return Ok(new { success = false, message = error }); 
            }

            return Ok(new{success = true, message = "Transfer successful"});

        }

    }
}