using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace netcore6Project.Models
{
    public class GameVendorModel
    {
        public int GVendorId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
        public string ImageThumb { get; set; }
        public string UrlWebsite { get; set; }
        public string _DisplayMode { get; set; }
        public string DisplayModeDescr { get; set; }
        public int Priority { get; set; }
        public bool IsMaintenance { get; set; }
        public bool IsActive { get; set; }
        public Int64 LogBy { get; set; }
        public DateTime LogDate { get; set; }
        public List<GameVendorModel> gameVendorModel { get; set; }
        public List<SettingModel> settingModel { get; set; }
        public List<GameProviderModel> gameProviderModel { get; set; }
    }

    public class GameProviderModel
    {
        public int GProviderId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
        public bool IsMaintenance { get; set; }
        public bool IsActive { get; set; }
    }


}