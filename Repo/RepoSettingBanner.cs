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
    public class RepoSettingBanner : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        public List<LanguageModel> GetAllLanguage()
        {
            string sQuery = "SELECT * FROM [_tbLanguage] WHERE [IsActive] = 1";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<LanguageModel>(sQuery).ToList();
            }
        }
        public List<StatusModel> GetAllStatus()
        {
            string sQuery = "SELECT * FROM [_tbStatus] WHERE [TableName] ='_tbSetting_Banner'";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<StatusModel>(sQuery).ToList();
            }
        }
        public SettingBannerModel GetSettingBannerById(int id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_SettingBanner] WHERE SettingBannerId=@SettingBannerId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<SettingBannerModel>(sQuery, new { SettingBannerId = id }).FirstOrDefault();
            }
        }

        public SettingBannerModel GetSettingBannerByLS(string language, int seq)
        {
            string sQuery = "SELECT [SettingBannerId] FROM [vwBOffice_SettingBanner] WHERE Language=@Language AND Seq=@Seq";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<SettingBannerModel>(sQuery, new { Language = language, Seq = seq }).FirstOrDefault();
            }
        }

        public Int64 UpdateSettingBanner(SettingBannerModel model, long logging_id)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_Setting_BannerUpdate]", conn);
            
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@Language", model.Language)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Seq", model.Seq)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ImageUrl", model.ImageUrl)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@RedirectUrl", model.RedirectUrl)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@DateBegin", model.DateBegin)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@DateEnd", model.DateEnd)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Status", model.Status)).Direction = ParameterDirection.Input;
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

        public Int64 InsertSettingBanner(SettingBannerModel model, long logging_id)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_Setting_BannerInsert]", conn);
            
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@Language", model.Language)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Seq", model.Seq)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ImageUrl", model.ImageUrl)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@RedirectUrl", model.RedirectUrl)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@DateBegin", model.DateBegin)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@DateEnd", model.DateEnd)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Status", model.Status)).Direction = ParameterDirection.Input;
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