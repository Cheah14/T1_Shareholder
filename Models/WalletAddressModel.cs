using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class WalletAddressModel
    {
        public string LoginUsername { get; set; }
        public int MemberId { get; set;}
        public string Address { get; set; }
        public string WalletType { get; set; }
        public string WalletTypeName { get; set; }
        public string WalletTypeDescr { get; set; }
        public string CurrencyDescr { get; set; }
        public int CurrencyId { get; set; }
        public string CurrencyName { get; set; }
        public DateTime DateGenerate { get; set;}
        public DateTime DateAssign { get; set;}

    }
}