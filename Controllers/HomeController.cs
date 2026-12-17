// 261208.r22: if the released day fails to load (null) it is not shown: the newest day that loaded is shown instead (its date is on the cards); the trend lines use only the days that loaded.
// 261208.r21: BuildProfitSummary now loads the last 7 released days (one Profit and Loss call per day, in parallel) for the trend lines, and sets IsAfterCutoff.
// 261208.r20: back to int for the low-credit limit (same code as r18; the decimal change of r19 is dropped).
// 261208.r18: also sets globalReportModel.AgentCreditDisplay (the low-credit limit, from _tbSetting "Agent_Credit_Display").
// 261208.r17: HomeController.Index also fills ViewData["ProfitSummary"] (Profit and Loss data, see GetProfitReportDate), ViewData["MyAgents"] (the 3 agents with the latest login)
// and ViewData["RecentCredit"] (the 3 latest credit transactions). Everything else is unchanged.
using System.Diagnostics;
using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using netcore6Project.Models;
using netcore6Project.Repo;
using netcore6Project.Resources;
using System.IO;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;

namespace netcore6Project.Controllers;

[netcore6Project.Filters.RoutePermissionFilter]
public class HomeController : BaseController
{
    public IActionResult Index()
    {
        base.Init();
        long userid = PROFILE.MemberId;
        int acctype = PROFILE.AccType;
        int monthSelected = DateTime.Now.Month;
        int year = DateTime.Now.Year;
        DateOnly date = DateOnly.FromDateTime(DateTime.Now);
        CultureInfo uiCultureInfo = Thread.CurrentThread.CurrentUICulture;
        CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
        var globalReportModel = new GlobalReportModel();
        var announcementModel = new AnnouncementModel();
        var repoannouncement = new RepoAnnouncement();
        var announcementCNModel = new AnnouncementCNModel();
        //globalReportModel.leaderboardModel = repoannouncement.GetLeaderboardList();
        globalReportModel.leaderboardModel = repoannouncement.GetLeaderboardList2(date, userid);
        globalReportModel.announcementCNModel = repoannouncement.GetTop5AnnouncementCNSetting();
        globalReportModel.announcementCNModel = repoannouncement.GetTop5AnnouncementCNSetting();
        globalReportModel.memberAnalysisModel = repoannouncement.GetMemberAnaylsis(userid);
        globalReportModel.overallSalesByCategoryModel = repoannouncement.GetOverallSalesByCategory(year, monthSelected, userid);
        if(acctype == 2 || acctype == 3 || acctype == 4)
        {
            globalReportModel.memberModel = repoannouncement.GetMemberDetails(userid);
            globalReportModel.memberPackageModel = repoannouncement.GetMemberPackage(userid);        
        }
        globalReportModel.acctype = acctype;
        globalReportModel.AgentCreditDisplay = GetCreditLowLimit(repoannouncement);
        ViewData["ProfitSummary"] = BuildProfitSummary(userid);
        ViewData["MyAgents"] = BuildMyAgents(userid);
        ViewData["RecentCredit"] = BuildRecentCredit(userid);
        return View(globalReportModel);
    }

    // The 3 direct agents with the latest login (same query and same arguments as AgentAgentController.Index with no filters).
    // Note: GetAgents returns the whole direct downline list; only 3 rows are kept. If an agent has very many downlines, ask for a TOP 3 query instead.
    private const int MyAgentsMax = 3;

    private List<HomeMyAgentItem> BuildMyAgents(long userid)
    {
        try
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var agents = new RepoAgent().GetAgents(
                "", "", "", "", "-", "A",
                today + " 00:00:00.000",
                today + " 23:59:59.000",
                userid
            );

            var list = new List<HomeMyAgentItem>();
            if (agents != null)
            {
                foreach (var a in agents)
                {
                    list.Add(new HomeMyAgentItem
                    {
                        LoginUsername = a.LoginUsername,
                        ReferralCode = a.ReferralCode,
                        DateLastLogin = a.DateLastLogin,
                        IsActive = a.StatusDescr == "Active",
                        AgentPtPercent = Dec(a.Agent_PT) * 100m,
                        DownlineCount = (long)Dec(a.DownlineCount),
                        PlayerCount = (long)Dec(a.PlayerCount)
                    });
                }
            }
            return list.OrderByDescending(x => x.DateLastLogin).Take(MyAgentsMax).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Home: could not load the latest-login agents for member {MemberId}", userid);
            return null;
        }
    }

    // The low-credit limit from _tbSetting (SettingGroup "Agent_Credit_Display"). 0 = not set or could not be read = the low-credit alert stays off.
    private int GetCreditLowLimit(RepoAnnouncement repo)
    {
        try
        {
            return Math.Max(0, repo.GetAgentCreditDisplay());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Home: could not read the Agent_Credit_Display setting");
            return 0;
        }
    }

    // The 3 latest credit transactions (same query as AgentAdjustmentCreditReportController.Index), looking back RecentCreditDays days.
    private const int RecentCreditMax = 3;
    private const int RecentCreditDays = 90;

    private List<HomeCreditItem> BuildRecentCredit(long userid)
    {
        try
        {
            DateTime now = DateTime.Now;
            string from = now.Date.AddDays(-RecentCreditDays).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string to = now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            var rows = new RepoAdjustmentCreditReport().GetCreditTransaction(
                from + " 00:00:00.000",
                to + " 23:59:59.000",
                userid
            );

            var list = new List<HomeCreditItem>();
            if (rows != null)
            {
                foreach (var a in rows)
                {
                    list.Add(new HomeCreditItem
                    {
                        TransId = a.TransId,
                        DateCreate = a.DateCreate,
                        TransTypeDescr = a.TransTypeDescr,
                        Description = a.Description,
                        Amount = Dec(a.Amount)
                    });
                }
            }
            return list.OrderByDescending(x => x.DateCreate).ThenByDescending(x => x.TransId).Take(RecentCreditMax).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Home: could not load the recent credit transactions for member {MemberId}", userid);
            return null;
        }
    }

    // The latest day whose result is released. Before 17:00 it is the day before yesterday, from 17:00 it is yesterday.
    // Example: on 2026-12-08 at 15:06 -> 2026-12-06; at 17:00 or later -> 2026-12-07.
    // Uses the server clock, like the Profit and Loss page (DateTime.Now). The server must run on Malaysia time.
    private const int ProfitCutoffHour = 17;

    internal static DateTime GetProfitReportDate(DateTime now)
    {
        return now.Hour >= ProfitCutoffHour ? now.Date.AddDays(-1) : now.Date.AddDays(-2);
    }

    private static decimal Dec(object value)
    {
        return value == null ? 0m : Convert.ToDecimal(value, CultureInfo.InvariantCulture);
    }

    // Same call and same sums as ReportController.AgentDailyProfitRangeReport, for ONE day. Throws on error (the caller logs it).
    private sealed class DayAgg
    {
        public decimal Sales, Payout, Net;
        public List<HomeSalesMixItem> Mix = new List<HomeSalesMixItem>();
    }

    private static DayAgg LoadDayAgg(DateTime day, int currencyId, long userid)
    {
        string d = day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var rows = new RepoReport().GetProfitAndLoss(
            d + " 00:00:00.000",
            d + " 23:59:59.000",
            currencyId,
            userid
        );

        var agg = new DayAgg();
        if (rows != null)
        {
            foreach (var r in rows)
            {
                decimal stake = Dec(r.TotalStake);
                agg.Sales += stake;
                agg.Payout += Dec(r.TotalPayout);
                agg.Net += Dec(r.Net);
                if (stake > 0m)
                {
                    agg.Mix.Add(new HomeSalesMixItem { Name = r.Name, Amount = stake });
                }
            }
        }
        return agg;
    }

    // The released day (cards) and the 7 released days ending on it (trend lines). One Profit and Loss call per day, run in parallel.
    // If the released day fails, the newest day before it that loaded is shown instead. Returns null only when no day loaded (the cards then show an empty state).
    // Days that failed are left out of the trend lines.
    private const int TrendDays = 7;

    private HomeProfitSummary BuildProfitSummary(long userid)
    {
        try
        {
            DateTime now = DateTime.Now;
            DateTime day = GetProfitReportDate(now);
            int currencyId = PROFILE.BaseCurrency;   // read here, not inside the tasks

            var days = Enumerable.Range(0, TrendDays).Select(i => day.AddDays(i - (TrendDays - 1))).ToList();   // oldest ... released day
            var tasks = days.Select(dd => Task.Run<DayAgg>(() =>
            {
                try { return LoadDayAgg(dd, currencyId, userid); }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Home: profit and loss failed for {Day} (member {MemberId})", dd.ToString("yyyy-MM-dd"), userid);
                    return null;
                }
            })).ToArray();
            Task.WaitAll(tasks);
            var aggs = tasks.Select(t => t.Result).ToList();

            // the newest day that loaded: if the released day failed (null), that day is not shown and the day before it is used
            int shownIdx = -1;
            for (int i = TrendDays - 1; i >= 0; i--)
            {
                if (aggs[i] != null) { shownIdx = i; break; }
            }
            if (shownIdx < 0) { return null; }

            var latest = aggs[shownIdx];
            var okDays = aggs.Take(shownIdx + 1).Where(x => x != null).ToList();   // days that loaded, oldest ... shown day

            var summary = new HomeProfitSummary
            {
                ReportDate = days[shownIdx],
                IsAfterCutoff = now.Hour >= ProfitCutoffHour,
                Sales = latest.Sales,
                Payout = latest.Payout,
                Net = latest.Net,
                Mix = latest.Mix.OrderByDescending(m => m.Amount).ToList()
            };
            if (okDays.Count >= 2)
            {
                summary.TrendSales = okDays.Select(x => x.Sales).ToList();
                summary.TrendPayout = okDays.Select(x => x.Payout).ToList();
                summary.TrendNet = okDays.Select(x => x.Net).ToList();
            }
            return summary;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Home: could not load the profit and loss summary for member {MemberId}", userid);
            return null;
        }
    }

    public IActionResult GetDataForMonth(int year, int month)
    {
        base.Init();
        long userid = PROFILE.MemberId;
        var repoannouncement = new RepoAnnouncement();
        var overallSalesByCategoryModel = repoannouncement.GetOverallSalesByCategory(year,month, userid);

        return Json(new
        {
            Categories = overallSalesByCategoryModel.CategoryAll,
            Turnovers = overallSalesByCategoryModel.TurnoverAll,
            Profits = overallSalesByCategoryModel.ProfitAll
        });
    }


    public IActionResult GetTotalData()
    {
        base.Init();
        var basecurrency = base.PROFILE.BaseCurrency;
        var globalReportModel = new GlobalReportModel();
        globalReportModel = new RepoGlobalReport().GetGlobalReport(basecurrency);
        return Json(globalReportModel);
    }

    public IActionResult GetMessageId(int messageid)
    {
        var repoAnnouncement = new RepoAnnouncement();
        var announcementModel = new AnnouncementModel();
        var globalReportModel = new GlobalReportModel();
        globalReportModel.announcementModel = repoAnnouncement.GetLatestAnnouncement(messageid);
                
        return Json(globalReportModel);
    }
    
    public IActionResult GetAllTitles()
    {
        var repoAnnouncement = new RepoAnnouncement();
        var announcementModel = new AnnouncementModel();
        var globalReportModel = new GlobalReportModel();
        globalReportModel.announcementModel = repoAnnouncement.GetTop5AnnouncementSettingTitle();
                
        return Json(globalReportModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    private readonly IOptions<RequestLocalizationOptions> _localizationOptions;
    private readonly LocService SharedLocalizer;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IOptions<RequestLocalizationOptions> localizationOptions, LocService localizer, ILogger<HomeController> logger)
    {
        _localizationOptions = localizationOptions;
        SharedLocalizer = localizer;
        _logger = logger;
    }

    // [HttpPost]
    // public IActionResult SetLanguage(string culture, string returnUrl)
    // {

    //     Response.Cookies.Append(
    //         CookieRequestCultureProvider.DefaultCookieName,
    //         CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
    //         new CookieOptions 
    //         { 
    //             Expires = DateTimeOffset.UtcNow.AddYears(1)
    //         }
    //     );

    //     return RedirectToAction("Index");
    // }
    [HttpPost]
    public IActionResult SetLanguage(string culture, string returnUrl)
    {

        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions 
            { 
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                HttpOnly = true,
                SameSite = SameSiteMode.Lax,
                Secure = true // Enable in production with HTTPS
            }
        );

        // Try returnUrl first
        if (!string.IsNullOrEmpty(returnUrl))
        {
            string fullUrl = EnsureBasePath(returnUrl);
            if (Url.IsLocalUrl(fullUrl))
            {
                return LocalRedirect(fullUrl);
            }
        }

        return RedirectToAction("Index");
    }

    private string EnsureBasePath(string path)
    {
        string basePath = Request.PathBase.Value ?? "";
        
        // If path already starts with base path, return as-is
        if (path.StartsWith(basePath, StringComparison.OrdinalIgnoreCase))
        {
            return path;
        }
        
        // Add base path
        return basePath + (path.StartsWith("/") ? path : "/" + path);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}