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
    public class RepoAdjustmentCreditReport : BaseRepo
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
        
        public List<AgentAdjustmentCreditListModel> GetCreditTransaction(
            string fromDate ,
            string toDate,
            long? currentUserId )
        {
            var list = new List<AgentAdjustmentCreditListModel>();

            using SqlConnection connection = new(base.Connection);
            connection.Open();
            using SqlCommand cmd = new("spBO_AgentCreditTransaction", connection);
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DateBegin", (object)fromDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DateEnd", (object)toDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LOGGING_MemberId", (object)currentUserId ?? DBNull.Value);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var wallet = new AgentAdjustmentCreditListModel
                        {

                            TransId = Convert.ToInt64(reader["TransId"]),
                            DateCreate = reader["DateCreate"] != DBNull.Value ? (DateTime?)reader["DateCreate"] : null,
                            TransTypeDescr = reader["TransTypeDescr"].ToString(),
                            Description = reader["Description"].ToString(),
                            Amount = reader["Amount"] != DBNull.Value ? Convert.ToDecimal(reader["Amount"]) : 0,
                            Credit = reader["Credit"] != DBNull.Value ? Convert.ToDecimal(reader["Credit"]) : 0,
                            Debit = reader["Debit"] != DBNull.Value ? Convert.ToDecimal(reader["Debit"]) : 0,
                            MemberId = Convert.ToInt64(reader["MemberId"]),
                            LoginUsername = reader["LoginUsername"].ToString(),

                        };
                        list.Add(wallet);
                    }
                }
            }

            return list;
        }



    }
}