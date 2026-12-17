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
    public class RepoSiteSetting : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        public SiteSettingModel GetSiteSetting()
        {
            string sQuery = "SELECT * FROM [vwBOffice_SiteSetting]";
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SiteSettingModel>(sQuery).FirstOrDefault();
            }
        }
        public Int64 UpdateSiteSetting(SiteSettingModel model, long logging_id)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_SiteSettingUpdate]", conn);
            
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@CustomerServiceLink", model.CustomerServiceLink)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@FrontendRemark", model.FrontendRemark)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@FrontendStartDate", model.FrontendStartDate)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@FrontendEndDate", model.FrontendEndDate)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@FrontendStatus", model.FrontendStatus)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ShortcutIcon_1_Type", model.ShortcutIcon_1_Type)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ShortcutIcon_1_Content", model.ShortcutIcon_1_Content)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ShortcutIcon_1_Status", model.ShortcutIcon_1_Status)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ShortcutIcon_1_ImageUrl", model.ShortcutIcon_1_ImageUrl)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ShortcutIcon_2_Type", model.ShortcutIcon_2_Type)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ShortcutIcon_2_Content", model.ShortcutIcon_2_Content)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ShortcutIcon_2_Status", model.ShortcutIcon_2_Status)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ShortcutIcon_2_ImageUrl", model.ShortcutIcon_2_ImageUrl)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ShortcutIcon_3_Type", model.ShortcutIcon_3_Type)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ShortcutIcon_3_Content", model.ShortcutIcon_3_Content)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ShortcutIcon_3_Status", model.ShortcutIcon_3_Status)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ShortcutIcon_3_ImageUrl", model.ShortcutIcon_3_ImageUrl)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@BackendRemark", model.BackendRemark)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@BackendStartDate", model.BackendStartDate)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@BackendEndDate", model.BackendEndDate)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@BackendStatus", model.BackendStatus)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@LiveChatWhatappLink_Day", model.LiveChatWhatappLink_Day)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@LiveChatWhatappLink_Night", model.LiveChatWhatappLink_Night)).Direction = ParameterDirection.Input;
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
    }
}