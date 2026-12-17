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
    public class RepoGameVendor : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }

        public List<GameVendorModel> GetAllName()
        {
            string sQuery = "SELECT [Name] FROM [vwBOffice_GameVendor]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<GameVendorModel>(sQuery).ToList();
            }
        }
        public List<SettingModel> GetDisplayName()
        {
            string sQuery = "SELECT * FROM [vwBOffice_Setting] WHERE [SettingGroup] = 'DisplayMode'";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<SettingModel>(sQuery).ToList();
            }
        }
        public List<GameProviderModel> GetProviderName()
        {
            string sQuery = "SELECT [Name] FROM [_tbGameProvider] ";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<GameProviderModel>(sQuery).ToList();
            }
        }
        public int UpdateGameVendor(int g_vendor_id, string display_mode, int priority,  bool is_maintenance, bool is_active, long LOGGING_UserId)
        {
            using SqlConnection connection = new(base.Connection);
            connection.Open();
            using SqlCommand cmd = new("spBoffice_GameVendorUpdate", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("GVendorId", g_vendor_id)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("_DisplayMode", display_mode)).Direction = ParameterDirection.Input;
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