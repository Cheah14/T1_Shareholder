using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class CommissionDetailsModel
    {
        public int BCommissionId { get; set; }
        public int MemberId { get; set; }
        public string LoginUsername { get; set; }
        public DateTime DateProcess { get; set; }
        public int CurrencyId { get; set; }
        public string CurrencyName { get; set; }
        public string ReferralRank { get; set; }
        public string ReferralRankName { get; set; }
        public decimal BonusAmount_L1 { get; set; }
        public decimal BonusAmount_L2 { get; set; }
        public decimal BonusAmount_L3 { get; set; }
        public int ProductId { get; set; }
        public int Level { get; set; }
        public decimal WinLoss { get; set; }
        public decimal WinLossCommission { get; set; }
        public string DirectUpline { get; set; }
        public List <ReferralSettingModel> referralSettingModel { get; set; }
        public List <CommissionDetailsModel> commissiondetailsModel { get; set; }
    }

    public class CommissionModel
    {
        public int BCommissionId { get; set; }
        public int MemberId { get; set; }
        public int MemberId_Parent { get; set; }
        public string LoginUsername { get; set; }
        public DateTime DateProcess { get; set; }
        public int CurrencyId { get; set; }
        public string CurrencyName { get; set; }
        public string ReferralRank { get; set; }
        public string ReferralRankName { get; set; }
        public decimal BonusAmount_L1 { get; set; }
        public decimal BonusAmount_L2 { get; set; }
        public decimal BonusAmount_L3 { get; set; }
    }
}