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
    public class RepoManualTransfer : BaseRepo
    {
        private string ErrorMessage { set; get; }
        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }

        public List <MemberModel> GetUsername()
        {
            string sQuery = "SELECT TOP 30 [MemberId],[LoginUsername] FROM [vwBOffice_Member]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberModel>(sQuery).ToList();
            }
        }
        public List <MemberModel> GetUsername2(string searchQuery)
        {
            string sQuery = "SELECT TOP 30 [MemberId],[LoginUsername] FROM [vwBOffice_Member] WHERE [LoginUsername] LIKE @SearchQuery";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                searchQuery = "%" + searchQuery + "%"; 
                return connection.Query<MemberModel>(sQuery, new { SearchQuery = searchQuery }).ToList();
            }
        }
        public int InsertManualTransfer(int memberid, int currencyid, decimal amount, string remark, long LOGGING_UserId)
        {
            using(SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBO_TransTransfer", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("MemberId", memberid)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("CurrencyId", currencyid)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Value", amount)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Remark", remark)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", LOGGING_UserId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    return Int32.Parse(cmd.Parameters["@Id"].SqlValue.ToString());
                }
            }
        }

    }
}