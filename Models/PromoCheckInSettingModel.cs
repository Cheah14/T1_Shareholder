using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class PromoCheckInSettingModel
    {
        public int DayNumber { get; set; }
        public string RewardMethod { get; set; }
        public decimal RewardValue { get; set; }
        public string GiftName { get; set; }
        public string ImageUrl { get; set; }
        public string Descr { get; set; }
        public DateTime LogDate { get; set; }
        public int LogBy { get; set; }

        public List<SettingModel> settingModel  { get; set; }
    }
}