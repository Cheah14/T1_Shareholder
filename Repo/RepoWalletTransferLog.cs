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
    public class RepoWalletTransferLog : BaseRepo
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
        
        public List<WalletTransferLogListModel> GetWalletTransfer(
            string sendername ,
            string receivedname ,
            string fromDate ,
            string toDate,
            long? currentUserId )
        {
            var list = new List<WalletTransferLogListModel>();

            using SqlConnection connection = new(base.Connection);
            connection.Open();
            using SqlCommand cmd = new("spBO_ReportWalletTransfer", connection);
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@SenderUsername", (object)sendername ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ReceiverUsername", (object)receivedname ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DateBegin", (object)fromDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DateEnd", (object)toDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LOGGING_MemberId", (object)currentUserId ?? DBNull.Value);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var wallet = new WalletTransferLogListModel
                        {

                            TransId = Convert.ToInt32(reader["TransId"]),
                            DateCreate = reader["DateCreate"] != DBNull.Value ? (DateTime?)reader["DateCreate"] : null,
                            TransTypeDescr = reader["TransTypeDescr"].ToString(),
                            CurrencyName = reader["CurrencyName"].ToString(),
                            Amount = reader["Amount"] != DBNull.Value ? Convert.ToDecimal(reader["Amount"]) : 0,
                            SenderMobileNo = reader["SenderMobileNo"].ToString(),
                            SenderAccTypeDescr = reader["SenderAccTypeDescr"].ToString(),
                            SenderBalBefore = reader["SenderBalBefore"] != DBNull.Value ? Convert.ToDecimal(reader["SenderBalBefore"]) : 0,
                            SenderBalAfter = reader["SenderBalAfter"] != DBNull.Value ? Convert.ToDecimal(reader["SenderBalAfter"]) : 0,
                            ReceiverMobileNo = reader["ReceiverMobileNo"].ToString(),
                            ReceiverAccTypeDescr = reader["ReceiverAccTypeDescr"].ToString(),
                            ReceiverBalBefore = reader["ReceiverBalBefore"] != DBNull.Value ? Convert.ToDecimal(reader["ReceiverBalBefore"]) : 0,
                            ReceiverBalAfter = reader["ReceiverBalAfter"] != DBNull.Value ? Convert.ToDecimal(reader["ReceiverBalAfter"]) : 0,

                        };
                        list.Add(wallet);
                    }
                }
            }

            return list;
        }



    }
}