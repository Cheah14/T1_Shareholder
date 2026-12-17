using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class GameCategoryReportModel
    {
        public int MemberId { get; set; }
        public string LoginUsername { get; set; }
        public decimal GamePL { get; set; }
        public decimal TotalGameWinning { get; set; }
        public decimal TotalGameBetting { get; set; }
        public List<GameSettingModel> gamesettingModel { get; set;}
        public string BaseCurrencyName { get; set; }
    }
}