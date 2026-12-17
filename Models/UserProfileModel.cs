using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace netcore6Project.Models
{
    public class UserProfileModel
    {
        public long MemberId { get; set; }
        public string LoginPassword { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
        public string ReNewPassword { get; set; }
        public List<MemberBalanceModel> memberbalancemodel { get; set; }
        public MemberBalanceModel memberbalancemodel2 { get; set; }
        public string Action { get; set; }
        public string LoginUsername { get; set; }
        public List<MemberWalletBalanceModel>  memberWalletBalanceModel { get; set; }
    }
    public class UserProfile2Model
    {
        public long MemberId { get; set; }
        public List<MemberBalanceModel> memberbalancemodel { get; set; }
        public MemberBalanceModel memberbalancemodel2 { get; set; }
        public List<MemberWalletBalanceModel>  memberWalletBalanceModel { get; set; }
    }

    public class UserTransferModel
    {
        public long MemberId { get; set; }
        public decimal CashBalance { get; set; }
        public decimal CreditAvailable { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public decimal Amount { get; set; }
    }
}