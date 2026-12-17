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
    public class RepoLuckySpin : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }

        public LuckySpinModel GetLuckySpin(int SpinId)
        {
            string sQuery = "SELECT * FROM [vwBO_PromoLuckySpinSetting] where [SpinId]=@SpinId";
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<LuckySpinModel>(sQuery, new { SpinId = SpinId }).FirstOrDefault();
            }
        }

        public Int64 UpdateLuckySpin(LuckySpinModel model, long logging_id)
        {
            using (SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_LuckySpinUpdate]", conn);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@SpinId", model.SpinId)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Seq", model.Seq)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@PrizeName", model.PrizeName)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@PrizeDescr", model.PrizeDescr)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@WinPercentage", model.WinPercentage)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ImageUrl", model.ImageUrl)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsActive", model.IsActive)).Direction = ParameterDirection.Input;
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