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
    public class UserProfileController : BaseController
    {
        private readonly LocService SharedLocalizer;

        public UserProfileController(LocService localizer)
        {
            SharedLocalizer = localizer;
        }

        public IActionResult Index()
        {
            base.Init();
            var userprofileModel = new UserProfileModel();
            var memberid = base.PROFILE.MemberId;
            userprofileModel.MemberId = memberid;
            var username = base.PROFILE.Username;
            userprofileModel.LoginUsername = username;

            return View(userprofileModel);
        }

        public IActionResult GetTotalAsset()
        {
            base.Init();
            long userid = base.PROFILE.MemberId;
            var repoMemberBalance = new RepoMemberBalance();
            var userprofileModel = new UserProfile2Model();

            try
            {
                userprofileModel.memberWalletBalanceModel = repoMemberBalance.GetTotalBalance3(userid);

                if (userprofileModel.memberWalletBalanceModel == null ||
                    !userprofileModel.memberWalletBalanceModel.Any())
                {
                    userprofileModel.memberWalletBalanceModel = new List<MemberWalletBalanceModel>
                    {
                        new MemberWalletBalanceModel { Type = "CampaignBalance", Value = 0 },
                        new MemberWalletBalanceModel { Type = "CashBalance",     Value = 0 },
                        new MemberWalletBalanceModel { Type = "CreditBalance",   Value = 0 }
                    };
                }
            }
            catch (Exception ex)
            {
                userprofileModel.memberWalletBalanceModel = new List<MemberWalletBalanceModel>
                {
                    new MemberWalletBalanceModel { Type = "CampaignBalance", Value = 0 },
                    new MemberWalletBalanceModel { Type = "CashBalance",     Value = 0 },
                    new MemberWalletBalanceModel { Type = "CreditBalance",   Value = 0 }
                };
            }

            return Json(userprofileModel);
        }

        [HttpPost]
        public IActionResult Index([FromForm] UserProfileModel profile)
        {
            base.Init();
            var userprofileModel = new UserProfileModel();
            var Repo = new RepoUserProfile();
            var memberid = base.PROFILE.MemberId;
            userprofileModel = Repo.GetOriPassword(memberid);
            userprofileModel.MemberId = memberid;

            string oripassword = userprofileModel.LoginPassword;
            string oldpassword = profile.OldPassword;
            string renewpassword = profile.ReNewPassword;
            string newpassword = profile.NewPassword;
            if(string.IsNullOrEmpty(oldpassword))
            {
                base.AlertError(@SharedLocalizer.GetLocalizedHtmlString("dberror_OldPassword_IsNullOrEmpty"));
                return RedirectToAction("Index", "UserProfile");
            }
            if(string.IsNullOrEmpty(newpassword))
            {
                base.AlertError(@SharedLocalizer.GetLocalizedHtmlString("dberror_NewPassword_IsNullOrEmpty"));
                return RedirectToAction("Index", "UserProfile");
            }
            if(string.IsNullOrEmpty(renewpassword))
            {
                base.AlertError(@SharedLocalizer.GetLocalizedHtmlString("dberror_ReOldPassword_IsNullOrEmpty"));
                return RedirectToAction("Index", "UserProfile");
            }
            if(string.IsNullOrEmpty(oripassword))
            {
                base.AlertError(@SharedLocalizer.GetLocalizedHtmlString("dberror_OriPassword_IsNullOrEmpty"));
                return RedirectToAction("Index", "UserProfile");
            }
            if(oldpassword != oripassword)
            {
                base.AlertError(@SharedLocalizer.GetLocalizedHtmlString("dberror_OldPassword_NotSameOriOldPassword"));
                return RedirectToAction("Index", "UserProfile");
            }
            if(newpassword.Length < 6)
            {
                base.AlertError(@SharedLocalizer.GetLocalizedHtmlString("dberror_NewPassword_LengthSmallerthan6"));
                return RedirectToAction("Index", "UserProfile");
            }
            if(newpassword == oripassword)
            {
                base.AlertError(@SharedLocalizer.GetLocalizedHtmlString("dberror_NewPassword_SameOriPassword"));
                return RedirectToAction("Index", "UserProfile");
            }
            if(renewpassword != newpassword)
            {
                base.AlertError(@SharedLocalizer.GetLocalizedHtmlString("dberror_ReNewPassword_NotSameNewPassword"));
                return RedirectToAction("Index", "UserProfile");
            }

            long ID = Repo.UpdateProfilePassword(profile.MemberId, profile.OldPassword, profile.NewPassword, profile.ReNewPassword, base.PROFILE.ID);
            if (ID != Config.Define.Database.ERROR_ID)
            {
                base.AlertSuccess(@SharedLocalizer.GetLocalizedHtmlString("db_Update_Success"));
                return RedirectToAction("Index", "UserProfile");
            }
            base.AlertError(@SharedLocalizer.GetLocalizedHtmlString(Repo.GetErrorMessage));
            return RedirectToAction("Index", "UserProfile");
        }

        // public IActionResult Transfer()
        // {
        //     base.Init();
        //     long memberid = base.PROFILE.MemberId;
        //     var repo = new RepoUserProfile();
        //     //var userTransferModel = new UserTransferModel();
        //     var userTransferModel = repo.GetUserTransfer(memberid);
       

        //     return View(userTransferModel);
        // }

        // [HttpPost]
        // public IActionResult Transfer([FromForm] UserTransferModel profile)
        // {
        //     base.Init();
        //     var userTransferModel = new UserTransferModel();
        //     var userprofileModel = new UserProfileModel();
        //     var Repo = new RepoUserProfile();
        //     var memberid = base.PROFILE.MemberId;
        //     userprofileModel = Repo.GetOriPassword(memberid);
        //     userprofileModel.MemberId = memberid;

        //     string oripassword = userprofileModel.LoginPassword;
        //     string passwrod = profile.Password;
    
        //     if(string.IsNullOrEmpty(passwrod))
        //     {
        //         base.AlertError(@SharedLocalizer.GetLocalizedHtmlString("dberror_OldPassword_IsNullOrEmpty"));
        //         return RedirectToAction("Transfer", "UserProfile");
        //     }
        //     if(string.IsNullOrEmpty(oripassword))
        //     {
        //         base.AlertError(@SharedLocalizer.GetLocalizedHtmlString("dberror_OriPassword_IsNullOrEmpty"));
        //         return RedirectToAction("Transfer", "UserProfile");
        //     }
        //     if(passwrod != oripassword)
        //     {
        //         base.AlertError(@SharedLocalizer.GetLocalizedHtmlString("dberror_Password_NotSamePassword"));
        //         return RedirectToAction("Transfer", "UserProfile");
        //     }

        //     long ID = Repo.TransferCreditToCash(profile.MemberId, profile.Amount, base.PROFILE.ID);
        //     if (ID != Config.Define.Database.ERROR_ID)
        //     {
        //         base.AlertSuccess(@SharedLocalizer.GetLocalizedHtmlString("db_Update_Success"));
        //         return RedirectToAction("Transfer", "UserProfile");
        //     }
        //     base.AlertError(@SharedLocalizer.GetLocalizedHtmlString(Repo.GetErrorMessage));
        //     return RedirectToAction("Transfer", "UserProfile");
        // }
    }
}