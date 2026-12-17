namespace netcore6Project.Models
{
    public class ReferralRankRebateModel
    {
        public string ReferralRank { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductDescr { get; set; }
        public Double L1_Rate { get; set; }
        public Double L2_Rate { get; set; }
        public Double L3_Rate { get; set; }
        public string L1__CommType { get; set; }
        public string L2__CommType { get; set; }
        public string L3__CommType { get; set; }
        public string L1_Descr { get; set; }
        public string L2_Descr { get; set; }
        public string L3_Descr { get; set; } 
    }
}