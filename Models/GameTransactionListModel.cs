using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class GameTransactionListModel
    {
        public int WPTransId { get; set; }
        public int MemberId { get; set; }
        public string LoginUsername { get; set; }
        public DateTime DateAction { get; set; }
        public string TransType { get; set; }
        public string TransTypeDescr { get; set; }
        public int CurrencyId { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencyDescr { get; set; }
        public decimal BetAmount { get; set; }
        public decimal PayoutAmount { get; set; }
        public decimal AdjustmentAmount { get; set; }
        public decimal JackpotAmount { get; set; }
        public decimal NetAmount { get; set; }
        public string Status { get; set; }
        public string StatusDescr { get; set; }
        public string Descr { get; set; }
        public List<CurrencyModel> currencyModel { get; set;}
        public List<TransTypeModel> transTypeModel { get; set;}
        public List<GameVendorModel> gameVendorModel { get; set;}
    }
}