using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class AgentAdjustmentCreditModel
    {
        public string SearchFromDate { get; set; }
        public string SearchToDate { get; set; }
        public List<AgentAdjustmentCreditListModel> agentAdjustmentCreditListModel { get; set; } = new List<AgentAdjustmentCreditListModel>();

    }
    public class AgentAdjustmentCreditListModel
    {
        public long TransId { get; set; }
        public DateTime? DateCreate { get; set; }
        public string TransTypeDescr { get; set; }
        public string Description { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Credit { get; set; }
        public decimal? Debit { get; set; }
        public long MemberId { get; set; }
        public string LoginUsername { get; set; }
       
    }
}
