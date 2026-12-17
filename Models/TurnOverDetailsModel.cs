using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class TurnOverDetailsModel
    {
        public int MemberId { get; set; }
        public string Username { get; set; }
        public DateTime Date { get; set; }
        public int CurrencyId { get; set; }
        public decimal Deposit { get; set; }
        public decimal Withdraw { get; set; }
        public decimal TransferIn { get; set; }
        public decimal TransferOut { get; set; }
        public decimal Stake { get; set; }
        public decimal Payout { get; set; }
        public decimal Void { get; set; }
        public decimal Turnover { get; set; }
        public List<CurrencyModel> currencyModel { get; set; }
    }
}