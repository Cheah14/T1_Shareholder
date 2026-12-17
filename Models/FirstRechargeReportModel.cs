using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class FirstRechargeReportModel
    {
        public int MemberId { get; set; }
        public string Username { get; set; }
        public decimal TotalAccumulateDeposit { get; set; }
        public decimal TotalAccumulateWithdraw { get; set; }
        public int TotalCountWithdraw { get; set; }
        public decimal FirstDepositAmount { get; set; }
        public string DepositType { get; set; }
        public DateTime FirstDepositDate { get; set; }
        public string BaseCurrencyName { get; set; }
    }
}