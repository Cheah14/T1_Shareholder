namespace netcore6Project.Models
{
    public class ReferralSettingModel
    {
        public string ReferralRank { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
        public int Req_ReferralCnt { get; set; }
        public int Req_DownlineCnt { get; set; }
        public bool Req_ActiveAccountOnly { get; set; }
        public string Req_ActiveAccountOnlyI { get; set; } 
        public int Priority { get; set; }
        public bool IsActive { get; set; }
        public string IsActiveI { get; set; }
        public Double L1_Rate { get; set; }
        public Double L2_Rate { get; set; }
        public Double L3_Rate { get; set; }
        public List <ReferralSettingModel> referralSettingModel { get; set; }
        public List <ReferralRankRebateModel> referralrankrebateModel { get; set; }
        public List <SettingModel> settingModel { get; set; }
        public int ProductId { get; set; }
        public string CategoryName { get; set; }
        public Double [] l1_Rate { get; set; }
        public Double [] l2_Rate { get; set; }
        public Double [] l3_Rate { get; set; }
        public int [] ProductIdi  { get; set; }
        public string L1__CommType { get; set; }
        public string L2__CommType { get; set; }
        public string L3__CommType { get; set; }
        public string [] l1__CommType { get; set; }
        public string [] l2__CommType { get; set; }
        public string [] l3__CommType { get; set; }
    }
}
