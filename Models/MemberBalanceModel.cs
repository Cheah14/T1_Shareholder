using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class MemberBalanceModel
    {
        public int MemberId { get; set; }
        public string LoginUsername { get; set; }
        public int TotalIncomplete { get; set; }
        public int TotalAvailable { get; set; }
        public int TotalFreeze { get; set; }
        public int USDT { get; set; }
        public int TRX { get; set; }
        public int USD { get; set; }
        public int MYR { get; set; }
        public int BRL { get; set; }
        public decimal TotalBalance { get; set; }
        public decimal TotalAsset { get; set; }
        public decimal TotalAsset2 { get; set; }
        public decimal TotalCashBalance2 { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencyDescr { get; set; }
        public decimal WalletBalance { get; set; }
        public decimal BaseCurrencyBalance { get; set; }
        public List<LanguageModel> languageModel { get; set; }
        public List<SettingModel> settingModel { get; set; }
        public List<MemberWalletModel> memberwalletModel { get; set; }
        public long UserId { get; set; }
        public string ImageUrl { get; set; }
        public string BaseCurrencyName { get; set; }
        
      
    }

    public class MemberWalletBalanceModel
    {
        public string Type { get; set; }
        public string Descr { get; set; }
        public int CurrencyId { get; set; }
        public decimal Value { get; set; }
      
    }
}