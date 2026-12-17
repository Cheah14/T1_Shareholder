using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class MemberWalletModel
    {
        public int MemberId { get; set; }
        public string AccNo { get; set; }
        public string AccName { get; set; }
        public string Descr { get; set; }
        public DateTime LastTransDate { get; set; }
        public decimal LastTransAmt { get; set; }
        public string Status { get; set; }
        public int WBankId { get; set; }
        public int CountryId { get; set; }
        public int CurrencyId { get; set; }
        public string BankName { get; set; }
        public string BankDescr { get; set; }
        public string FeeMode { get; set; }
        public decimal FeeValue { get; set; }
        public bool VerifyEnable { get; set; }
        public string VerifyUrl { get; set; }
        public string WalletMode { get; set; }
        public string WalletModeName { get; set; }
        public string WalletModeDescr { get; set; }
    }
}
