using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class MemberRankModel
    {
        public string MemberRank { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
        public decimal LoyaltyPointRate { get; set; }
        public decimal Req_SelfDepositAmt { get; set; }
        public decimal Req_DownlineDepositAmt { get; set; }
        public decimal Req_ReferralDepositAmt { get; set; }
        public decimal Main_PeriodDurationDay { get; set; }
        public decimal Main_AccumulateDepositAmt { get; set; }
        public decimal Main_AccumulateTurnoverAmt { get; set; }
        public decimal Limit_DailyWithdrawCnt { get; set; }
        public decimal Limit_DailyWithdrawAmt { get; set; }
        public decimal Limit_RescueBonusAmt { get; set; }
        public decimal Limit_BirthdayBonusAmt { get; set; }
        public int Priority { get; set; }
        public bool IsPermanent { get; set; }
        public string IsPermanentI { get; set; }
        public bool IsActive { get; set; }
        public string IsActiveI { get; set; }
        public int LogBy { get; set; } = 1;
        public List<MemberRankModel> memberrankModel { get; set; }
        public List<MemberRankRebateModel> memberrankrebateModel { get; set; }
        public int ProductId { get; set; }
        public int[] MProductId { get; set; }
        public int[] MGCategoryId { get; set; }
        public decimal[] rate { get; set; }
        public string BaseCurrencyName { get; set; }
        public int GCategoryId { get; set; }
        public string GCategoryName { get; set; }
        public string DesGCategoryDescrcr { get; set; }
        public int GCategoryPriority { get; set; }
        public string DisplayModeDescr { get; set; }
    }

    public class MemberRankListModel
    {
        public string MemberRank { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
        public decimal Req_SelfDepositAmt { get; set; }
        public decimal Req_ReferralDepositAmt { get; set; }
        public decimal Req_DownlineDepositAmt { get; set; }
        public decimal Rate { get; set; }
        public int Priority { get; set; }
        public bool IsActive { get; set; }
        public int LogBy { get; set; } = 1;
        public int ProductId { get; set; }
    }
    
    public class ReferralRankListModel
    {
        public string ReferralRank { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
        public decimal Req_ReferralCnt { get; set; }
        public decimal Req_DownlineCnt { get; set; }
        public decimal Req_ActiveAccountOnly { get; set; }
        public decimal Rate { get; set; }
        public int Priority { get; set; }
        public bool IsActive { get; set; }
        public int ProductId { get; set; }
    }
}