using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace netcore6Project.Models
{
    public class GameProvidersModel
    {
        public int Provider { get; set; }
        public int VendorCode { get; set; }
        public byte VendorName { get; set; }
        public string ImageThumb { get; set; }
        public string IsActive { get; set; }
        public string Slot { get; set; }
        public string Fish { get; set; }
        public string Casino { get; set; }
        public int Arcade { get; set; }
        public bool Card { get; set; }
        public bool Bingo { get; set; }
        public Int64 Virtual { get; set; }
        public DateTime Sports { get; set; }
        public string CockFight { get; set; }
        public string Lottery { get; set; }
        public List<GameProviderListModel> gameProviderListModel { get; set; }
        public List<GameVendorModel> gameVendorModel { get; set; }

    }

    public class GameProviderListModel
    {
        public string Code { get; set; }
        public string Name { get; set; }

    }

}