// 261208.r13: PolicyController with Index2 (Premium 4D) and Index3 (Affiliate Handbook) added. Index is unchanged.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using netcore6Project.Models;
using netcore6Project.Repo;
using netcore6Project.Config;
using netcore6Project.HelperClass;
using System.Data;
using netcore6Project.Resources;
using Microsoft.AspNetCore.Routing.Constraints;
using netcore6Project.Filters;

namespace netcore6Project.Controllers
{
    [RoutePermissionFilter]
    public class PolicyController : BaseController
    {
        private readonly LocService SharedLocalizer;

        public PolicyController(LocService localizer)
        {
            SharedLocalizer = localizer;
        }

        public IActionResult Index()
        {
            return View();
        }

        // Premium 4D document page (shows /Premium4DV1.1.pdf)
        public IActionResult Index2()
        {
            return View();
        }

        // Affiliate Handbook document page (shows /X9_Affiliate_Partnership_Handbook.pdf)
        public IActionResult Index3()
        {
            return View();
        }
    }
}