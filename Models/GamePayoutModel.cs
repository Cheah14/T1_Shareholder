using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class GamePayoutModel
    {
        public int IGPayoutId { get; set; }
        public int IGameId { get; set; }
        public int Seq { get; set; }
        public string Name { get; set; }
        public decimal Rate { get; set; }
        public bool IsActive { get; set; } 
      
    }
}