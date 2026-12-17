using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using netcore6Project.Models;

namespace netcore6Project.Repo
{
    public class RepoPromotion : BaseRepo
    {
        private string ErrorMessage { set; get; }
        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        public PromotionModel GetPromotionData(int CampaignId)
        {
            string sQuery = "SELECT * FROM [vwBO_PromotionListing] where [CampaignId]=@CampaignId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<PromotionModel>(sQuery, new { CampaignId = CampaignId }).FirstOrDefault();
            }
        }
        public List<SettingTargetOccurModel> GetSettingTargetOccurModel()
        {
            string sQuery = "SELECT * FROM [vwBO_SettingCampaign] WHERE [SettingGroup]='TargetOccur'";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingTargetOccurModel>(sQuery).ToList();
            }
        }
        public List<SettingParticipateModeModel> GetSettingParticipateModeModel()
        {
            string sQuery = "SELECT * FROM [vwBO_SettingCampaign] WHERE [SettingGroup]='ParticipateMode'";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingParticipateModeModel>(sQuery).ToList();
            }
        }
        public List<SettingRewardChannelModel> GetSettingRewardChannelModel()
        {
            string sQuery = "SELECT * FROM [vwBO_SettingCampaign] WHERE [SettingGroup]='RewardChannel'";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingRewardChannelModel>(sQuery).ToList();
            }
        }
        public List<SettingRestrictTypeRewardModel> GetSettingRestrictTypeRewardModel()
        {
            string sQuery = "SELECT * FROM [vwBO_SettingCampaign] WHERE [SettingGroup]='RestrictType'";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingRestrictTypeRewardModel>(sQuery).ToList();
            }
        }
        public List<SettingRestrictTypeAuditModel> GetSettingRestrictTypeAuditModel()
        {
            string sQuery = "SELECT * FROM [vwBO_SettingCampaign] WHERE [SettingGroup]='RestrictType'";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingRestrictTypeAuditModel>(sQuery).ToList();
            }
        }

        public List<SettingActivityModel> GetSettingActivity()
        {
            string sQuery = "SELECT * FROM [vwBO_SettingActivity]";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingActivityModel>(sQuery).ToList();
            }
        }

        public List<SettingMemberListModel> GetSettingMemberList()
        {
            string sQuery = "SELECT [MemberId], [LoginUsername] FROM [vwBOffice_Member]";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingMemberListModel>(sQuery).ToList();
            }
        }

        public List<SettingMemberGroupModel> GetSettingMemberGroup()
        {
            string sQuery = "SELECT [MemberGroup], [Name] FROM [vwBO_SettingMemberGroup]";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingMemberGroupModel>(sQuery).ToList();
            }
        }

        public List<SettingMemberRankModel> GetSettingMemberRank()
        {
            string sQuery = "SELECT [MemberRank], [Name] FROM [vwBOffice_MemberRank]";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingMemberRankModel>(sQuery).ToList();
            }
        }

        public List<SettingReferralRankModel> GetSettingReferralRank()
        {
            string sQuery = "SELECT [ReferralRank], [Name] FROM [vwBOffice_ReferralRank]";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingReferralRankModel>(sQuery).ToList();
            }
        }

        public List<SettingGameCategoryModel> GetSettingGameCategory()
        {
            string sQuery = "SELECT [GCategoryId], [Name] FROM [vwBOffice_GameCategory]";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingGameCategoryModel>(sQuery).ToList();
            }
        }

        public List<SettingGameVendorModel> GetSettingGameVendor()
        {
            string sQuery = "SELECT [GVendorId], [GameProviderName],[Name] FROM [vwBOffice_GameVendor]";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingGameVendorModel>(sQuery).ToList();
            }
        }

        public List<SettingGameModel> GetSettingGame()
        {
            string sQuery = "SELECT [GameId], [Name] FROM [vwBOffice_Game]";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingGameModel>(sQuery).ToList();
            }
        }
        
        public List<SettingDistriMethodModel> GetSettingDistriMethod()
        {
            string sQuery = "SELECT * FROM [vwBO_SettingCampaign] WHERE [SettingGroup]='DistriMethod'";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingDistriMethodModel>(sQuery).ToList();
            }
        }

        public List<SettingRewardMethodModel> GetSettingRewardMethod()
        {
            string sQuery = "SELECT * FROM [vwBO_SettingCampaign] WHERE [SettingGroup]='RewardMethod'";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingRewardMethodModel>(sQuery).ToList();
            }
        }

        public List<RewardRowViewModel> GetRewardRowsBtID(int id)
        {
            string sQuery = "SELECT * FROM [tbCampaign_Reward] WHERE [CampaignId]=@CampaignId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<RewardRowViewModel>(sQuery, new { CampaignId = id }).ToList();
            }
        }

        public List<CampaignParticipateModel> GetParticipateMember(int id)
        {
            string sQuery = "SELECT * FROM [tbCampaign_Participate] WHERE [CampaignId]=@CampaignId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<CampaignParticipateModel>(sQuery, new { CampaignId = id }).ToList();
            }
        }

        public List<CampaignParticipateModel> GetParticipateMemberGroup(int id)
        {
            string sQuery = "SELECT * FROM [tbCampaign_Participate] WHERE [CampaignId]=@CampaignId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<CampaignParticipateModel>(sQuery, new { CampaignId = id }).ToList();
            }
        }

        public List<CampaignParticipateModel> GetParticipateMemberRank(int id)
        {
            string sQuery = "SELECT * FROM [tbCampaign_Participate] WHERE [CampaignId]=@CampaignId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<CampaignParticipateModel>(sQuery, new { CampaignId = id }).ToList();
            }
        }

        public List<CampaignParticipateModel> GetParticipateReferralRank(int id)
        {
            string sQuery = "SELECT * FROM [tbCampaign_Participate] WHERE [CampaignId]=@CampaignId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<CampaignParticipateModel>(sQuery, new { CampaignId = id }).ToList();
            }
        }
        public List<CampaignRestrictModel> GetAllRestrict(int id)
        {
            string sQuery = "SELECT * FROM [tbCampaign_Restrict] WHERE [CampaignId]=@CampaignId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<CampaignRestrictModel>(sQuery, new { CampaignId = id }).ToList();
            }
        }

        public int InsertAnnouncementSetting(int message_id, string message_type, int member_id, DateTime date_publish, string language, string AllContent, string img_url, string status, long LOGGING_UserId)
        {
            using(SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_AnnouncementMaintenance", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("MessageId", message_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("_MessageType", message_type)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MemberId", member_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DatePublish", date_publish)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ImageUrl", img_url)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("AllContent", AllContent)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Status", status)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", LOGGING_UserId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    return Int32.Parse(cmd.Parameters["@Id"].SqlValue.ToString());
                    
                }
            }
        }

        public Int64 InsertPromotion(int ActivityId, string Name, string Descr, string HtmlBody, string ImageUrl, DateTime ValidBegin, DateTime ValidEnd, DateTime DisplayBegin, DateTime DisplayEnd, 
                                     string _TargetOccur, string _ParticipateMode, string _RewardChannel, string _RestrictType_Reward, string _RestrictType_Audit, Decimal TurnoverMultiplier, double MinimumExit,
                                     int ParticipateFrequent, bool IsStakable, int Priority, bool IsActive, long LOGGING_UserId)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBo_CampaignInsert]", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("ActivityId", ActivityId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Name", Name)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Descr", Descr)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("HtmlBody", HtmlBody)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ImageUrl", ImageUrl)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ValidBegin", ValidBegin)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ValidEnd", ValidEnd)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DisplayBegin", DisplayBegin)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DisplayEnd", DisplayEnd)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("_TargetOccur", _TargetOccur)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("_ParticipateMode", _ParticipateMode)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("_RewardChannel", _RewardChannel)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("_RestrictType_Reward", _RestrictType_Reward)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("_RestrictType_Audit", _RestrictType_Audit)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TurnoverMultiplier", TurnoverMultiplier)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MinimumExit", MinimumExit)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ParticipateFrequent", ParticipateFrequent)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("IsStakable", IsStakable)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Priority", Priority)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("IsActive", IsActive)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", LOGGING_UserId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    Int64 Id = int.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                    return Id;
                }
            }
        }
        public Int64 UpdatePromotion(long CampaignId, int ActivityId, string Name, string Descr, string HtmlBody, string ImageUrl, DateTime ValidBegin, DateTime ValidEnd, DateTime DisplayBegin, DateTime DisplayEnd, 
                                     string _TargetOccur, string _ParticipateMode, string _RewardChannel, string _RestrictType_Reward, string _RestrictType_Audit, Decimal TurnoverMultiplier, double MinimumExit,
                                     int ParticipateFrequent, bool IsStakable, int Priority, bool IsActive, long LOGGING_UserId)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBo_CampaignUpdate]", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("CampaignId", CampaignId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ActivityId", ActivityId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Name", Name)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Descr", Descr)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("HtmlBody", HtmlBody)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ImageUrl", ImageUrl)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ValidBegin", ValidBegin)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ValidEnd", ValidEnd)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DisplayBegin", DisplayBegin)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DisplayEnd", DisplayEnd)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("_TargetOccur", _TargetOccur)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("_ParticipateMode", _ParticipateMode)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("_RewardChannel", _RewardChannel)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("_RestrictType_Reward", _RestrictType_Reward)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("_RestrictType_Audit", _RestrictType_Audit)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TurnoverMultiplier", TurnoverMultiplier)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MinimumExit", MinimumExit)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ParticipateFrequent", ParticipateFrequent)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("IsStakable", IsStakable)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Priority", Priority)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("IsActive", IsActive)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", LOGGING_UserId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    Int64 Id = int.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                    return Id;
                }
            }
        }

        public Int64 UpdateCampaignReward(long CampaignId, int Seq, decimal AuditValue, decimal DistriCount, string RewardMethod, string DistriMethod, decimal Pri_RewardValue, string RewardMethod2, string DistriMethod2, decimal Sec_RewardValue)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBo_CampaignRewardUpdate]", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("CampaignId", CampaignId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("CRewardSeq", Seq)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("AuditValue", AuditValue)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DistriCount", DistriCount)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Pri_RewardMethod", RewardMethod)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Pri_DistMethod", DistriMethod)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Pri_RewardValue", Pri_RewardValue)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Sec_RewardMethod", RewardMethod2)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Sec_DistMethod", DistriMethod2)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Sec_RewardValue", Sec_RewardValue)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    Int64 Id = int.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                    return Id;
                }
            }
        }
        
        public Int64 UpdateMemberId(long CampaignId, string _ParticipateMode, long memberid)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBo_CampaignMemberUpdate]", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("CampaignId", CampaignId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Key", _ParticipateMode)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MemberId", memberid)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    Int64 Id = int.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                    return Id;
                }
            }
        }

        public Int64 UpdateMemberRank(long CampaignId, string _ParticipateMode, string memberrank)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBo_CampaignParticipateUpdate]", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("CampaignId", CampaignId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Key", _ParticipateMode)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Value", memberrank)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    Int64 Id = int.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                    return Id;
                }
            }
        }

        public Int64 UpdateMemberGroup(long CampaignId, string _ParticipateMode, string membergroup)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBo_CampaignParticipateUpdate]", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("CampaignId", CampaignId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Key", _ParticipateMode)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Value", membergroup)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    Int64 Id = int.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                    return Id;
                }
            }
        }

        public Int64 UpdateMemberReferralRank(long CampaignId, string _ParticipateMode, string referralrank)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBo_CampaignParticipateUpdate]", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("CampaignId", CampaignId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Key", _ParticipateMode)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Value", referralrank)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    Int64 Id = int.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                    return Id;
                }
            }
        }

        public Int64 UpdateRestrict(long CampaignId, string mode, int gamecategory)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBo_CampaignRestrictUpdate]", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("CampaignId", CampaignId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Mode", mode)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("RestrictId", gamecategory)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    Int64 Id = int.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                    return Id;
                }
            }
        }

        public Int64 DeleteExtraCampaign(long CampaignId)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBo_CampaignExtraDelete]", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("CampaignId", CampaignId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    Int64 Id = int.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                    return Id;
                }
            }
        }

    }
}