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
    public class RepoGameCategory : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }

        public List<GameCategoryModel> GetAllName()
        {
            string sQuery = "SELECT [Name] FROM [vwBOffice_GameCategory]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<GameCategoryModel>(sQuery).ToList();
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
        public int UpdateGameCategory(int g_game_id, int priority, string display_mode, decimal transferlimit, bool is_active, decimal AvgPayRatioPercent, decimal AvgExpRatioPercent, long LOGGING_UserId)
        {
            using SqlConnection connection = new(base.Connection);
            connection.Open();
            //spBo_AdjustBalance
            using SqlCommand cmd = new("spBoffice_GameCategoryUpdate", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("GCategoryId", g_game_id)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("Priority", priority)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("_DisplayMode", display_mode)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("TransferLimit", transferlimit)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("AvgPayRatio", AvgPayRatioPercent)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("AvgExpRatio", AvgExpRatioPercent)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("IsActive", is_active)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", LOGGING_UserId)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
            cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
            cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

            cmd.ExecuteScalar();

            ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString() ?? "";
            return Int32.Parse(cmd.Parameters["@Id"].SqlValue.ToString());
        }

        public List<GameCategoryModel> GetAllName2()
        {
            string sQuery = "SELECT * FROM [_tbGameCategory] WHERE [IsActive] = 1 ORDER BY [Priority] ASC";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<GameCategoryModel>(sQuery).ToList();
            }
        }

        public List<MemberPackageModel> GetMemberPackage(long member_id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_MemberPackage] where [MemberId]=@MemberId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberPackageModel>(sQuery, new { MemberId = member_id}).ToList();
            }
        }
    }
}