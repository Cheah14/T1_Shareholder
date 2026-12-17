using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using netcore6Project.Models;

namespace netcore6Project.Repo
{
    public class RepoMemberRankRebate : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }

        public List<MemberRankRebateModel> GetMemberRankRebate(string member_rank)
        {
            string sQuery = "SELECT * FROM [vwBOffice_MemberRank_Rebate] where [MemberRank]=@MemberRank";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<MemberRankRebateModel>(sQuery, new { MemberRank = member_rank }).ToList();
            }
        }

        public int UpdateMemberRankRebate(string MemberRank, int mProductId, Decimal Rate, long LOGGING_UserId)
        {
            using(SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_MemberRankRebateUpdate", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("MemberRank", MemberRank)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("GCategoryId", mProductId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Rate", Rate)).Direction = ParameterDirection.Input;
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