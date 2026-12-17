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
    public class RepoGame : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }

        public List<GameModel> GetAllName()
        {
            string sQuery = "SELECT [Name] FROM [vwBOffice_Game]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<GameModel>(sQuery).ToList();
            }
        }
        public List<GameVendorModel> GetVendorName()
        {
            string sQuery = "SELECT [Name] FROM [vwBOffice_GameVendor]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<GameVendorModel>(sQuery).ToList();
            }
        }
        public int UpdateGame(int game_id, int priority, bool is_maintenance, bool is_active, long LOGGING_UserId)
        {
            using SqlConnection connection = new(base.Connection);
            connection.Open();
            using SqlCommand cmd = new("spBoffice_GameUpdate", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("GameId", game_id)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("Priority", priority)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("IsMaintenance", is_maintenance)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("IsActive", is_active)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", LOGGING_UserId)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
            cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
            cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

            cmd.ExecuteScalar();

            ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString() ?? "";
            return Int32.Parse(cmd.Parameters["@Id"].SqlValue.ToString());
        }
    }
}