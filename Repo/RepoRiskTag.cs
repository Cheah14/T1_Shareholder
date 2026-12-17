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
    public class RepoRiskTag : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        public List<RiskTagMainModel> GetAllLanguage()
        {
            string sQuery = "SELECT * FROM [vwBOffice_Language] ORDER BY [Priority] ASC";
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<RiskTagMainModel>(sQuery).ToList();
            }
        }
        public List<LanguageModel> GetLanguage()
        {
            string sQuery = "SELECT * FROM [vwBOffice_Language] WHERE [IsActive] = '1' ORDER BY [Priority] ASC";
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<LanguageModel>(sQuery).ToList();
            }
        }
        public List<LanguageModel> GetLanguageCondition()
        {
            string sQuery = "SELECT * FROM [vwBOffice_Language]";
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<LanguageModel>(sQuery).ToList();
            }
        }

        public RiskTagMainModel GetRiskTag(string risktag)
        {
            string sQuery = "SELECT * FROM [vwBOffice_RiskTag] where [RiskTag]=@RiskTag";
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<RiskTagMainModel>(sQuery, new { RiskTag = risktag }).FirstOrDefault();
            }
        }

        public Int64 UpdateRiskTag(RiskTagMainModel model, long logging_id)
        {
            using (SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_RiskTagUpdate]", conn);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@RiskTag", model.RiskTag)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Name", model.Name)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Descr", model.Descr)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Priority", model.Priority)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ColorHex", model.ColorHex)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsDenySignup", model.IsDenySignup)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsDenySignin", model.IsDenySignin)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsDenyDeposit", model.IsDenyDeposit)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsDenyWithdraw", model.IsDenyWithdraw)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsDenyTransfer", model.IsDenyTransfer)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsDenyConvert", model.IsDenyConvert)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsDenyGame", model.IsDenyGame)).Direction = ParameterDirection.Input;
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
        
        public Int64 InsertRiskTag(RiskTagMainModel model, long logging_id)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_RiskTagInsert]", conn);
            
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@RiskTag", model.RiskTag)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Name", model.Name)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Descr", model.Descr)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Priority", model.Priority)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ColorHex", model.ColorHex)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsDenySignup", model.IsDenySignup)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsDenySignin", model.IsDenySignin)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsDenyDeposit", model.IsDenyDeposit)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsDenyWithdraw", model.IsDenyWithdraw)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsDenyTransfer", model.IsDenyTransfer)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsDenyConvert", model.IsDenyConvert)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsDenyGame", model.IsDenyGame)).Direction = ParameterDirection.Input;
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