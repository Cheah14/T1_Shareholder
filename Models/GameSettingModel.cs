using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class GameSettingModel
    {
        public int IGameId { get; set; }
        public string GameType { get; set; }
        public string Name { get; set; }
        public string GameName { get; set; }
        public string Descr { get; set; }
        public int DelayClose { get; set; }
        public int DelayResult { get; set; }
        public decimal StakeMin { get; set; }
        public decimal StakeMax { get; set; }
        public long RefId_Previous { get; set; }
        public long RefId_Running { get; set; }
        public bool IsActive { get; set; }
        public string IsActiveI { get; set; } 
        public int LogBy { get; set; } = 1;
        public List <GamePayoutModel> gamepayoutModel { get; set; }
        public int [] IGPayoutId { get; set; }
        public decimal [] Rate  {get; set; }
        public int [] Status { get; set; }
        public List <GameSettingModel> gamesettingModel { get; set; }
        public string BaseCurrencyName { get; set; }
        public List <GamePresetModel> gamepresetModel { get; set; }
        public List <GameResultConfigureModel> gameresultconfigureModel { get; set; }
        public GamePresetModel gamePresetModel { get; set; }
        public int IOResultId { get; set; }
        public int IRefId { get; set; }
        public int RecentSeq { get; set; }
        public int ref_IRoundId { get; set; }
        public string []Result { get; set; }
        public int []Seq { get; set; }
    }
}