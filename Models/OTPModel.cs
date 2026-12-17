using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class OTPModel
    {
        public int OTPEmailId { get; set; }
        public string Email { get; set; }
        public string Code { get; set; }
        public DateTime DateIssue { get; set; }
        public DateTime DateExpiry { get; set; }
        public DateTime DateVerify { get; set; }
        public string Remark { get; set; }
        public string ClientIdentifier { get; set; }
        public int IPv4Nums { get; set; }
        public string Status { get; set; }
        public int ReqCount { get; set; }
        public int RespCount { get; set; }
    }

    public class OTPMobileModel
    {
        public int OTPEmailId { get; set; }
        public string MobileNo { get; set; }
        public string Code { get; set; }
        public DateTime DateIssue { get; set; }
        public DateTime DateExpiry { get; set; }
        public DateTime DateVerify { get; set; }
        public string Remark { get; set; }
        public string ClientIdentifier { get; set; }
        public int IPv4Nums { get; set; }
        public string Status { get; set; }
        public int ReqCount { get; set; }
        public int RespCount { get; set; }
    }
}