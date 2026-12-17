using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class BankManagementModel
    {
        public int BankId { get; set; }
        public int WBankId { get; set; }
        public string BankAccHolder { get; set; }
        public string BankAccNo { get; set; }
        public string BankName { get; set; }
        public string Descr { get; set; }
        public bool IsActive { get; set; }
        public string IsActiveI { get; set; }
        public int CurrencyId { get; set; }
        public string Name { get; set; }
        public string CurrencyName { get; set; }
        public List<MemberWalletSettingModel> memberWalletSettingModel { get; set; } 
        public List<CurrencyModel> currencyModel { get; set; } 
        public string BaseCurrencyName { get; set; }
    } 
}