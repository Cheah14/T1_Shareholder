using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class MemberGroupModel
    {
        public string MemberGroup { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
        public decimal Req_BetAmt_Total { get; set; }
        public decimal Req_BetAmt_AVG { get; set; }
        public decimal Req_BetAmt_MAX { get; set; }
        public decimal Req_DepositAmt_Total { get; set; }
        public decimal Req_DepositAmt_AVG { get; set; }
        public decimal Req_DepositAmt_MIN { get; set; }
        public decimal Req_DepositAmt_MAX { get; set; }
        public decimal Req_DepositCnt_Total { get; set; }
        public int Priority { get; set; }
        public bool IsActive { get; set; }
        public string IsActiveI { get; set; }
        public int LogBy { get; set; }
        public string BaseCurrencyName { get; set; }
        public List<MemberGroupListModel> memberGroupListModel { get; set; }
    }

    public class MemberGroupListModel
    {
        public string MemberGroup { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
        public int Priority { get; set; }
    }
    
}