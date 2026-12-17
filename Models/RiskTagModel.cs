using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class RiskTagMainModel
    {
        public string RiskTag { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
        public bool IsDenySignup { get; set; }
        public bool IsDenySignin { get; set; }
        public bool IsDenyDeposit { get; set; }
        public bool IsDenyWithdraw { get; set; }
        public bool IsDenyTransfer { get; set; }
        public bool IsDenyConvert { get; set; }
        public bool IsDenyGame { get; set; }
        public string ColorHex { get; set; }
        public int Priority { get; set; }
        public bool IsActive { get; set; }
        public int LogBy { get; set; }
        public DateTime LogDate { get; set; }
        public List<RiskTagMainModel> riskTagMainModel { get; set; }
        public string IsDenySignupI { get; set; }
        public string IsDenySigninI { get; set; }
        public string IsDenyDepositI { get; set; }
        public string IsDenyWithdrawI { get; set; }
        public string IsDenyTransferI { get; set; }
        public string IsDenyConvertI { get; set; }
        public string IsDenyGameI { get; set; }

        public string IsActiveI { get; set; }
    }
}