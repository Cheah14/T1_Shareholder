using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class LuckySpinModel
    {
        public int SpinId { get; set; }
        public int Seq { get; set; }
        public string PrizeName { get; set; }
        public string PrizeDescr { get; set; }
        public decimal WinPercentage { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime LogDate { get; set; }
        public int LogBy { get; set; }
        public string IsActiveI { get; set; }
    }
}