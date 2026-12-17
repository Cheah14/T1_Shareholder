using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class GamePresetModel
    {
        public int IGameId { get; set; }
        public int IOResultId { get; set; }
        public string GameName { get; set; }
        public DateTime DateCreate { get; set; }
        public int IRefId { get; set; }
        public string Status { get; set; }
        public int LogBy { get; set; }
        public string LogByName { get; set; }
        public DateTime LogDate { get; set; }
        public int FollowingRound { get; set; }
        public string Result { get; set; }
        public string NewDateCreate { get; set; }
    }
}