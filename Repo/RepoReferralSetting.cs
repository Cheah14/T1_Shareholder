using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using netcore6Project.Models;

namespace netcore6Project.Repo
{
    public class RepoReferralSetting : BaseRepo
    {
        private string ErrorMessage { set; get; }
        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }

        public List<ReferralSettingModel> GetReferralSetting()
        {
            string sQuery = "SELECT * FROM [vwBOffice_ReferralRank]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<ReferralSettingModel>(sQuery).ToList();
            }
        }

        public ReferralSettingModel GetReferralSetting(String referralRank)
        {
            string sQuery = "SELECT * FROM [vwBOffice_ReferralRank] where ReferralRank =@ReferralRank";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<ReferralSettingModel>(sQuery, new { ReferralRank = referralRank }).FirstOrDefault();
            }
        }

        public List<SettingModel> GetCommTypeSetting()
        {
            string sQuery = "SELECT * FROM [vwBOffice_Setting] WHERE [SettingGroup]='CommType'";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingModel>(sQuery).ToList();
            }
        }
        public int UpdateReferralSetting(string ReferralRank, string name, string descr, int req_ReferralCnt, int req_DownlineCnt, bool req_ActiveAccountOnly, int priority, bool isActive, long LOGGING_UserId)
        {
            using(SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_ReferralRankUpdate", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("ReferralRank", ReferralRank)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Name", name)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Descr", descr)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Req_ReferralCnt", req_ReferralCnt)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Req_DownlineCnt", req_DownlineCnt)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Req_ActiveAccountOnly", req_ActiveAccountOnly)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Priority", priority)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("IsActive", isActive)).Direction = ParameterDirection.Input;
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

        public Int64 InsertReferralSetting(ReferralSettingModel referralsetting, long LOGGING_UserId)
        {
            using(SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_ReferralRankInsert", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("ReferralRank", referralsetting.ReferralRank)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Name", referralsetting.Name)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Descr", referralsetting.Descr)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Req_ReferralCnt", referralsetting.Req_ReferralCnt)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Req_DownlineCnt", referralsetting.Req_DownlineCnt)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Req_ActiveAccountOnly", referralsetting.Req_ActiveAccountOnly)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Priority", referralsetting.Priority)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("IsActive", referralsetting.IsActive)).Direction = ParameterDirection.Input;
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

    }
}