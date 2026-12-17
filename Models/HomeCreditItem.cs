// 261208.r17: one row of the Home page "Recent credit transactions" card. Filled by HomeController.BuildRecentCredit from RepoAdjustmentCreditReport.GetCreditTransaction.
using System;

namespace netcore6Project.Models
{
    public class HomeCreditItem
    {
        public long TransId { get; set; }
        public DateTime? DateCreate { get; set; }
        public string TransTypeDescr { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }   // positive = added, negative = deducted (same rule as the Credit Transaction page)
    }
}