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
    public class RepoTransfer : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage{
            get { return ErrorMessage; }
        }
        public TransferModel GetTransferWithdraw(long trequest_id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_TransRequestWithdrawal] WHERE [TRequestId] = @TRequestId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<TransferModel>(sQuery, new { TRequestId = trequest_id }).FirstOrDefault();
            }
        }
        public TransferModel GetTransferDeposit(long trequest_id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_TransRequestDeposit] WHERE [TRequestId] = @TRequestId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<TransferModel>(sQuery, new { TRequestId = trequest_id }).FirstOrDefault();
            }
        }

        public Int64 UpdateTransferDeposit(int trequest_id, string status, string remark_verify, long LOGGING_UserId)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_TransRequestDeposit_Verify]", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("TRequestId", trequest_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Status", status)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Remark_Verify", remark_verify)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", LOGGING_UserId)).Direction = ParameterDirection.Input;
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
        public Int64 UpdateTransferWithdrawal(int trequest_id, string status, string remark_verify, long LOGGING_UserId)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_TransRequestWithdrawal_Verify]", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("TRequestId", trequest_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Status", status)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Remark_Verify", remark_verify)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", LOGGING_UserId)).Direction = ParameterDirection.Input;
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
}