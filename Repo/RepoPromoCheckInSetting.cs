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
    public class RepoPromoCheckInSetting : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }

        public List<SettingModel> GetSettingList()
        {
            string sQuery = "SELECT * FROM [vwBOffice_Setting_RewardMethod]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingModel>(sQuery).ToList();
            }
        }

        public PromoCheckInSettingModel GetPromoCheckIn(int DayNumber)
        {
            string sQuery = "SELECT * FROM [vwBO_PromoCheckInSetting] where [DayNumber]=@DayNumber";
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<PromoCheckInSettingModel>(sQuery, new { DayNumber = DayNumber }).FirstOrDefault();
            }
        }

        public Int64 UpdatePromoCheckIn(PromoCheckInSettingModel model, long logging_id)
        {
            using (SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_PromoCheckInSettingUpdate]", conn);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@DayNumber", model.DayNumber)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@RewardMethod", model.RewardMethod)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@RewardValue", model.RewardValue)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@GiftName", model.GiftName)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ImageUrl", model.ImageUrl)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Descr", model.Descr)).Direction = ParameterDirection.Input;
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