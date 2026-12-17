using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class TransactionDetailsModel
    {
        public int TransId { get; set; }
        public int MemberId { get; set; }
        public string Username { get; set; }
        public DateTime Date { get; set; }
        public int CurrencyId { get; set; }
        public string CurrencyName { get; set; }
        public string TransType { get; set; }
        public string TransTypeDescr { get; set; }
        public decimal BalBefore { get; set; }
        public decimal Amount { get; set; }
        public decimal BalAfter { get; set; }
        public string Status { get; set; }
        public string Remark { get; set; }
        public string ExtLink { get; set; }
        public List<TransactionDetailsModel> transactiondetailsModel { get; set; }
        public string Descr { get; set;}
        public List<CurrencyModel> currencyModel { get; set; }
    }
}