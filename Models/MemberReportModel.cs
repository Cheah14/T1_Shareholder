using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class MemberReportModel
    {
        public int MemberId { get; set; }
        public string Username { get; set; }
        public decimal TotalDeposit { get; set; }
        public decimal TotalWithdraw { get; set; }
        public decimal TotalWithdrawFee { get; set; }
        public decimal TotalOriGameBetting { get; set; }
        public decimal TotalOriGameWinning { get; set; }
        public decimal TotalBonusAmt { get; set; }
        public decimal TotalRebateAmt { get; set; }
        public decimal TotalManualTransferIn { get; set; }
        public decimal TotalManualTransferOut { get; set; }
        public decimal TotalSlotGameBetting { get; set; }
        public decimal TotalSlotGameWinning { get; set; }
        public decimal TotalLiveGameBetting { get; set; }
        public decimal TotalLiveGameWinning { get; set; }
        public decimal TotalSportGameBetting { get; set; }
        public decimal TotalSportGameWinning { get; set; }
        public List <MemberReportModel> memberreportmodel { get; set; }
        public string BaseCurrencyName { get; set; }
        public List<GameVendorModel> gameVendorModel { get; set; }
        public List<GameCategoryModel> gameCategoryModel { get; set; }
        public List<MemberModel> memberModel { get; set; }
        public List<GameProviderModel> gameProviderModel { get; set; }
    }
}