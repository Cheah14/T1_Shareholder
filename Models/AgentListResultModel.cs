using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace netcore6Project.Models
{
    public class AgentListModel
    {
        public long MemberId { get; set; }
        public string FullName { get; set; }
        public string LoginUsername { get; set; }
        public decimal Agent_PT { get; set; }
        public DateTime DateRegister { get; set; }

        public int _AccType { get; set; }
        public string AccTypeDescr { get; set; }
        public string ReferralCode { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal CreditAvailable { get; set; }
        public decimal Commission { get; set; }
        public decimal CashBalance { get; set; }
        public decimal CreditBalance { get; set; }
        public decimal PointBalance { get; set; }

        public string Parent_Username { get; set; }
        public string Parent_FullName { get; set; }
        public int PlayerCount { get; set; }
        public int DownlineCount { get; set; }
        public DateTime? DateLastLogin { get; set; }
        public string StatusDescr { get; set; }
        public string RecentActiveIP { get; set; }
    }

}
