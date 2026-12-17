// 261208.r21: + IsAfterCutoff (title wording) and the 7-day trend lists. r15: numbers for the Home page "Latest result" and "Sales mix" cards. Filled by HomeController from RepoReport.GetProfitAndLoss (the Profit and Loss data).
using System;
using System.Collections.Generic;

namespace netcore6Project.Models
{
    public class HomeProfitSummary
    {
        // the day the figures are for (see HomeController.GetProfitReportDate)
        public DateTime ReportDate { get; set; }

        // same sums as the Profit and Loss page: Sales = TotalStake, Payout = TotalPayout, Net = Net
        public decimal Sales { get; set; }
        public decimal Payout { get; set; }
        public decimal Net { get; set; }

        // true when the time is 17:00 or later (the day shown is then called "today's" result, before 17:00 it is "yesterday's")
        public bool IsAfterCutoff { get; set; }

        // the last 7 released days, oldest first, for the three small trend lines. Null when any of the 7 days could not be loaded.
        public List<decimal> TrendSales { get; set; }
        public List<decimal> TrendPayout { get; set; }
        public List<decimal> TrendNet { get; set; }

        // game types with sales, biggest first (all of them; the view shows the top 3 and groups the rest as "Others")
        public List<HomeSalesMixItem> Mix { get; set; } = new List<HomeSalesMixItem>();
    }

    public class HomeSalesMixItem
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
    }
}