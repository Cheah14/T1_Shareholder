using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class ReportModel
    {
        public string SearchFromDate { get; set; }
        public string SearchToDate { get; set; }
        public List<ReportListModel> ReportListModel { get; set; } = new List<ReportListModel>();
        public string PopUpDate1 { get; set; }
        public string PopUpDate2 { get; set; }

    }
    public class ReportListModel
    {
        public int GCategoryId { get; set; }
        public string Name { get; set; }
        public decimal? TotalStake { get; set; }
        public decimal? TotalValid { get; set; }
        public decimal? TotalPayout { get; set; }
        public decimal? Gross { get; set; }
        public decimal? TotalExpenses { get; set; }
        public decimal? Net { get; set; }
        public int? Priority { get; set; }
        public string UrlLogo { get; set; } 
        public decimal? ExpenseSUM { get; set; }
       
    }
}
