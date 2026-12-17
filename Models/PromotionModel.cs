using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace netcore6Project.Models
{
    public class PromotionModel
    {
        public long CampaignId { get; set; }
        public int ActivityId { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
        public string ActivityName { get; set; }
        //[System.Web.Mvc.AllowHtml]
        public string HtmlBody { get; set; }
        public string ImageUrl { get; set; }
        public DateTime ValidBegin { get; set; }
        public DateTime ValidEnd { get; set; }
        public DateTime DisplayBegin { get; set; }
        public DateTime DisplayEnd { get; set; }
        public string _TargetOccur { get; set; }
        public string TargetOccurDescr { get; set; }
        public string _ParticipateMode { get; set; }
        public string ParticipateModedescr { get; set; }
        public string _RewardChannel { get; set; }
        public string RewardChannelDescr { get; set; }
        public string _RestrictType_Reward { get; set; }
        public string RestrictTypeRewardDescr { get; set; }
        public string _RestrictType_Audit { get; set; }
        public string RestrictTypeAuditDescr { get; set; }
        public decimal TurnoverMultiplier { get; set; }
        public int ParticipateFrequent { get; set; }
        public bool IsStakable { get; set; }
        public int Priority { get; set; }
        public bool IsActive { get; set; }
        public int LogBy { get; set; }
        public DateTime LogDate { get; set; }
        public string _TargetOccur2 { get; set; }
        public string _ParticipateMode2 { get; set; }
        public string _RewardChannel2 { get; set; }
        public string _RestrictType_Reward2 { get; set; }
        public string _RestrictType_Audit2 { get; set; }
        public int ParticipateFrequest2 { get; set; }
        public bool IsStakable2 { get; set; }
        public double MinimumExit { get; set; }
     
        public List<SettingTargetOccurModel> SettingTargetOccurModel { get; set; }
        public List<SettingParticipateModeModel> SettingParticipateModeModel { get; set; }
        public List<SettingRewardChannelModel> SettingRewardChannelModel { get; set; }
        public List<SettingRestrictTypeRewardModel> SettingRestrictTypeRewardModel { get; set; }
        public List<SettingRestrictTypeAuditModel> SettingRestrictTypeAuditModel { get; set; }
        public List<SettingActivityModel> SettingActivityModel { get; set; }
        public List<SettingMemberListModel> SettingMemberListModel { get; set; }
        public List<SettingMemberGroupModel> SettingMemberGroupModel { get; set; }
        public List<SettingMemberRankModel> SettingMemberRankModel { get; set; }
        public List<SettingReferralRankModel> SettingReferralRankModel { get; set; }
        public List<int> NewMemberId { get; set; } = new List<int>();
        public List<string> NewMemberGroup { get; set; } = new List<string>();
        public List<string> NewMemberRank { get; set; } = new List<string>();
        public List<string> NewReferralRank { get; set; } = new List<string>();
        public List<SettingGameCategoryModel> SettingGameCategoryModel { get; set; }
        public List<SettingGameVendorModel> SettingGameVendorModel { get; set; }
        public List<SettingGameModel> SettingGameModel { get; set; }
        public List<int> NewGCategoryIdGroup { get; set; } = new List<int>();
        public List<int> NewGVendorIdGroup { get; set; } = new List<int>();
        public List<int> NewGameIdGroup { get; set; } = new List<int>();
        public List<int> NewGCategoryId2Group { get; set; } = new List<int>();
        public List<int> NewGVendorId2Group { get; set; } = new List<int>();
        public List<int> NewGameId2Group { get; set; } = new List<int>();
        public List<SettingDistriMethodModel> SettingDistriMethodModel { get; set; }
        public List<SettingRewardMethodModel> SettingRewardMethodModel { get; set; }
        public string DistriMethod { get; set; }
        public string RewardMethod { get; set; }
        public string DistriMethod2 { get; set; }
        public string RewardMethod2 { get; set; }
        public List<RewardRowViewModel> RewardRows { get; set; } = new List<RewardRowViewModel>();
        public List<CampaignParticipateModel> CampaignParticipateMemberModel { get; set; } 
        public List<CampaignParticipateModel> CampaignParticipateMemberGroupModel { get; set; } 
        public List<CampaignParticipateModel> CampaignParticipateMemberRankModel { get; set; } 
        public List<CampaignParticipateModel> CampaignParticipateReferralRankModel { get; set; } 
        public List<CampaignRestrictModel> CampaignRestrictModel { get; set; } 
        public List<CampaignRestrictModel> CampaignRestrictRewardModel { get; set; } 
        public List<CampaignRestrictModel> CampaignRestrictAuditModel { get; set; }

    }
    
    public class SettingTargetOccurModel
    {
        public string SettingGroup { get; set; }
        public string Key { get; set; }
        public string Descr { get; set; }
    }
    public class SettingParticipateModeModel
    {
        public string SettingGroup { get; set; }
        public string Key { get; set; }
        public string Descr { get; set; }
    }
    public class SettingRewardChannelModel
    {
        public string SettingGroup { get; set; }
        public string Key { get; set; }
        public string Descr { get; set; }
    }
    public class SettingRestrictTypeRewardModel
    {
        public string SettingGroup { get; set; }
        public string Key { get; set; }
        public string Descr { get; set; }
    }
    public class SettingRestrictTypeAuditModel
    {
        public string SettingGroup { get; set; }
        public string Key { get; set; }
        public string Descr { get; set; }
    }

    public class SettingActivityModel
    {
        public int ActivityId { get; set; }
        public string _ActivityType { get; set; }
        public string ActivityTypeDescr { get; set; }
        public string Name { get; set; }
        public string Cfg_TargetOccur { get; set; }
        public string Cfg_ParticipateMode { get; set; }
        public string Cfg_RewardChannel { get; set; }
        public string Cfg_RewardRestrictType { get; set; }
        public string Cfg_AuditRestrictType { get; set; }
        public int Cfg_ParticipateFrequent { get; set; }
        public bool Cfg_IsStakable { get; set; }
        public bool Cfg_IsMultipleReward { get; set; }

    }

    public class SettingMemberListModel
    {
        public int MemberId { get; set; }
        public string LoginUsername { get; set; }
        //public string Status { get; set; }
    }

    public class SettingMemberGroupModel
    {
        public string MemberGroup { get; set; }
        public string Name { get; set; }
        //public bool IsActive { get; set; }
    }

    public class SettingMemberRankModel
    {
        public string MemberRank { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
    }

    public class SettingReferralRankModel
    {
        public string ReferralRank { get; set; }
        public string Name { get; set; }

    }

    public class SettingGameCategoryModel
    {
        public int GCategoryId { get; set; }
        public string Name { get; set; }

    }

    public class SettingGameVendorModel
    {
        public int GVendorId { get; set; }
        public string GameProviderName { get; set; }
        public string Name { get; set; }

    }

    public class SettingGameModel
    {
        public int GameId { get; set; }
        public string Name { get; set; }

    }

    public class SettingDistriMethodModel
    {
        public string SettingGroup { get; set; }
        public string Key { get; set; }
        public string Descr { get; set; }
    }

    public class SettingRewardMethodModel
    {
        public string SettingGroup { get; set; }
        public string Key { get; set; }
        public string Descr { get; set; }
    }

    public class RewardRowViewModel
    {
        public int CampaignId { get; set; }
        public int CRewardSeq { get; set; }
        public decimal AuditValue { get; set; }
        public string Pri_RewardMethod { get; set; }
        public string Pri_DistMethod { get; set; }
        public decimal Pri_RewardValue { get; set; }
        public decimal DistriCount { get; set; }
        public string Sec_RewardMethod { get; set; }
        public string Sec_DistMethod { get; set; }
        public decimal Sec_RewardValue { get; set; }
    }

    public class CampaignParticipateModel
    {
        public int CampaignId { get; set; }
        public string CParticipateKey { get; set; }
        public string CParticipateValue { get; set; }
    }

    public class CampaignRestrictModel
    {
        public int CampaignId { get; set; }
        public string Mode { get; set; }
        public long CRestrictId { get; set; }
    }

}