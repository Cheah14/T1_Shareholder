using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class WalletModeModel
    {
        public string WalletMode { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
        public int Priority { get; set; }
        public bool IsActive { get; set; }
    }
}