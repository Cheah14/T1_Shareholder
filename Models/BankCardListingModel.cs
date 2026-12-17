using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class BankCardListingModel
    {
        public int MemberId { get; set; }
        public int WBankId { get; set; }
        public string AccNo { get; set; }
        public string AccName { get; set; }
        public string Descr { get; set; }
        public DateTime LastTransDate { get; set; }
        public decimal LastTransAmt { get; set; }
        public string Status { get; set; }
        public DateTime LogDate { get; set; }
    }
}