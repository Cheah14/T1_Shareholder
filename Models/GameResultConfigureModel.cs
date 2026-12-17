using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class GameResultConfigureModel
    {
        public int IOResultId { get; set; }
        public int Seq { get; set; }
        public string Result { get; set; }
        public bool IsActive { get; set; }
        public int ref_IRoundId { get; set; }
        public string IsActiveI { get; set; }

    }
}