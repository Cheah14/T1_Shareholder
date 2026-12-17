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
    public class RepoWalletManagement : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage{
            get { return ErrorMessage; }
        }

        // public List<WalletManagementModel> GetTrans(long LOGGING_Id)
        // {
        //     string sQuery = "SELECT * FROM [vwBO_TransInfo] WHERE MerchantId = " + LOGGING_Id;
            
        //     using (SqlConnection connection = new SqlConnection(base.Connection))
        //     { 
        //         return connection.Query<WalletManagementModel>(sQuery).ToList();
        //     }
        // } 

        public List<transStatusModel> GetStatusForFilter()
        {
            string sQuery = "SELECT * FROM [vwBO_ManualStatus]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            { 
                return connection.Query<transStatusModel>(sQuery).ToList();
            }
        } 
        public List<transStatusModel> GetStatus()
        {
            string sQuery = "SELECT * FROM [_tbStatus] WHERE TableName = 'tbTrans'";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            { 
                return connection.Query<transStatusModel>(sQuery).ToList();
            }
        } 

        public List<DepositStatusModel> GetAllDepositStatus()
        {
            string sQuery = "SELECT * FROM [_tbStatus] WHERE TableName = 'tbTrans_RequestDeposit'";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            { 
                return connection.Query<DepositStatusModel>(sQuery).ToList();
            }
        } 
        public List<DepositCurrencyModel> GetAllDepositCurrency()
        {
            string sQuery = "SELECT * FROM [_tbCurrency] WHERE [IsActive] = '1'";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            { 
                return connection.Query<DepositCurrencyModel>(sQuery).ToList();
            }
        } 

        public WalletManagementModel GetDepositDetail(long LOGGING_Id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_TransRequestDeposit] WHERE TransId = @TRequestId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<WalletManagementModel>(sQuery, new { TRequestId = LOGGING_Id }).FirstOrDefault();
            }
        }
        public WalletManagementModel GetWithdrawDetail(long LOGGING_Id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_TransRequestWithdrawal] WHERE TRequestId = @TRequestId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<WalletManagementModel>(sQuery, new { TRequestId = LOGGING_Id }).FirstOrDefault();
            }
        }
        public WalletManagementModel GetWithdrawDetail2(long LOGGING_Id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_TransRequestWithdrawal] WHERE TransId = @TRequestId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<WalletManagementModel>(sQuery, new { TRequestId = LOGGING_Id }).FirstOrDefault();
            }
        }

        // public List<CurrencyRateModel> GetCurrencyCode(long merchant_id)
        // {
        //     string sQuery = "SELECT * FROM [vwBO_ManualMerchantCurrency] WHERE MerchantId = @MerchantId";
            
        //     using (SqlConnection connection = new SqlConnection(base.Connection))
        //     { 
        //         return connection.Query<CurrencyRateModel>(sQuery, new{ MerchantId = merchant_id}).ToList();
        //     }
        // }
        // public List<CurrencyRateModel> GetCurrencyCodeByCurrencyId(long merchant_id, int currency_id)
        // {
        //     string sQuery = "SELECT * FROM [vwBO_ManualMerchantCurrency] WHERE MerchantId = @MerchantId AND [CurrencyId] = @CurrencyId";
            
        //     using (SqlConnection connection = new SqlConnection(base.Connection))
        //     { 
        //         return connection.Query<CurrencyRateModel>(sQuery, new{ MerchantId = merchant_id, CurrencyId = currency_id }).ToList();
        //     }
        // }
        // public List<WalletAddDepositWithdrawModel> GetVChannelIdList(long merchant_id)
        // {
        //     string sQuery = "SELECT * FROM [vwBO_ManualChannelSetting] WHERE MerchantId = @MerchantId ";
            
        //     using (SqlConnection connection = new SqlConnection(base.Connection))
        //     { 
        //         return connection.Query<WalletAddDepositWithdrawModel>(sQuery, new{ MerchantId = merchant_id}).ToList();
        //     }
        // }

        // public List<WalletAddDepositWithdrawModel> GetVChannelIdListCountry(long merchant_id, List<int> countryIds)
        // {
        //     string sQuery = "SELECT * FROM [vwBO_ManualChannelSetting] WHERE MerchantId = @MerchantId AND CountryId IN @CountryIds";
            
        //     using (SqlConnection connection = new SqlConnection(base.Connection))
        //     { 
        //         return connection.Query<WalletAddDepositWithdrawModel>(sQuery, new{ MerchantId = merchant_id, CountryIds = countryIds }).ToList();
        //     }
        // }
        // public List<WalletAddDepositWithdrawModel> GetVSettingIdList()
        // {
        //     string sQuery = "SELECT * FROM [vwBO_ManualChannelConfig]";
            
        //     using (SqlConnection connection = new SqlConnection(base.Connection))
        //     { 
        //         return connection.Query<WalletAddDepositWithdrawModel>(sQuery).ToList();
        //     }
        // }

        public Int64 ManualAddReceipt(int merchantId, long vSettingId, string orderNo, string description, char mode, char channelType, int currencyId, decimal amount, string accountNo, string accountName, string uploadUrl, string remoteAG, string remoteIP, string remoteFP, long logging_id){

            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                using SqlCommand cmd = new("[spBO_TransRequest_USDT_OUT]", conn);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@MerchantId", merchantId)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@VSettingId", vSettingId)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@OrderNo", orderNo)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Description", description ?? "")).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Mode", mode)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ChannelType", channelType)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@CurrencyId", currencyId)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Amount", amount)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@AccountNo", accountNo)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@AccountName", accountName ?? "")).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@UploadUrl", uploadUrl ?? "")).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@RemoteAG", remoteAG)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@RemoteIP", remoteIP)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@RemoteFP", remoteFP)).Direction = ParameterDirection.Input;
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

        // public WalletAddDepositWithdrawModel GetOrderInfo(long order_id){
        //     string sQuery = "SELECT * FROM [vwBO_TransInfo] WHERE OrderId = @Order_id";

        //     using (SqlConnection connection = new SqlConnection(base.Connection))
        //     { 
        //         return connection.Query<WalletAddDepositWithdrawModel>(sQuery, new{Order_id = order_id}).FirstOrDefault();
        //     }
        // }

        public Int64 UpdateMerchantStatus(char mode, long transid, char status, string remark, long logging_userid)
        {
            using (SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                using SqlCommand cmd = new("[spBO_TransResponse]", conn);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@Mode", mode)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@TransId", transid)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Status", status)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Remark", remark)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@LOGGING_UserId", logging_userid)).Direction = ParameterDirection.Input;

                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                cmd.ExecuteScalar();


                ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                Int64 Id = int.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                return Id;
            }

        }
        
        public Int64 UpdateDepositStatus (long id, string status, string remark, long logging_userid)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                using SqlCommand cmd = new("[spBoffice_TransRequestDeposit_Verify]", conn);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@TRequestId", id)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Status", status)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Remark_Verify", remark)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@LOGGING_UserId", logging_userid)).Direction = ParameterDirection.Input;
                
                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                cmd.ExecuteScalar();
            
            
                ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                Int64 Id = int.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                return Id;
            }

        }

        public Int64 UpdateDepositStatusTrans (long transid, string status, long logging_userid)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                using SqlCommand cmd = new("[spBoffice_TransRequestDeposit_Verify_Trans]", conn);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@TransId", transid)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Status", status)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@LOGGING_UserId", logging_userid)).Direction = ParameterDirection.Input;
                
                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                cmd.ExecuteScalar();
            
            
                ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                Int64 Id = int.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                return Id;
            }

        }

        public Int64 UpdateWithdrawStatus (long id, string status, string remark, long logging_userid)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                using SqlCommand cmd = new("[spBoffice_TransRequestWithdrawal_Verify]", conn);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@TRequestId", id)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Status", status)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Remark_Verify", remark)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@LOGGING_UserId", logging_userid)).Direction = ParameterDirection.Input;
                
                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                cmd.ExecuteScalar();
            
            
                ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                Int64 Id = int.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                return Id;
            }

        }

        public string GetTranscode(string OrderNoOrError)
        {
            string sQuery = "SELECT [TransCode] FROM [tbTrans] WHERE OrderRefNo = @OrderRefNo";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<string>(sQuery, new { OrderRefNo = OrderNoOrError }).FirstOrDefault();
            }
        }

        public Int64 UpdateWithdrawtransCode (long id, string transcode, long logging_userid)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                using SqlCommand cmd = new("[spBoffice_TransRequestWithdrawal_UpdateTransCode]", conn);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@TRequestId", id)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ExtTransCode", transcode)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@LOGGING_UserId", logging_userid)).Direction = ParameterDirection.Input;
                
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