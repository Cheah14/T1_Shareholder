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
    public class RepoLanguage : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        public List<LanguageModel> GetAllLanguage()
        {
            string sQuery = "SELECT * FROM [vwBOffice_Language] ORDER BY [Priority] ASC";
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<LanguageModel>(sQuery).ToList();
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

        public LanguageModel GetLanguage(string language)
        {
            string sQuery = "SELECT * FROM [vwBOffice_Language] where [Language]=@Language";
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<LanguageModel>(sQuery, new { Language = language }).FirstOrDefault();
            }
        }

        public Int64 UpdateLanguage(LanguageModel language, long logging_id)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_LanguageUpdate]", conn);
            
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@Language", language.Language)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Name", language.Name)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Descr", language.Descr)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Priority", language.Priority)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsActive", language.IsActive)).Direction = ParameterDirection.Input;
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