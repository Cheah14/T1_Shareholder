using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace netcore6Project.Models
{
    public class GameModel
    {
        public int GameId { get; set; }
        public int GVendorId { get; set; }
        public byte GCategoryId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
        public string ImageThumb { get; set; }
        public string LanguageAvailable { get; set; }
        public int Priority { get; set; }
        public bool IsMaintenance { get; set; }
        public bool IsActive { get; set; }
        public Int64 LogBy { get; set; }
        public DateTime LogDate { get; set; }
        public List<GameModel> gamenamemodel { get; set; }
        public List<GameVendorModel> gameVendorModel { get; set; }

    }

}