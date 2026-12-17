using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class MemberTransactionListModel
    {
        public int TransId { get; set; }
        public DateTime Date { get; set; }
        public int MemberId { get; set; }
        public string Username { get; set; }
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
        public List<CurrencyModel> currencyModel { get; set;}
        public List<TransTypeModel> transTypeModel { get; set;}
        public List<ReportStatusModel> reportStatusModel { get; set;}
        public List<GameProviderModel> gameProviderModel { get; set; }
        public List<GameVendorModel> gameVendorModel { get; set; }
    }

    public class TransTypeModel 
    {
        public string TransType { get; set; }
        public string Descr { get; set; }
        public string TransTable { get; set; }
        public string Mode { get; set; }
    }
    public class ReportStatusModel 
    {
        public string TableName { get; set; }
        public string Status { get; set; }
        public string Descr { get; set; }
        public int Priority { get; set; }
    }
    
}