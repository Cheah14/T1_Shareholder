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
    public class RepoGameProvider : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }

        public List<GameProviderListModel> GetAllGameProviderList()
        {
            string sQuery = "SELECT [code], [Name] FROM [_tbGameProvider] WHERE [IsActive]='1'";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<GameProviderListModel>(sQuery).ToList();
            }
        }

        public int UpdateGameProvider(int GVendorId, string vendor_code, bool is_Maintenance, bool is_active, long LOGGING_UserId)
        {
            using SqlConnection connection = new(base.Connection);
            connection.Open();
            //spBo_AdjustBalance
            using SqlCommand cmd = new("spBo_GameProviderUpdate", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("GVendorId", GVendorId)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("VendorCode", vendor_code)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("IsMaintenance", is_Maintenance)).Direction = ParameterDirection.Input;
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