using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class MemberRankRebateModel
    {
        public string MemberRank { get; set; }
        public int ProductId { get; set; }
        public decimal Rate { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
        public int ProductPriority { get; set; }
        public int GCategoryId { get; set; }
        public string UrlLogo { get; set; }
        public string UrlWebsite { get; set; }
        public string MapName { get; set; }
        public string _DisplayMode { get; set; }
        public int Priority { get; set; }
    }
}