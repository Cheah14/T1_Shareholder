using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using netcore6Project.Filters;
using netcore6Project.Resources;
using netcore6Project.Models;
using netcore6Project.Repo;

namespace netcore6Project.Controllers
{
    [RoutePermissionFilter]
    public class ReportController : BaseController
    {
        private readonly LocService SharedLocalizer;
        
        public ReportController(LocService localizer)
        {
            SharedLocalizer = localizer;
        }

        

        public IActionResult AgentDailyProfitRangeReport(string fromDate, string toDate)
        {
            base.Init();
            long userId = PROFILE.MemberId;
            ViewBag.CurrentUserId = userId;
            ViewBag.BaseCurrency = PROFILE.BaseCurrency;
            ViewBag.BaseCurrencyName = PROFILE.BaseCurrencyName;

            var repo = new RepoReport();
            var model = new ReportModel();
            int currencyId = PROFILE.BaseCurrency;
            // Store search filters in model
            model.SearchFromDate = string.IsNullOrEmpty(fromDate) ? DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd") : fromDate;
            model.SearchToDate = string.IsNullOrEmpty(toDate) ? DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd") : toDate;

            long directuserid = userId;
            long currentUserId= 0;
            if(userId == 0)
            {
                currentUserId = base.PROFILE.MemberId;            
            }
            else
            {
                currentUserId = directuserid;
            }

            // Fetch agent list
            var report = repo.GetProfitAndLoss(
                $"{model.SearchFromDate} 00:00:00.000",
                $"{model.SearchToDate} 23:59:59.000",
                currencyId,
                userId
            );
            model.ReportListModel = report.Select(a => new ReportListModel
            {
                GCategoryId = a.GCategoryId,
                Name = a.Name,
                TotalStake = a.TotalStake,
                TotalValid = a.TotalValid,
                TotalPayout = a.TotalPayout,
                Gross = a.Gross,
                TotalExpenses = a.TotalExpenses,
                Net = a.Net,
                Priority = a.Priority,
                UrlLogo = a. UrlLogo,
                ExpenseSUM = a.ExpenseSUM
            }).ToList();

            return View(model);
        }

        public IActionResult PopUpProfitAndLoss(string fromDate, string toDate)
        {
            base.Init();
            long userId = PROFILE.MemberId;
            ViewBag.CurrentUserId = userId;
            ViewBag.BaseCurrency = PROFILE.BaseCurrency;
            ViewBag.BaseCurrencyName = PROFILE.BaseCurrencyName;

            var repo = new RepoReport();
            var model = new ReportModel();
            int currencyId = PROFILE.BaseCurrency;
            // Store search filters in model
            model.SearchFromDate = string.IsNullOrEmpty(fromDate) ? DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd") : fromDate;
            model.SearchToDate = string.IsNullOrEmpty(toDate) ? DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd") : toDate;
            model.PopUpDate1 = model.SearchFromDate;
            model.PopUpDate2 = model.SearchToDate;
            long directuserid = userId;
            long currentUserId= 0;
            if(userId == 0)
            {
                currentUserId = base.PROFILE.MemberId;            
            }
            else
            {
                currentUserId = directuserid;
            }

            // Fetch agent list
            var report = repo.GetProfitAndLoss(
                $"{model.SearchFromDate} 00:00:00.000",
                $"{model.SearchToDate} 23:59:59.000",
                currencyId,
                userId
            );
            model.ReportListModel = report.Select(a => new ReportListModel
            {
                GCategoryId = a.GCategoryId,
                Name = a.Name,
                TotalStake = a.TotalStake,
                TotalValid = a.TotalValid,
                TotalPayout = a.TotalPayout,
                Gross = a.Gross,
                TotalExpenses = a.TotalExpenses,
                Net = a.Net,
                Priority = a.Priority,
                UrlLogo = a. UrlLogo,
                ExpenseSUM = a.ExpenseSUM
            }).ToList();

            return View(model);
        }

        

        public IActionResult GetDetailAgent(long parentMemberId, DateTime dateFrom, DateTime dateEnd, int currencyId, long loggingMemberId)
        {
            var Repo = new RepoReport();
            var ProfitDetails = Repo.GetProfitDetailAgent(parentMemberId,dateFrom,dateEnd,currencyId,loggingMemberId);
           
            return Ok(ProfitDetails);
        }

        public IActionResult GetDetailAgentDetails(long MemberId, DateTime dateFrom, DateTime dateEnd, int currencyId, long loggingMemberId)
        {
            var Repo = new RepoReport();
            var ProfitDetails = Repo.GetProfitDetailDetailsAgent(MemberId,dateFrom,dateEnd,currencyId,loggingMemberId);
           
            return Ok(ProfitDetails);
        }

        


        public class AdjustedPayoutModel
        {
            public long GCategoryId { get; set; }
            public decimal TotalStake { get; set; }
            public decimal TotalPayout { get; set; }
            public decimal TotalExpenses { get; set; }
            public decimal Percent { get; set; }
            public decimal AdjustedPayout { get; set; }
            public string SelectedDate { get; set; }   
            public string CurrencyId { get; set; }     
        }

        public class AdjustedPayoutVM
        {
            public long GCategoryId { get; set; }
            public decimal TotalStake { get; set; }
            public decimal TotalPayout { get; set; }
            public decimal TotalExpenses { get; set; }
            public decimal PercentPayout { get; set; }
            public decimal PayoutAmount { get; set; }
            public decimal StakeAmount { get; set; }
            public decimal ExpensesAmount { get; set; }
            public decimal PercentStake { get; set; }
            public decimal PercentExpense { get; set; }
            public string SelectedDate { get; set; }
            public string CurrencyId { get; set; }
        }


    }
}