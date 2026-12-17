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
    public class RepoMemberRank : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        public MemberRankModel GetMemberRank(string member_rank)
        {
            string sQuery = "SELECT * FROM [vwBOffice_MemberRank] where [MemberRank]=@MemberRank";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberRankModel>(sQuery, new { MemberRank = member_rank}).FirstOrDefault();
            }
        }
        public List<MemberRankModel> GetMemberRank()
        {
            string sQuery = "SELECT * FROM [vwBOffice_MemberRank]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<MemberRankModel>(sQuery).ToList();
            }
        }

        public Int64 UpdateMemberRank(MemberRankModel memberRank, long logging_id)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_MemberRankUpdate]", conn);
            
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@MemberRank", memberRank.MemberRank)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Name", memberRank.Name)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Descr", memberRank.Descr)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@LoyaltyPointRate", memberRank.LoyaltyPointRate)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Req_SelfDepositAmt", memberRank.Req_SelfDepositAmt)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Req_ReferralDepositAmt", memberRank.Req_ReferralDepositAmt)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Req_DownlineDepositAmt", memberRank.Req_DownlineDepositAmt)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Main_PeriodDurationDay", memberRank.Main_PeriodDurationDay)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Main_AccumulateDepositAmt", memberRank.Main_AccumulateDepositAmt)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Main_AccumulateTurnoverAmt", memberRank.Main_AccumulateTurnoverAmt)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Limit_DailyWithdrawCnt", memberRank.Limit_DailyWithdrawCnt)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Limit_DailyWithdrawAmt", memberRank.Limit_DailyWithdrawAmt)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Limit_RescueBonusAmt", memberRank.Limit_RescueBonusAmt)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Limit_BirthdayBonusAmt", memberRank.Limit_BirthdayBonusAmt)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Priority", memberRank.Priority)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsPermanent", memberRank.IsPermanent)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsActive", memberRank.IsActive)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@LOGGING_UserId", logging_id)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                cmd.ExecuteScalar();
            
                ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                Int64 Id = int.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                return Id;
            }
        }

        public decimal GetAgentPT(long memberId)
        {
            string sQuery = "SELECT [Agent_PT] FROM [vwBO_MemberAgent] WHERE [MemberId] = @MemberId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.QueryFirstOrDefault<decimal>(sQuery, new { MemberId = memberId });
            }
        }
    }
}