using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class ManualTransferModel
    {
        public string LoginUsername { get; set; }
        public int MemberId { get; set; }
        public int CurrencyId { get; set; }
        public string CurrencyName { get; set; }
        public int _AccType { get; set; }
        public decimal Amount { get; set; }
        public string AccTypeDescr { get; set; }
        public string TransferType { get; set; }
        public int TransferAmount { get; set; }
        public string TransferId { get; set; }
        public DateTime DateCreate { get; set; }
        public string VerifyBy { get; set; }
        public string Remark { get; set; }
        public decimal WalletBalance { get; set; }
        public List<MemberModel> memberModel { get; set; }
        public List<CurrencyModel> currencyModel { get; set; }
        public List<MemberBalanceModel> memberBalanceModel { get; set; }
        public decimal TotalAsset { get; set; }
        public int RefNo { get; set; }
        public string Result { get; set; }
        public string Action { get; set; } = "";
        public MemberBalanceModel userbalanceModel { get; set; }
        public string AccountName { get; set; }
        public decimal TotalAsset2 { get; set; }
        public long UserId { get; set; }
        public string CurrencyName2 { get; set; }


    }
}