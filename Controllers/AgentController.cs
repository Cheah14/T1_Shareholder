// using Microsoft.AspNetCore.Mvc;
// using netcore6Project.Models;
// using netcore6Project.Repo;
// using netcore6Project.Resources;
// using netcore6Project.Filters;
// using System.Data;
// using netcore6Project.HelperClass;

// namespace netcore6Project.Controllers
// {
//     [RoutePermissionFilter]
//     public class AgentController : BaseController
//     {
//         private readonly LocService SharedLocalizer;

//         public AgentController(LocService localizer)
//         {
//             SharedLocalizer = localizer;
//         }

//         public IActionResult Index([FromQuery(Name = "memberId")] string memberId, int acctype)
//         {
//             base.Init();
//             var repoMemberRank = new RepoMemberRank();
//             var repoReferralSetting = new RepoReferralSetting();
//             var repoAgent = new RepoAgent();
//             var memberModel = new MemberModel();
//             HttpContext.Session.Remove("SearchListing");
//             if (Int32.TryParse(memberId, out Int32 ownid))
//             {
//                 if(ownid == 9)
//                 {
//                     memberId = "";
//                 }
//             }
//             if (memberId != null && memberId.Length > 0)
//             {
//                 DataTable userTbl = new RepoAgent().AccountHierarchyParent(Int64.Parse(memberId), base.PROFILE.ID);

//                 if (userTbl != null && userTbl.Rows.Count > 0)
//                 {
//                     var userList = new List<SearchListModel>();
//                     for(int i = userTbl.Rows.Count-1; i >= 0; i--)
//                     {
//                         userList.Add(new SearchListModel(){ 
//                           FullName = userTbl.Rows[i]["LoginUsername"].ToString(),
//                           MemberId = Int32.Parse(userTbl.Rows[i]["MemberId"].ToString()),
//                           _AccType = Int32.Parse(userTbl.Rows[i]["_AccType"].ToString()),
//                         });
//                     }
//                     HttpContext.Session.SetSession("SearchListing", userList);
//                 }
//                 ViewBag.MemberParentId = memberId;
//             }
//             else{

//                 ViewBag.MemberParentId = base.PROFILE.MemberId;
//             }
//             memberModel.memberrankModel = repoMemberRank.GetMemberRank();
//             memberModel.referralsettingModel = repoReferralSetting.GetReferralSetting();
//             memberModel.accTypeModel = repoAgent.GetAgentType().ToList();
//             string localizedText1 = SharedLocalizer.GetLocalizedHtmlString("vue_text1");
//             ViewBag.LocalizedText1 = localizedText1;
//             string localizedText2 = SharedLocalizer.GetLocalizedHtmlString("vue_text2");
//             ViewBag.LocalizedText2 = localizedText2;

//             string transfer1 = SharedLocalizer.GetLocalizedHtmlString("Transfer_Balance");
//             ViewBag.Transfer_Balance = transfer1;
//             string transfer2 = SharedLocalizer.GetLocalizedHtmlString("Proceed");
//             ViewBag.Proceed = transfer2;
//             string transfer3 = SharedLocalizer.GetLocalizedHtmlString("Cancel");
//             ViewBag.Cancel = transfer3;
//             string transfer4 = SharedLocalizer.GetLocalizedHtmlString("Close");
//             ViewBag.Close = transfer4;
//             string transfer5 = SharedLocalizer.GetLocalizedHtmlString("Please_Select_Transfer_In_Out");
//             ViewBag.Please_Select_Transfer_In_Out = transfer5;
//             string transfer6 = SharedLocalizer.GetLocalizedHtmlString("Please_Enter_Valid_Number");
//             ViewBag.Please_Enter_Valid_Number = transfer6;
//             string transfer7 = SharedLocalizer.GetLocalizedHtmlString("Confirm_Transfer");
//             ViewBag.Confirm_Transfer = transfer7;
//             string transfer8 = SharedLocalizer.GetLocalizedHtmlString("Are_you_sure");
//             ViewBag.Are_you_sure = transfer8;
//             string transfer9 = SharedLocalizer.GetLocalizedHtmlString("Yes_Transfer");
//             ViewBag.Yes_Transfer = transfer9;
//             string transfer10 = SharedLocalizer.GetLocalizedHtmlString("Balance_transfer_successfully");
//             ViewBag.Balance_transfer_successfully = transfer10;
//             string transfer11 = SharedLocalizer.GetLocalizedHtmlString("Error_Occur");
//             ViewBag.Error_Occur = transfer11;
//             string transfer12 = SharedLocalizer.GetLocalizedHtmlString("TransferIn");
//             ViewBag.TransferIn = transfer12;
//             string transfer13 = SharedLocalizer.GetLocalizedHtmlString("TransferOut");
//             ViewBag.TransferOut = transfer13;
//             string transfer14 = SharedLocalizer.GetLocalizedHtmlString("Error");
//             ViewBag.Error = transfer14;
//             string transfer15 = SharedLocalizer.GetLocalizedHtmlString("Success");
//             ViewBag.Success = transfer15;
//             string transfer16 = SharedLocalizer.GetLocalizedHtmlString("From");
//             ViewBag.From = transfer16;
//             string transfer17 = SharedLocalizer.GetLocalizedHtmlString("To");
//             ViewBag.To = transfer17;

//             ViewBag.username = base.PROFILE.Username;
//             ViewBag.CurrentUsername = base.PROFILE.Username;
//             ViewBag.CurrentUserId = base.PROFILE.MemberId;

//             return View(memberModel);
//         }

//         [HttpGet]
//         public IActionResult Insert()
//         {
//             base.Init();
//             var repoSetting = new RepoSetting();
//             var MemberModel = new MemberModel();
//             var repomember = new RepoMember();
//             var repogame = new RepoGameCategory();
            
//             MemberModel.accTypeModel = new RepoAgent().GetAgentType().ToList();
//             MemberModel.settingModel = repoSetting.GetMemberSetting();
//             //MemberModel.agentPTMemberModel = repomember.GetSelfAgenPt(base.PROFILE.MemberId);
//             MemberModel._AccType = MapDownlineAccType(PROFILE.AccType);
//             MemberModel.agentPTMemberModel2 = repomember.GetSelfAgenPt2(base.PROFILE.MemberId);
//             MemberModel.gameCategoryModel = repogame.GetAllName2();
            
//             return View(MemberModel);
//         }

//         [HttpPost]
//         public IActionResult Insert([FromForm] MemberModel member)
//         {
//             base.Init();
//             MemberModel membermodel = new MemberModel();
//             var Repo = new RepoMember();
//             var repoSetting = new RepoSetting();
//             var repomember = new RepoMember();
//             var repogame = new RepoGameCategory();
//             string error = string.Empty;
//             member._AccType = MapDownlineAccType(base.PROFILE.AccType);

//             if (DoValidateInsert(ref error, member))
//             {
//                 if (DoSaveInsert(ref error, member))
//                 {
//                     base.AlertSuccess(@SharedLocalizer.GetLocalizedHtmlString("db_Insert_Success"));
//                     return RedirectToAction("Index", "Agent");
//                 }
//                 else
//                 {
//                     String Message = error;
//                     base.AlertError(Message);
//                     membermodel.settingModel = repoSetting.GetMemberSetting();
//                     membermodel.accTypeModel = repoSetting.GetMemberAccType();
//                     membermodel.LoginUsername = member.LoginUsername;
//                     membermodel.FullName = member.FullName;
//                     membermodel._AccType = member._AccType;
//                     //membermodel.Agent_PT = member.Agent_PT;
//                     membermodel.Commission = member.Commission;
//                     membermodel.CreditLimit = member.CreditLimit;
//                     membermodel.Agent_PT = member.Agent_PT/100;
//                     //membermodel.agentPTMemberModel = repomember.GetSelfAgenPt(base.PROFILE.MemberId);
//                     membermodel.agentPTMemberModel2 = repomember.GetSelfAgenPt2(base.PROFILE.MemberId);
//                     membermodel.gameCategoryModel = repogame.GetAllName2();

//                     return View(membermodel);
//                 }
//             }
//             else
//             {
//                 String Message = error;
//                 base.AlertError(Message);
//                 membermodel.settingModel = repoSetting.GetMemberSetting();
//                 membermodel.accTypeModel = repoSetting.GetMemberAccType();
//                 membermodel.LoginUsername = member.LoginUsername;
//                 membermodel.FullName = member.FullName;
//                 membermodel._AccType = member._AccType;
//                 membermodel.CreditLimit = member.CreditLimit;
//                 //membermodel.Agent_PT = member.Agent_PT;
//                 membermodel.Commission = member.Commission;
//                 membermodel.Agent_PT = member.Agent_PT/100;
//                 //membermodel.agentPTMemberModel = repomember.GetSelfAgenPt(base.PROFILE.MemberId);
//                 membermodel.agentPTMemberModel2 = repomember.GetSelfAgenPt2(base.PROFILE.MemberId);
//                 membermodel.gameCategoryModel = repogame.GetAllName2();

//                 return View(membermodel);
//             }
//         }

//         private bool DoValidateInsert(ref string error, MemberModel member)
//         {
//             MemberModel membermodel = new MemberModel();
//             var Repo = new RepoMember();

//             string username = member.LoginUsername;
//             if (string.IsNullOrEmpty(username))
//             {
//                 error = SharedLocalizer.GetLocalizedHtmlString("dberror_Username_NullorEmpty");
//                 return false;
//             }
//             string password = member.LoginPassword;
//             if (string.IsNullOrEmpty(password))
//             {
//                 error = SharedLocalizer.GetLocalizedHtmlString("dberror_Password_NullorEmpty");
//                 return false;
//             }
//             string repassword = member.ReLoginPassword;
//             if (string.IsNullOrEmpty(repassword))
//             {
//                 error = SharedLocalizer.GetLocalizedHtmlString("dberror_ReEnterPassword_NullorEmpty");
//                 return false;
//             }
//             if(repassword != password)
//             {
//                 error = SharedLocalizer.GetLocalizedHtmlString("dberror_ReEnterPassword_NotSamewith_Password");
//                 return false;
//             }
//             string fullname = member.FullName;
//             if (string.IsNullOrEmpty(fullname))
//             {
//                 error = SharedLocalizer.GetLocalizedHtmlString("dberror_Fullname_NullorEmpty");
//                 return false;
//             }
//             decimal creditLimit = member.CreditLimit;
//             if (creditLimit < 0)
//             {
//                 error = SharedLocalizer.GetLocalizedHtmlString("dberror_CreditLimit_LessthanZero");
//                 return false;
//             }
//             decimal agentpt = (member.Agent_PT/100);
//             if (agentpt < 0)
//             {
//                 error = SharedLocalizer.GetLocalizedHtmlString("dberror_AgentPt_LessthanZero");
//                 return false;
//             }
//             if (agentpt > 1)
//             {
//                 error = SharedLocalizer.GetLocalizedHtmlString("dberror_AgentPt_MorethanOne");
//                 return false;
//             }
//             decimal commission = member.Commission;
//             if (commission < 0)
//             {
//                 error = SharedLocalizer.GetLocalizedHtmlString("dberror_Commission_LessthanZero");
//                 return false;
//             }
//             if (commission > 1)
//             {
//                 error = SharedLocalizer.GetLocalizedHtmlString("dberror_Commission_MorethanOne");
//                 return false;
//             }
//             return true;
//         }
//         private Boolean DoSaveInsert(ref String error, MemberModel member)
//         {
//             MemberModel membermodel = new MemberModel();
//             var Repo = new RepoMember();
//             member.FullName = (member.FullName ?? "");
//             member.Agent_PT = (member.Agent_PT/100);

//             long Id = Repo.InsertNewAgent(member.LoginUsername, member.LoginPassword, member.FullName, member._AccType, member.CreditLimit, member.Agent_PT, member.Commission, base.PROFILE.ID);
//             if (Id == Config.Define.Database.ERROR_ID)
//             {   
//                 error =@SharedLocalizer.GetLocalizedHtmlString(Repo.GetErrorMessage);
//                 return false;
//             }        

//             return true;
//         }

//         [HttpGet]
//         public IActionResult Edit(long id)
//         {
//             base.Init();
//             var repoSetting = new RepoSetting();
//             var MemberModel = new MemberModel();
//             var repomember = new RepoMember();
//             var repogame = new RepoGameCategory();
//             MemberModel = new RepoAgent().GetAgent(id);
//             if (MemberModel == null)
//             {
//                 base.AlertError(SharedLocalizer.GetLocalizedHtmlString("No_Record"));
//                 return RedirectToAction("Index");
//             }
//             MemberModel.accTypeModel = new RepoAgent().GetAgentType().ToList();
//             MemberModel.settingModel = repoSetting.GetMemberSetting();
//             //MemberModel.agentPTMemberModel = repomember.GetSelfAgenPt(base.PROFILE.MemberId);
//             MemberModel.agentPTMemberModel2 = repomember.GetSelfAgenPt2(base.PROFILE.MemberId);
//             MemberModel.gameCategoryModel = repogame.GetAllName2();
            
//             return View(MemberModel);
//         }

//         [HttpPost]
//         public IActionResult Edit([FromForm] MemberModel member)
//         {
//             base.Init();
//             MemberModel membermodel = new MemberModel();
//             var Repo = new RepoMember();
//             var repoSetting = new RepoSetting();
//             var repomember = new RepoMember();
//             var repogame = new RepoGameCategory();
//             string error = string.Empty;

//             if (member.Action == "ActionChangePassword")
//             {
//                 long ID = Repo.UpdateMemberPassword(member.MemberId, member.LoginPassword, base.PROFILE.ID);
//                 if (ID != Config.Define.Database.ERROR_ID)
//                 {
//                     base.AlertSuccess(@SharedLocalizer.GetLocalizedHtmlString("db_Update_Success"));
//                     return RedirectToAction("Edit", "Agent");
//                 }
//                 base.AlertError(@SharedLocalizer.GetLocalizedHtmlString(Repo.GetErrorMessage));
//                 return RedirectToAction("Edit", "Agent");
//             }
           
//             if (DoValidateEdit(ref error, member))
//             {
//                 if (DoSaveEdit(ref error, member))
//                 {
//                     base.AlertSuccess(@SharedLocalizer.GetLocalizedHtmlString("db_Update_Success"));
//                     return RedirectToAction("Edit", new { id = member.MemberId });
//                 }
//                 else
//                 {
//                     String Message = error;
//                     base.AlertError(Message);
//                     membermodel.MemberId = member.MemberId;
//                     membermodel.LoginUsername = member.LoginUsername;
//                     membermodel.FullName = member.FullName;
//                     membermodel.CreditLimit = member.CreditLimit;
//                     membermodel.Commission = member.Commission;
//                     membermodel.Agent_PT = member.Agent_PT;
//                     membermodel.Status = member.Status;
//                     membermodel.accTypeModel = new RepoAgent().GetAgentType().ToList();
//                     membermodel.settingModel = repoSetting.GetMemberSetting();
//                     //membermodel.agentPTMemberModel = repomember.GetSelfAgenPt(base.PROFILE.MemberId);
//                     membermodel.agentPTMemberModel2 = repomember.GetSelfAgenPt2(base.PROFILE.MemberId);
//                     membermodel.gameCategoryModel = repogame.GetAllName2();

//                     return View(membermodel);
//                 }
//             }
//             else
//             {
//                 String Message = error;
//                 base.AlertError(Message);
//                 membermodel.MemberId = member.MemberId;
//                 membermodel.LoginUsername = member.LoginUsername;
//                 membermodel.FullName = member.FullName;
//                 membermodel.CreditLimit = member.CreditLimit;
//                 membermodel.Commission = member.Commission;
//                 membermodel.Agent_PT = member.Agent_PT;
//                 membermodel.Status = member.Status;
//                 membermodel.accTypeModel = new RepoAgent().GetAgentType().ToList();
//                 membermodel.settingModel = repoSetting.GetMemberSetting();
//                 //membermodel.agentPTMemberModel = repomember.GetSelfAgenPt(base.PROFILE.MemberId);
//                 membermodel.agentPTMemberModel2 = repomember.GetSelfAgenPt2(base.PROFILE.MemberId);
//                 membermodel.gameCategoryModel = repogame.GetAllName2();

//                 return View(membermodel);
//             }
            
//         }

//         private bool DoValidateEdit(ref string error, MemberModel member)
//         {
//             MemberModel membermodel = new MemberModel();
//             var Repo = new RepoMember();

//             decimal creditLimit = member.CreditLimit;
//             if (creditLimit < 0)
//             {
//                 error = SharedLocalizer.GetLocalizedHtmlString("dberror_CreditLimit_LessthanZero");
//                 return false;
//             }
//             decimal commission = member.Commission;
//             if (commission < 0)
//             {
//                 error =@SharedLocalizer.GetLocalizedHtmlString("dberror_Commission_LessthanZero");
//                 return false;
//             }
//             if (commission > 1)
//             {
//                 error =@SharedLocalizer.GetLocalizedHtmlString("dberror_Commission_MorethanOne");
//                 return false;
//             }
//             string status = member.Status;
//             if (string.IsNullOrEmpty(status))
//             {
//                 error =@SharedLocalizer.GetLocalizedHtmlString("dberror_Status_IsNullorEmpty");
//                 return false;
//             }
//             return true;
//         }
//         private Boolean DoSaveEdit(ref String error,MemberModel member)
//         {
//             MemberModel membermodel = new MemberModel();
//             var Repo = new RepoMember();
//             member.FullName = (member.FullName ?? "");
//             member.Agent_PT = (member.Agent_PT/100);

//             long Id = Repo.UpdateAgentDetail(member.MemberId, member.FullName, member.Commission, member.CreditLimit, member.Agent_PT, member.Status, base.PROFILE.ID );
//             if (Id == Config.Define.Database.ERROR_ID)
//             {   
//                 error =@SharedLocalizer.GetLocalizedHtmlString(Repo.GetErrorMessage);
//                 return false;
//             }        

//             return true;
//         }

//         public static int MapDownlineAccType(int acc_type)
//         {
//             int DownlineAccType = acc_type switch
//             {
//                 9 => 4,
//                 4 => 3,
//                 3 => 2,
//                 2 => 2,
//                 _ => 0 // Default case if no match
//             };
            
//             return DownlineAccType;
//         }
//     }
// }