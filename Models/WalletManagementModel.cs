using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class WalletManagementModel
    {
        public Int64 TRequestId { get; set; }
        public Int64 TransId { get; set; }
        public decimal Amount { get; set; }
        public decimal Rate { get; set; }
        public string UploadUrl { get; set; }
        public DateTime DateCreate { get; set; }
        public string Remark { get; set; }
        public string Remark_Verify { get; set; }
        public Int64 MemberId_Verify { get; set; }
        public string VerifyBy { get; set; }
        public DateTime Date_Verify { get; set; }
        public string Status { get; set; }
        public string StatusDescr { get; set; }
        public Int64 MemberId { get; set; }
        public string UserDisplayName { get; set; }
        public string? LoginUsername { get; set; }
        public Int16 BankId { get; set; }
        public string BankAccHolder { get; set; }
        public string BankAccNo { get; set; }
        public string BankName { get; set; }
        public Int16 CurrencyId { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencyDescr { get; set; }
        public decimal ConvertRateAmount { get; set; }
        public string CurrencyConvert { get; set; }
        public int WBankId { get; set; }
        public string AccName { get; set; }
        public string AccNo { get; set; }
        public int CTOptionId { get; set; }
        public string ExtTransCode { get; set; }
        public int TransTable { get; set; }

        public List<DepositStatusModel> depositStatusModel { get; set; }
        public List<DepositCurrencyModel> depositCurrencyModel { get; set; }

    }
    
    public class DepositStatusModel
    {
        public char Status { get; set; }
        public string Descr { get; set; }
        public int Priority { get; set; }
    }

    public class DepositCurrencyModel
    {
        public int CurrencyId { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
    }

    public class transStatusModel
    {
        public char Status { get; set; }
        public string Descr { get; set; }
    }
} 

















