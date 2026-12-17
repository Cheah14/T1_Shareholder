using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class GlobalReportModel
    {
        public int HistoryRegisterMember { get; set; }
        public int HistoryRealNameMember { get; set; }
        public int RegisterMember { get; set; }
        public int RealNameMember { get; set; }
        public decimal GameWinning { get; set; }
        public decimal GameBetting { get; set; }
        public decimal GameProfitAndLoss { get; set; }
        public decimal GamePLRate { get; set; }
        public decimal CryptoDeposit { get; set; }
        public decimal CryptoWithdraw { get; set; }
        public decimal CryptoWithdrawFee { get; set; }
        public int CryptoDepositPeople { get; set; }
        public int CryptoWithdrawPoeple { get; set; }
        public decimal BankDeposit { get; set; }
        public int BankDepositPeople { get; set; }
        public decimal BankWithdraw { get; set; }
        public int BankWithdrawPeople { get; set; }
        public decimal FirstCharge { get; set; }
        public int FirstChargePeople { get; set; }
        public decimal SecondCharge { get; set; }
        public int SecondChargePeople { get; set; }
        public decimal ThirdCharge { get; set; }
        public int ThirdChargePeople { get; set; }
        public decimal ManualIncrease { get; set; }
        public decimal ManualDecrease { get; set; }
        public int ManualIncreasePeople { get; set; }
        public int ManualDecreasePeople { get; set; }
        public decimal ActivityBonus { get; set; }
        public int ActivityBonusPeople { get; set; }
        public decimal Rebate { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int CurrencyId { get; set; }
        public string CurrencyName { get; set; }
        public decimal WalletBalance { get; set; }
        public string ImageUrl { get; set; }
        public string BaseCurrency { get; set; }
        public List<AnnouncementModel> announcementModel { get; set; }
        public List <AnnouncementCNModel> announcementCNModel { get; set; }
        public string BaseCurrencyName { get; set; }
        public string CurrencyDescr { get; set; }
        public decimal BaseCurrencyBalance { get; set; }
        public MemberAnalysisModel memberAnalysisModel { get; set; }
        public OverallSalesByCategoryModel overallSalesByCategoryModel { get; set; }
        public MemberModel memberModel { get; set; }
        public List<MemberPackageModel> memberPackageModel { get; set; }
        public int acctype { get; set; }
        public List<LeaderboardModel> leaderboardModel { get; set; }
        public int AgentCreditDisplay { get; set; }

    }
    public class MemberAnalysisModel
    {
        public int MemberId { get; set; }
        public int TotalAgentCount { get; set; }
        public int TotalMemberCount { get; set; }
        public int TodayAgentCount { get; set; }
        public int TodayMemberCount { get; set; }
    }

    public class OverallSalesByCategoryModel
    {
        public string Member { get; set; }
        public string Category { get; set; }
        public decimal Turnover { get; set; }
        public decimal Profit { get; set; }
        public string [] CategoryAll { get; set; }
        public decimal [] TurnoverAll { get; set; }
        public decimal [] ProfitAll { get; set; }

    }

    public class MemberPackageModel
    {
        public long MemberId { get; set; }
        public int GCategoryId { get; set; }
        public string GameName { get; set; }
        public decimal StakeLimit { get; set; }
        public decimal  Agent_PT { get; set; }
        public decimal Commission { get; set; }

    }
    public class LeaderboardModel
    {
        public long LBatchId { get; set; }
        public int RankSeq { get; set; }
        public string Username { get; set; }
        public decimal Score { get; set; }
        public int  EventId { get; set; }
        public int BatchSeq { get; set; }
        public DateTime PeriodBegin { get; set; }
        public DateTime PeriodEnd { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }
        public string Event { get; set; }


    }
}