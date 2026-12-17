using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using netcore6Project.Models;

namespace netcore6Project.Repo
{
    public class RepoGamePayout : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }

        public List<GamePayoutModel>GetGamePayout(int iGameId)
        {
            string sQuery = "SELECT * FROM [vwBOffice_igGamePayout] where IGameId =@IGameId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                
                return connection.Query<GamePayoutModel>(sQuery, new { IGameId = iGameId }).ToList();
             
            }
        }

        public int UpdateGamePayout(int IGPayoutId, decimal Rate, bool Status, long logging_id)
        {
            using(SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_GamePayoutUpdate", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("IGPayoutId", IGPayoutId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Rate", Rate)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("IsActive", Status)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", logging_id)).Direction = ParameterDirection.Input;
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