using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class MemberWalletSettingModel
    {
        public int WBankId { get; set; }
        public int CountryId { get; set; }
        public int Priority { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
        public string FeeMode { get; set; }
        public decimal FeeValue { get; set; }
        public decimal MINWithdrawal { get; set; }
        public decimal MAXWithdrawal { get; set; }
        public decimal MINDeposit { get; set; }
        public decimal MAXDeposit { get; set; }
        public bool VerifyEnable { get; set; }
        public string VerifyEnableI { get; set; }
        public string VerifyUrl { get; set; }
        public bool IsActive { get; set; }
        public string IsActiveI { get; set; }
        public string WalletMode { get; set; }
        public string WalletModeName { get; set; }
        public string WalletModeDescr { get; set; }
        public int CurrencyId { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencyDescr { get; set; }
        public decimal RateConvert { get; set; }
        public decimal RateBuyIn { get; set; }
        public decimal RateSellOut { get; set; }
        public List<WalletModeModel> walletmodeModel { get; set; }
        public List<CountryModel> countryModel { get; set; }
        public List<CurrencyModel> currencyModel { get; set; }
        public List<SettingModel> settingModel { get; set; }
        public string BaseCurrencyName { get; set; }

    }
}
