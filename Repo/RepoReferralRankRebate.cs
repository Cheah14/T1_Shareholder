using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using netcore6Project.Models;

namespace netcore6Project.Repo
{
    public class RepoReferralRankRebate : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }

        public List<ReferralRankRebateModel>GetReferralRankRebate(String referralRank)
        {
            string sQuery = "SELECT * FROM [vwBOffice_ReferralRankRebate] where ReferralRank =@ReferralRank";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                
                return connection.Query<ReferralRankRebateModel>(sQuery, new { ReferralRank = referralRank }).ToList();
            }
        }

        public int UpdateReferralRankRebate(string referralRank, int ProductId, Double L1_Rate, Double L2_Rate, Double L3_Rate, char L1__CommType, char L2__CommType,char L3__CommType, long LOGGING_UserId)
        {
            using(SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_ReferralRankRebateUpdate", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("ReferralRank", referralRank)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ProductId", ProductId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("L1_Rate", L1_Rate)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("L2_Rate", L2_Rate)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("L3_Rate", L3_Rate)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("L1__CommType", L1__CommType)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("L2__CommType", L2__CommType)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("L3__CommType", L3__CommType)).Direction = ParameterDirection.Input;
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