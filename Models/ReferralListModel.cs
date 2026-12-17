using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Identity.Client;

namespace netcore6Project.Models
{
    public class ReferralListModel
    {
        public long MemberId { get; set; }
        public long MemberId_Parent { get; set; }
        public string LoginUsername { get; set; }
        public string DirectUpline { get; set; }
        public string OwnDirectUpline { get; set; }
        public string ReferralCode { get; set; }
        public string ReferralRank { get; set; }
        public string ReferralRankName { get; set; }
        public string MemberRank { get; set; }
        public string MemberRankName { get; set; }
        public int LV1ReferralRank { get; set; }
        public int LV2ReferralRank { get; set; }
        public int LV3ReferralRank { get; set; }
        public string Level1Deposit { get; set; }
        public string RebateRate { get; set; }
        public DateTime DateRegister { get; set; }
        public DateTime DateLastLogin { get; set; }
        public List <ReferralSettingModel> referralSettingModel { get; set; }
        public List <MemberRankModel> memberRankModel { get; set; }
        public List <ReferralListModel> referralListModel { get; set; }
        public int RegisterPeople { get; set; }
        public int DepositPeople { get; set; }
        public int WithdrawPeople { get; set; }
        public decimal DepositAmount { get; set; }
        public decimal WithdrawAmount { get; set; }
        public decimal Bonus { get; set; }
        public decimal Rebate { get; set; }
        public decimal GameWinning { get; set; }
        public decimal GameBetting { get; set; }
        public decimal GameProfitAndLoss { get; set; }
        public string BaseCurrencyName { get; set; }
      
    }
}