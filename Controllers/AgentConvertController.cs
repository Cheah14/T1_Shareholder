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
    public class AgentConvertController : BaseController
    {
        private readonly LocService SharedLocalizer;

        public AgentConvertController(LocService localizer)
        {
            SharedLocalizer = localizer;
        }

        public IActionResult Index()
        {
            base.Init();
            long id = base.PROFILE.MemberId;

            var repoMemberBalance = new RepoMemberBalance();
            var userprofileModel = new UserProfileModel();

            userprofileModel.memberWalletBalanceModel = repoMemberBalance.GetTotalBalance2(id);
            var availableBalance = userprofileModel.memberWalletBalanceModel
                                    .FirstOrDefault(x => x.Type == "CreditBalance");

            if (userprofileModel.memberbalancemodel2 == null)
                userprofileModel.memberbalancemodel2 = new MemberBalanceModel();

            userprofileModel.memberbalancemodel2.TotalAsset2 = availableBalance != null
                                                                ? availableBalance.Value
                                                                : 0;
            var availableCashBalance = userprofileModel.memberWalletBalanceModel
                                    .FirstOrDefault(x => x.Type == "CashBalance");
            userprofileModel.memberbalancemodel2.TotalCashBalance2 = availableCashBalance != null
                                                                ? availableCashBalance.Value
                                                                : 0;

            return View(userprofileModel);
        }

        [HttpPost]
        public IActionResult Index(decimal Amount, string SecurePin)
        {
            base.Init();
            
            var repo = new RepoAgentConvert();
            string error = string.Empty;
            decimal amount = Amount;
            int currencyId = base.PROFILE.BaseCurrency;
            //request.CurrencyId;
            string securePin = SecurePin;
            long id = repo.UpdateConvertValueAgent(Amount, securePin, currencyId, base.PROFILE.ID);

            if (id == Config.Define.Database.ERROR_ID)
            {
                error = @SharedLocalizer.GetLocalizedHtmlString(repo.GetErrorMessage);
                return Ok(new { success = false, message = error }); 
            }

            return Ok(new{success = true, message = "Transfer successful"});

        }

    }
}