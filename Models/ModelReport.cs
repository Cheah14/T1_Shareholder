using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;


namespace netcore6Project.Models
{
    public class ModelReport
    {
        public long MemberId { get; set; }
        public string LoginUsername { get; set; }
        public string _Acctype { get; set; }
        public decimal Agent_PT { get; set; }
        public decimal StakeAmount { get; set; }
        public decimal PayoutAmount { get; set; }
        public decimal Gross { get; set; }
        public decimal ExpensesAmount { get; set; }   
        public decimal Net { get; set; }     
        public decimal PT_Amount { get; set; }    
        public decimal PT_Total { get; set; }  
        public decimal Stake_Total { get; set; }  
    }

    public class ModelReportDetails
    {
        public long MemberId { get; set; }
        public string LoginUsername { get; set; }
        public int GCategoryId { get; set; }
        public string CategoryName { get; set; }
        public decimal Stake { get; set; }
        public decimal Payout { get; set; }   
        public decimal Gross { get; set; }   
        public decimal Expenses { get; set; }    
        public decimal Net { get; set; }       
        public decimal AgentPT { get; set; }   
       
    }
}