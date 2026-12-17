using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class CustomerDamageInquiryModel
    {
        public int MemberId { get; set; }
        public string Username { get; set; }
        public decimal TotalCustomerDamage { get; set; }
        public decimal TotalDeposit { get; set; }
        public decimal TotalWithdraw { get; set; }
        public decimal TotalWithdrawFee { get; set; }
        public decimal BankDeposit { get; set; }
        public decimal TotalManualTransferIn { get; set; }
        public decimal TotalManualTransferOut { get; set; }
    }
}