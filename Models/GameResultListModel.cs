using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class GameResultListModel
    {
        public int GameId { get; set; }
        public string GameName { get; set; }
        public int RefNo { get; set; }
        public DateTime Date { get; set; }
        public string Result { get; set; }
        public decimal Stake { get; set; }
        public decimal Payout { get; set; }
        public string Status { get; set; }
        public string StatusDescr { get; set; }
        public List<GameSettingModel> gamesettingModel { get; set;}
        public string SelectedGameName = "Crash10";
        public string BaseCurrencyName { get; set; }
    }
}