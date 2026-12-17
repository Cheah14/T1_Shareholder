using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class CryptoListingModel
    {
        public string LoginUsername { get; set; }
        public string AccNo { get; set; }
        public string AccName { get; set; }
        public DateTime DateCreate { get; set; }
        public string Remark { get; set; }
        public string Status { get; set; }
        public int TRequestId { get; set; }
        public long TransId { get; set; }
        public int MemberId { get; set; }
        public int CurrenncyId { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountReceived { get; set; }
        public decimal Rate { get; set; }
        public decimal FeeValue { get; set; }
        public int WBankId { get; set; }
        public int BankId { get; set; }
        public string BankName { get; set; }
        public string BankAccNo { get; set; }
        public string BankAccName { get; set; }
        public string UploadUrl { get; set; }
        public int MemberId_Verify { get; set; }
        public DateTime Date_Verify { get; set; }
        public string Remark_Verify { get; set; }
        public string VerifyBy { get; set; }
        public string UserDisplayName { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencyDescr { get; set; }
        public string StatusDescr { get; set; }
        public string BankAccHolder { get; set; } 
        public string NewDateCreate { get; set; }
        public string NewDate_Verify { get; set; }

    }
}