using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace netcore6Project.Models
{
    public class MemberModel
    {
        public int MemberId { get; set; }
        public int MemberId_Parent { get; set; }
        public int MemberId_Referral { get; set; }
        public string LoginUsername { get; set; }
        public string LoginPassword { get; set; }
        public string SecurePIN { get; set; }
        public string _AccMode { get; set; }
        public int _AccType { get; set; } = 4;
        public string AccTypeDescr { get; set; }
        public string AccModeDescr { get; set; }
        public string DisplayName { get; set; }
        public string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string MobileNo { get; set; }
        public string EmailAddr { get; set; }
        public string Language { get; set; }
        public string? MemberGroup { get; set; }
        public string? MemberGroupName { get; set; }
        public string? MemberRank { get; set; }
        public string? MemberRankName { get; set; }
        public string ReferralRank { get; set; }
        public string ReferralRankName { get; set; }
        public decimal CreditLimit { get; set; }
        public bool IsEnableLogin { get; set; }
        public bool IsEnableGame { get; set; }
        public bool IsEnableReferral { get; set; }
        public bool IsEnableAPI { get; set; }
        public string IsEnableLoginI { get; set; }
        public string IsEnableGameI { get; set; }
        public string IsEnableReferralI { get; set; }
        public string IsEnableAPII { get; set; }
        public string AdminGroup { get; set; }
        public string AdminRemark { get; set; }
        public string DirectUpline { get; set; }
        public string RecentActiveIP { get; set; }
        public string RegisterIP { get; set; }
        public string RegisterLocation { get; set; }
        public string Status { get; set; }
        public string Action { get; set; } = "";
        public string ReferralCode { get; set; }
        public DateTime DateRegister { get; set; }
        public DateTime DateLastLogin { get; set; }
        public List<LanguageModel> languageModel { get; set; }
        public List<SettingModel> settingModel { get; set; }
        public List<MemberWalletModel> memberwalletModel { get; set; }
        public List<MemberRankModel> memberrankModel { get; set; }
        public List<ReferralSettingModel> referralsettingModel { get; set; }
        public List<MemberBalanceModel> memberbalanceModel { get; set; }
        public long UserId { get; set; }
        public string ReLoginPassword { get; set; }
        public List<SettingModel> accTypeModel { get; set; }
        public decimal WinLimit { get; set; }
        public decimal Agent_PT { get; set; }
        public decimal Commission { get; set; }
        public decimal CreditAmount { get; set; }
        public int DownlineCount { get; set; }
        public List<MemberModel> agentPTMemberModel { get; set; }
        public decimal AdjustBalance { get; set; }
        public int DepositCount { get; set; }
        public decimal DepositAmount { get; set; }
        public int WithdrawCount { get; set; }
        public decimal WithdrawAmount { get; set; }
        public decimal WalletBalance { get; set; }
        public List<RiskTagModel> riskTagModel { get; set; }
        public string RiskTag { get; set; }
        public List<MemberRankListModel> memberRankListModel { get; set; }
        public List<ReferralRankListModel> referralRankListModel { get; set; }
        public int Parent_MemberId { get; set; }
        public string Parent_Username { get; set; }
        public string Parent_EmailAddr { get; set; }
        public string Parent_MobileNo { get; set; }
        public decimal CreditBalance { get; set; }
        public decimal CashBalance { get; set; }
        public decimal VaultBalance { get; set; }
        public decimal PointBalance { get; set; }
        public string InvitationLink { get; set; }
        public List<GameCategoryModel> gameCategoryModel { get; set; }
        public MemberModel agentPTMemberModel2 { get; set; }
        public bool IsEnableTransfer { get; set; }
        public bool IsEnableWithdraw { get; set; }
        public bool IsEnableCampaign { get; set; }

    }

    public class MemberSessionModel
    {
        public int USessionId { get; set; }
        public int MemberId { get; set; }
        public int MemberId_Parent { get; set; }
        public string LoginUsername { get; set; }
        public DateTime Date { get; set; }
        public string SessionCode { get; set; }
        public string ClientIdentifier { get; set; }
        public string RemoteIPAddr { get; set; }
        public string RemoteAgent { get; set; }
        public string RemoteLocation { get; set; }
        public string RemoteCordinate { get; set; }
        public string RemoteTimezone { get; set; }
        public string RemoteISP { get; set; }
        public string Language { get; set; }
        public string Status { get; set; }

    }

    public class RiskTagModel
    {
        public string RiskTag { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
        public bool IsDenySignup { get; set; }
        public bool IsDenySignin { get; set; }
        public bool IsDenyDeposit { get; set; }
        public bool IsDenyWithdraw { get; set; }
        public bool IsDenyTransfer { get; set; }
        public bool IsDenyConvert { get; set; }
        public bool IsDenyGame { get; set; }
        public string ColorHex { get; set; }
        public int Priority { get; set; }
        public bool IsActive { get; set; }
        public int LogBy { get; set; }
        public DateTime LLogDateogBy { get; set; }

    }

    public class AgentModel
    {
        public List<LanguageModel> languageModel { get; set; }
        public List<SettingModel> settingModel { get; set; }
        public List<MemberWalletModel> memberwalletModel { get; set; }
        public List<MemberRankModel> memberrankModel { get; set; }
        public List<ReferralSettingModel> referralsettingModel { get; set; }
        public List<MemberBalanceModel> memberbalanceModel { get; set; }
        public List<SettingModel> accTypeModel { get; set; }
        public decimal Agent_PT2 { get; set; }

        public string SearchLoginUsername { get; set; }
        public string SearchFullName { get; set; }
        public string SearchReferralCode { get; set; }
        public string SearchDirectUpline { get; set; }
        public string SearchStatus { get; set; }
        public string SearchDateFilter { get; set; }
        public string SearchFromDate { get; set; }
        public string SearchToDate { get; set; }
        public List<AgentList2Model> AgentList { get; set; } = new List<AgentList2Model>();

    }

    public class AgentList2Model
    {
        public long MemberId { get; set; }
        public string FullName { get; set; }
        public string LoginUsername { get; set; }
        public double Agent_PT { get; set; }
        public DateTime? DateRegister { get; set; }
        public string _AccType { get; set; }
        public string AccTypeDescr { get; set; }
        public string ReferralCode { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal CreditAvailable { get; set; }
        public decimal Commission { get; set; }
        public decimal CashBalance { get; set; }
        public decimal CreditBalance { get; set; }
        public decimal PointBalance { get; set; }
        public string Parent_Username { get; set; }
        public string Parent_FullName { get; set; }
        public int PlayerCount { get; set; }
        public int DownlineCount { get; set; }
        public DateTime? DateLastLogin { get; set; }
        public string StatusDescr { get; set; }
        public string RecentActiveIP { get; set; }

    }

    public class AgentMemberModel
    {
        public List <MemberReportModel> memberreportmodel { get; set; }
        public string BaseCurrencyName { get; set; }
        public List<GameVendorModel> gameVendorModel { get; set; }
        public List<GameCategoryModel> gameCategoryModel { get; set; }
        public List<MemberModel> memberModel { get; set; }
        public List<GameProviderModel> gameProviderModel { get; set; }

        public string SearchLoginUsername { get; set; }
        public string SearchFullName { get; set; }
        public List<AgentMemberList2Model> AgentMemberList { get; set; } = new List<AgentMemberList2Model>();

    }

    public class AgentMemberList2Model
    {
        public long MemberId { get; set; }
        public string FullName { get; set; }
        public string LoginUsername { get; set; }
        public DateTime? DateRegister { get; set; }
        public string MobileNo { get; set; }
        public string EmailAddr { get; set; }
        public string MemberRankDescr { get; set; }
        public string ReferralRankName { get; set; }
        public string AccTypeDescr { get; set; }
        public string ReferralCode { get; set; }
        public string RiskTagDescr { get; set; }
        public string RiskTagColorHex { get; set; }
        public int? CurrencyId { get; set; }
        public decimal? WinLimit { get; set; }
        public decimal? CreditLimit { get; set; }
        public decimal? Commission { get; set; }
        public decimal? CashBalance { get; set; }
        public decimal? CreditBalance { get; set; }
        public decimal? PointBalance { get; set; }
        public string Parent_Username { get; set; }
        public string Parent_FullName { get; set; }
        public string Parent_MobileNo { get; set; }
        public string Parent_EmailAddr { get; set; }
        public int? TotalDownlines { get; set; }
        public int? PlayerCount { get; set; }
        public DateTime? DateLastLogin { get; set; }
        public string RecentActiveIP { get; set; }
        public string StatusDescr { get; set; }

    }

    
}