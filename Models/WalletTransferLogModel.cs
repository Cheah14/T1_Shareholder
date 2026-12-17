using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class WalletTransferLogModel
    {
        public string SearchFromDate { get; set; }
        public string SearchToDate { get; set; }
        public List<WalletTransferLogListModel> walletTransferLogList { get; set; } = new List<WalletTransferLogListModel>();

    }
    public class WalletTransferLogListModel
    {
        public int TransId { get; set; }
        public DateTime? DateCreate { get; set; }
        public string TransTypeDescr { get; set; }
        public string CurrencyName { get; set; }
        public decimal? Amount { get; set; }
        public string SenderMobileNo { get; set; }
        public string SenderAccTypeDescr { get; set; }
        public decimal? SenderBalBefore { get; set; }
        public decimal? SenderBalAfter { get; set; }
        public string ReceiverMobileNo { get; set; } 
        public string ReceiverAccTypeDescr { get; set; }
        public decimal? ReceiverBalBefore { get; set; }
        public decimal? ReceiverBalAfter { get; set; }
       
    }
}
