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
using netcore6Project.Filters;

namespace netcore6Project.Controllers
{
    [RoutePermissionFilter]
    public class AgentMemberController : BaseController
    {
        private readonly LocService SharedLocalizer;

        public AgentMemberController(LocService localizer)
        {
            SharedLocalizer = localizer;
        }

        public IActionResult Index(string loginUsername, string fullName, long userId)
        {
            base.Init();

            var repoAgent = new RepoMember();
            var model = new AgentMemberModel();

            // Store search filters in model
            model.SearchLoginUsername = loginUsername ?? "";
            model.SearchFullName = fullName ?? "";
            long directuserid = userId;
            long currentUserId= 0;
            if(userId == 0)
            {
                currentUserId = base.PROFILE.MemberId;            
            }
            else
            {
                currentUserId = directuserid;
            }

            // Fetch agent list
            var memebers = repoAgent.GetMembers(
                model.SearchLoginUsername,
                model.SearchFullName,
                currentUserId
            );

            // Map to AgentListModel and store in AgentList
            model.AgentMemberList = memebers.Select(a => new AgentMemberList2Model
            {
                MemberId = a.MemberId,
                FullName = a.FullName,
                LoginUsername = a.LoginUsername,
                DateRegister = a.DateRegister,
                MobileNo = a.MobileNo,                  
                EmailAddr = a.EmailAddr,                
                MemberRankDescr = a.MemberRankDescr,   
                ReferralRankName = a.ReferralRankName,  
                AccTypeDescr = a.AccTypeDescr,
                ReferralCode = a.ReferralCode,
                RiskTagDescr = a.RiskTagDescr,          
                RiskTagColorHex = a.RiskTagColorHex,    
                CurrencyId = a.CurrencyId,              
                WinLimit = a.WinLimit,                 
                CreditLimit = a.CreditLimit,
                Commission = a.Commission,
                CashBalance = a.CashBalance,
                CreditBalance = a.CreditBalance,
                PointBalance = a.PointBalance,
                Parent_Username = a.Parent_Username,
                Parent_FullName = a.Parent_FullName,
                Parent_MobileNo = a.Parent_MobileNo,   
                Parent_EmailAddr = a.Parent_EmailAddr,  
                TotalDownlines = a.TotalDownlines,   
                PlayerCount = a.PlayerCount,    
                DateLastLogin = a.DateLastLogin,
                RecentActiveIP = a.RecentActiveIP,
                StatusDescr = a.StatusDescr
            }).ToList();
            var BaseCurrencyname = base.PROFILE.BaseCurrencyName;
            //var memberreportmodel = new MemberReportModel();
            var repoGame = new RepoGame();
            var repoGameCategory = new RepoGameCategory();
            var repousername = new RepoMemberReport();
            var repousernamese = new RepoMessageSetting();
            var repoMemberRank = new RepoMemberRank();

            string transfer1 = SharedLocalizer.GetLocalizedHtmlString("Transfer_Balance");
            ViewBag.Transfer_Balance = transfer1;
            string transfer2 = SharedLocalizer.GetLocalizedHtmlString("Proceed");
            ViewBag.Proceed = transfer2;
            string transfer3 = SharedLocalizer.GetLocalizedHtmlString("Cancel");
            ViewBag.Cancel = transfer3;
            string transfer4 = SharedLocalizer.GetLocalizedHtmlString("Close");
            ViewBag.Close = transfer4;
            string transfer5 = SharedLocalizer.GetLocalizedHtmlString("Please_Select_Transfer_In_Out");
            ViewBag.Please_Select_Transfer_In_Out = transfer5;
            string transfer6 = SharedLocalizer.GetLocalizedHtmlString("Please_Enter_Valid_Number");
            ViewBag.Please_Enter_Valid_Number = transfer6;
            string transfer7 = SharedLocalizer.GetLocalizedHtmlString("Confirm_Transfer");
            ViewBag.Confirm_Transfer = transfer7;
            string transfer8 = SharedLocalizer.GetLocalizedHtmlString("Are_you_sure");
            ViewBag.Are_you_sure = transfer8;
            string transfer9 = SharedLocalizer.GetLocalizedHtmlString("Yes_Transfer");
            ViewBag.Yes_Transfer = transfer9;
            string transfer10 = SharedLocalizer.GetLocalizedHtmlString("MemberUpdate_Success_Agent");
            ViewBag.Balance_transfer_successfully = transfer10;
            string transfer11 = SharedLocalizer.GetLocalizedHtmlString("Error_Occur");
            ViewBag.Error_Occur = transfer11;
            string transfer12 = SharedLocalizer.GetLocalizedHtmlString("TransferIn");
            ViewBag.TransferIn = transfer12;
            string transfer13 = SharedLocalizer.GetLocalizedHtmlString("TransferOut");
            ViewBag.TransferOut = transfer13;
            string transfer14 = SharedLocalizer.GetLocalizedHtmlString("Error");
            ViewBag.Error = transfer14;
            string transfer15 = SharedLocalizer.GetLocalizedHtmlString("Success");
            ViewBag.Success = transfer15;
            string transfer16 = SharedLocalizer.GetLocalizedHtmlString("From");
            ViewBag.From = transfer16;
            string transfer17 = SharedLocalizer.GetLocalizedHtmlString("To");
            ViewBag.To = transfer17;
            string transfer18 = SharedLocalizer.GetLocalizedHtmlString("Add_Agent");
            ViewBag.Add_Agent = transfer18;
            string transfer19 = SharedLocalizer.GetLocalizedHtmlString("Update");
            ViewBag.Update = transfer19;
            string transfer20 = SharedLocalizer.GetLocalizedHtmlString("Agent");
            ViewBag.Agent = transfer20;
            model.BaseCurrencyName = BaseCurrencyname;
            model.gameVendorModel = repoGame.GetVendorName();
            model.gameCategoryModel = repoGameCategory.GetAllName();
            model.memberModel = repousername.GetUsernameByParent(base.PROFILE.MemberId);
            decimal Agent_PT2 = repoMemberRank.GetAgentPT(currentUserId);
            ViewBag.AgentPT = Agent_PT2;

            long userId2 = base.PROFILE.MemberId;
            ViewBag.CurrentUserId = userId2;

            return View(model); // send model to view
        }

        // public IActionResult Index()
        // {
        //     base.Init();
        //     var repoMemberRank = new RepoMemberRank();
        //     var repoReferralSetting = new RepoReferralSetting();
        //     var memberModel = new MemberModel();
        //     memberModel.memberrankModel = repoMemberRank.GetMemberRank();
        //     memberModel.referralsettingModel = repoReferralSetting.GetReferralSetting();
        //     string localizedText1 = SharedLocalizer.GetLocalizedHtmlString("vue_text1");
        //     ViewBag.LocalizedText1 = localizedText1;
        //     string localizedText2 = SharedLocalizer.GetLocalizedHtmlString("vue_text2");
        //     ViewBag.LocalizedText2 = localizedText2;
        //     long id = base.PROFILE.MemberId;
        //     ViewBag.MemberParentId = id;
        //     ViewBag.CurrentUsername = base.PROFILE.Username;
        //     memberModel.Agent_PT = repoMemberRank.GetAgentPT(id);
        //     ViewBag.AgentPT = memberModel.Agent_PT;
        //     string transfer1 = SharedLocalizer.GetLocalizedHtmlString("Transfer_Balance");
        //     ViewBag.Transfer_Balance = transfer1;
        //     string transfer2 = SharedLocalizer.GetLocalizedHtmlString("Proceed");
        //     ViewBag.Proceed = transfer2;
        //     string transfer3 = SharedLocalizer.GetLocalizedHtmlString("Cancel");
        //     ViewBag.Cancel = transfer3;
        //     string transfer4 = SharedLocalizer.GetLocalizedHtmlString("Close");
        //     ViewBag.Close = transfer4;
        //     string transfer5 = SharedLocalizer.GetLocalizedHtmlString("Please_Select_Transfer_In_Out");
        //     ViewBag.Please_Select_Transfer_In_Out = transfer5;
        //     string transfer6 = SharedLocalizer.GetLocalizedHtmlString("Please_Enter_Valid_Number");
        //     ViewBag.Please_Enter_Valid_Number = transfer6;
        //     string transfer7 = SharedLocalizer.GetLocalizedHtmlString("Confirm_Transfer");
        //     ViewBag.Confirm_Transfer = transfer7;
        //     string transfer8 = SharedLocalizer.GetLocalizedHtmlString("Are_you_sure");
        //     ViewBag.Are_you_sure = transfer8;
        //     string transfer9 = SharedLocalizer.GetLocalizedHtmlString("Yes_Transfer");
        //     ViewBag.Yes_Transfer = transfer9;
        //     string transfer10 = SharedLocalizer.GetLocalizedHtmlString("MemberUpdate_Success_Agent");
        //     ViewBag.Balance_transfer_successfully = transfer10;
        //     string transfer11 = SharedLocalizer.GetLocalizedHtmlString("Error_Occur");
        //     ViewBag.Error_Occur = transfer11;
        //     string transfer12 = SharedLocalizer.GetLocalizedHtmlString("TransferIn");
        //     ViewBag.TransferIn = transfer12;
        //     string transfer13 = SharedLocalizer.GetLocalizedHtmlString("TransferOut");
        //     ViewBag.TransferOut = transfer13;
        //     string transfer14 = SharedLocalizer.GetLocalizedHtmlString("Error");
        //     ViewBag.Error = transfer14;
        //     string transfer15 = SharedLocalizer.GetLocalizedHtmlString("Success");
        //     ViewBag.Success = transfer15;
        //     string transfer16 = SharedLocalizer.GetLocalizedHtmlString("From");
        //     ViewBag.From = transfer16;
        //     string transfer17 = SharedLocalizer.GetLocalizedHtmlString("To");
        //     ViewBag.To = transfer17;
        //     string transfer18 = SharedLocalizer.GetLocalizedHtmlString("Add_Agent");
        //     ViewBag.Add_Agent = transfer18;
        //     string transfer19 = SharedLocalizer.GetLocalizedHtmlString("Update");
        //     ViewBag.Update = transfer19;
        //     string transfer20 = SharedLocalizer.GetLocalizedHtmlString("Agent");
        //     ViewBag.Agent = transfer20;
        //     ViewBag.CurrentUserId = base.PROFILE.MemberId;
            
        //     return View(memberModel);
        // }

        // [HttpGet]
        // public IActionResult Edit(long id)
        // {
        //     base.Init();
        //     var repoSetting = new RepoSetting();
        //     var MemberModel = new MemberModel();
        //     var repomember = new RepoMember();
        //     MemberModel = new RepoMember().GetMember(id);
        //     if (MemberModel == null)
        //     {
        //         return RedirectToAction("Index", "Home");
        //     }
        //     MemberModel.settingModel = repoSetting.GetMemberSetting();
        //     MemberModel.agentPTMemberModel = repomember.GetSelfAgenPt(base.PROFILE.MemberId);
        //     MemberModel.riskTagModel = repoSetting.GetAllRiskTag();
        //     MemberModel.memberRankListModel = repomember.GetAllMemberRankList();
        //     MemberModel.referralRankListModel = repomember.GetAllReferralRankList();
        //     return View(MemberModel);
        // }
        
        // [HttpPost]
        // public IActionResult Edit([FromForm] MemberModel member)
        // {
        //     base.Init();
        //     MemberModel membermodel = new MemberModel();
        //     var Repo = new RepoMember();
        //     var repoSetting = new RepoSetting();
        //     string error = string.Empty;

        //     if (member.Action == "ActionChangePassword")
        //     {
        //         long ID = Repo.UpdateMemberPassword(member.MemberId, member.LoginPassword, base.PROFILE.ID);
        //         if (ID != Config.Define.Database.ERROR_ID)
        //         {
        //             base.AlertSuccess(@SharedLocalizer.GetLocalizedHtmlString("db_Update_Success"));
        //             return RedirectToAction("Edit", "Member");
        //         }
        //         base.AlertError(@SharedLocalizer.GetLocalizedHtmlString(Repo.GetErrorMessage));
        //         return RedirectToAction("Edit", "Member");
        //     }
           
        //     if (DoValidateEdit(ref error, member))
        //     {
        //         if (DoSaveEdit(ref error, member))
        //         {
        //             base.AlertSuccess(@SharedLocalizer.GetLocalizedHtmlString("db_Update_Success"));
        //             return RedirectToAction("Edit", new { id = member.MemberId });
        //         }
        //         else
        //         {
        //             String Message = error;
        //             base.AlertError(Message);
        //             membermodel.MemberId = member.MemberId;
        //             membermodel.LoginUsername = member.LoginUsername;
        //             membermodel.FullName = member.FullName;
        //             membermodel.WinLimit = member.WinLimit;
        //             membermodel.Commission = member.Commission;
        //             membermodel.Status = member.Status;
        //             membermodel.CreditLimit = member.CreditLimit;
        //             membermodel.RiskTag = member.RiskTag;
        //             membermodel.agentPTMemberModel = Repo.GetSelfAgenPt(base.PROFILE.MemberId);
        //             membermodel.riskTagModel = repoSetting.GetAllRiskTag();
        //             membermodel.memberRankListModel = Repo.GetAllMemberRankList();
        //             membermodel.referralRankListModel = Repo.GetAllReferralRankList();

        //             return View(membermodel);
        //         }
        //     }
        //     else
        //     {
        //         String Message = error;
        //         base.AlertError(Message);
        //         membermodel.MemberId = member.MemberId;
        //         membermodel.LoginUsername = member.LoginUsername;
        //         membermodel.FullName = member.FullName;
        //         membermodel.WinLimit = member.WinLimit;
        //         membermodel.Commission = member.Commission;
        //         membermodel.Status = member.Status;
        //         membermodel.CreditLimit = member.CreditLimit;
        //         membermodel.RiskTag = member.RiskTag;
        //         membermodel.agentPTMemberModel = Repo.GetSelfAgenPt(base.PROFILE.MemberId);
        //         membermodel.riskTagModel = repoSetting.GetAllRiskTag();
        //         membermodel.memberRankListModel = Repo.GetAllMemberRankList();
        //         membermodel.referralRankListModel = Repo.GetAllReferralRankList();

        //         return View(membermodel);
        //     }
            
        // }

        // private bool DoValidateEdit(ref string error, MemberModel member)
        // {
        //     MemberModel membermodel = new MemberModel();
        //     var Repo = new RepoMember();

        //     decimal winlimit = member.WinLimit;
        //     if (winlimit < 0)
        //     {
        //         error = @SharedLocalizer.GetLocalizedHtmlString("dberror_WinLimit_LessthanZero");
        //         return false;
        //     }
        //     decimal creditlimit = member.CreditLimit;
        //     if (creditlimit < 0)
        //     {
        //         error = @SharedLocalizer.GetLocalizedHtmlString("dberror_CreditLimit_LessthanZero");
        //         return false;
        //     }
        //     decimal commission = member.Commission;
        //     if (commission < 0)
        //     {
        //         error =@SharedLocalizer.GetLocalizedHtmlString("dberror_Commission_LessthanZero");
        //         return false;
        //     }
        //     if (commission > 1)
        //     {
        //         error =@SharedLocalizer.GetLocalizedHtmlString("dberror_Commission_MorethanOne");
        //         return false;
        //     }
        //     string status = member.Status;
        //     if (string.IsNullOrEmpty(status))
        //     {
        //         error =@SharedLocalizer.GetLocalizedHtmlString("dberror_Status_IsNullorEmpty");
        //         return false;
        //     }
        //     return true;
        // }
        // private Boolean DoSaveEdit(ref String error,MemberModel member)
        // {
        //     MemberModel membermodel = new MemberModel();
        //     var Repo = new RepoMember();
        //     member.FullName = (member.FullName ?? "");

        //     long Id = Repo.UpdateMemberDetail(member.MemberId, member.FullName, member.Commission, member.WinLimit, member.CreditLimit, member.RiskTag, member.MemberRank, member.ReferralRank, member.Status, base.PROFILE.ID );
        //     if (Id == Config.Define.Database.ERROR_ID)
        //     {   
        //         error =@SharedLocalizer.GetLocalizedHtmlString(Repo.GetErrorMessage);
        //         return false;
        //     }        

        //     return true;
        // }

        // [HttpGet]
        // public IActionResult Insert()
        // {
        //     base.Init();
        //     var repoSetting = new RepoSetting();
        //     var MemberModel = new MemberModel();
        //     var repomember = new RepoMember();
        //     MemberModel.settingModel = repoSetting.GetMemberSetting();
        //     MemberModel.accTypeModel = repoSetting.GetMemberAccType();
        //     MemberModel._AccType = 1;
        //     MemberModel.agentPTMemberModel = repomember.GetSelfAgenPt(base.PROFILE.MemberId);
        //     MemberModel.riskTagModel = repoSetting.GetAllRiskTag();
        //     MemberModel.memberRankListModel = repomember.GetAllMemberRankList();
        //     MemberModel.referralRankListModel = repomember.GetAllReferralRankList();

        //     return View(MemberModel);
        // }

        // [HttpPost]
        // public IActionResult Insert([FromForm] MemberModel member)
        // {
        //     base.Init();
        //     MemberModel membermodel = new MemberModel();
        //     var Repo = new RepoMember();
        //     var repoSetting = new RepoSetting();
        //     string error = string.Empty;

        //     if (DoValidateInsert(ref error, member))
        //     {
        //         if (DoSaveInsert(ref error, member))
        //         {
        //             base.AlertSuccess(@SharedLocalizer.GetLocalizedHtmlString("db_Insert_Success"));
        //             return RedirectToAction("Index", "Member");
        //         }
        //         else
        //         {
        //             String Message = error;
        //             base.AlertError(Message);
        //             membermodel.settingModel = repoSetting.GetMemberSetting();
        //             membermodel.accTypeModel = repoSetting.GetMemberAccType();
        //             membermodel.LoginUsername = member.LoginUsername;
        //             membermodel.FullName = member.FullName;
        //             membermodel._AccType = member._AccType;
        //             membermodel.WinLimit = member.WinLimit;
        //             membermodel.CreditLimit = member.CreditLimit;
        //             membermodel.Commission = member.Commission;
        //             membermodel.RiskTag = member.RiskTag;
        //             membermodel.agentPTMemberModel = Repo.GetSelfAgenPt(base.PROFILE.MemberId);
        //             membermodel.riskTagModel = repoSetting.GetAllRiskTag();
        //             membermodel.memberRankListModel = Repo.GetAllMemberRankList();
        //             membermodel.referralRankListModel = Repo.GetAllReferralRankList();

        //             return View(membermodel);
        //         }
        //     }
        //     else
        //     {
        //         String Message = error;
        //         base.AlertError(Message);
        //         membermodel.settingModel = repoSetting.GetMemberSetting();
        //         membermodel.accTypeModel = repoSetting.GetMemberAccType();
        //         membermodel.LoginUsername = member.LoginUsername;
        //         membermodel.FullName = member.FullName;
        //         membermodel._AccType = member._AccType;
        //         membermodel.WinLimit = member.WinLimit;
        //         membermodel.CreditLimit = member.CreditLimit;
        //         membermodel.Commission = member.Commission;
        //         membermodel.RiskTag = member.RiskTag;
        //         membermodel.agentPTMemberModel = Repo.GetSelfAgenPt(base.PROFILE.MemberId);
        //         membermodel.riskTagModel = repoSetting.GetAllRiskTag();
        //         membermodel.memberRankListModel = Repo.GetAllMemberRankList();
        //         membermodel.referralRankListModel = Repo.GetAllReferralRankList();

        //         return View(membermodel);
        //     }
            
        // }

        // private bool DoValidateInsert(ref string error, MemberModel member)
        // {
        //     MemberModel membermodel = new MemberModel();
        //     var Repo = new RepoMember();

        //     string username = member.LoginUsername;
        //     if (string.IsNullOrEmpty(username))
        //     {
        //         error = @SharedLocalizer.GetLocalizedHtmlString("dberror_Username_NullorEmpty");
        //         return false;
        //     }
        //     string password = member.LoginPassword;
        //     if (string.IsNullOrEmpty(password))
        //     {
        //         error =@SharedLocalizer.GetLocalizedHtmlString("dberror_Password_NullorEmpty");
        //         return false;
        //     }
        //     string repassword = member.ReLoginPassword;
        //     if (string.IsNullOrEmpty(repassword))
        //     {
        //         error = @SharedLocalizer.GetLocalizedHtmlString("dberror_ReEnterPassword_NullorEmpty");
        //         return false;
        //     }
        //     if(repassword != password)
        //     {
        //         error =@SharedLocalizer.GetLocalizedHtmlString("dberror_ReEnterPassword_NotSamewith_Password");
        //         return false;
        //     }
        //     decimal winlimit = member.WinLimit;
        //     if (winlimit < 0)
        //     {
        //         error =@SharedLocalizer.GetLocalizedHtmlString("dberror_WinLimit_LessthanZero");
        //         return false;
        //     }
        //     decimal creditLimit = member.CreditLimit;
        //     if (creditLimit < 0)
        //     {
        //         error =@SharedLocalizer.GetLocalizedHtmlString("dberror_CreditLimit_LessthanZero");
        //         return false;
        //     }
        //     decimal commission = member.Commission;
        //     if (commission < 0)
        //     {
        //         error =@SharedLocalizer.GetLocalizedHtmlString("dberror_Commission_LessthanZero");
        //         return false;
        //     }
        //     if (commission > 1)
        //     {
        //         error =@SharedLocalizer.GetLocalizedHtmlString("dberror_Commission_MorethanOne");
        //         return false;
        //     }
        //     return true;
        // }
        // private Boolean DoSaveInsert(ref String error,MemberModel member)
        // {
        //     MemberModel membermodel = new MemberModel();
        //     var Repo = new RepoMember();
        //     member.FullName = (member.FullName ?? "");
        //     member._AccType = 1;
            
        //     long Id = Repo.InsertNewMember(member.LoginUsername, member.LoginPassword, member.FullName, member._AccType,member.RiskTag, member.WinLimit, member.CreditLimit, member.Commission, member.CreditLimit, member.MemberRank, member.ReferralRank, base.PROFILE.ID);
        //     if (Id == Config.Define.Database.ERROR_ID)
        //     {   
        //         error =@SharedLocalizer.GetLocalizedHtmlString(Repo.GetErrorMessage);
        //         return false;
        //     }        

        //     return true;
        // }

        public IActionResult GetGameCategories()
        {
            base.Init();
            long userid = base.PROFILE.MemberId;
            var repo = new RepoGameCategory();
            var GameCategoryModel = repo.GetAllName2();
            return Ok(GameCategoryModel);
        }

        [HttpPost]
        public IActionResult UpdateAgent([FromBody] AgentPTModel model)
        {
            base.Init();
            var repo = new RepoMember();
            try
            {
                long resultId = repo.UpdateMemberToAgent(model.MemberId, model.AdjustmentValue, base.PROFILE.ID);

                if (resultId != Config.Define.Database.ERROR_ID)
                {
                    return Json(new { success = true, message = SharedLocalizer.GetLocalizedHtmlString("db_Update_Success").Value });
                    
                }
                else
                {
                    return Json(new { success = false, message = @SharedLocalizer.GetLocalizedHtmlString("db_Failed_Update").Value });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public class AgentPTModel
        {
            public long MemberId { get; set; }
            public decimal AdjustmentValue { get; set; }
        }

        
    }
}












// string accmode = member._AccMode;
                // if (string.IsNullOrEmpty(accmode))
                // {
                //     //base.AlertError("Account Mode is null or empty. Please select a Account Mode .");
                //     base.AlertError(@SharedLocalizer.GetLocalizedHtmlString("dberror_AccMode_NullorEmpty"));
                //     return RedirectToAction("Edit", new { id = member.MemberId });
                // }

                // int creditlimit = member.CreditLimit;
                // if(creditlimit<0)
                // {
                //     //base.AlertError("Invalid Credit Limit number, value must greater than 0.");
                //     base.AlertError(@SharedLocalizer.GetLocalizedHtmlString("dberror_CreditLimit_lessthan0"));
                //     return RedirectToAction("Edit", new { id = member.MemberId });
                // }
            
                // if (member.DateOfBirth == new DateTime(0001, 1, 1, 0, 0, 0))
                // {
                //     member.DateOfBirth = new DateTime(1753, 1, 1, 12, 0, 0);
                // }
// bool isEnableReferral = member.IsEnableReferralI == "1";
                // bool parsedIsEnableReferral;
                // if (bool.TryParse(member.IsEnableReferralI, out parsedIsEnableReferral))
                // {
                //     isEnableReferral = parsedIsEnableReferral;
                // }
                // member.IsEnableReferral = isEnableReferral;

                // bool isEnableAPI = member.IsEnableAPII == "1";
                // bool parsedIsEnableAPI;
                // if (bool.TryParse(member.IsEnableAPII, out parsedIsEnableAPI))
                // {
                //     isEnableAPI = parsedIsEnableAPI;
                // }
                // member.IsEnableAPI = isEnableAPI;