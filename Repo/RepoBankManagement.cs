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
    public class RepoBankManagement : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }

        public BankManagementModel GetBankManagement(int bankid)
        {
            string sQuery = "SELECT * FROM [vwBOffice_BankManagement] WHERE BankId=@BankId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<BankManagementModel>(sQuery, new {BankId = bankid}).FirstOrDefault();
            }
        }
        public List<BankManagementModel> GetBankName(int currencyid)
        {
            string sQuery = "SELECT WBankId , Name FROM [_tbWalletBank] WHERE CurrencyId=@CurrencyId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<BankManagementModel>(sQuery, new {CurrencyId = currencyid}).ToList();
            }
        }
        public List<BankManagementModel> GetCurrencyNameBank()
        {
            string sQuery = "SELECT CurrencyId, Name FROM [_tbWalletBank]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<BankManagementModel>(sQuery).ToList();
            }
        }

        public Int64 DeleteBankManagement(BankManagementModel bank, long logging_id)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_BankManagementDelete]", conn);
            
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@BankId", bank.BankId)).Direction = ParameterDirection.Input;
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

        public Int64 UpdateBankManagement(BankManagementModel model, long logging_id)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_BankManagementUpdate]", conn);
            
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@BankId", model.BankId)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@WBankId", model.WBankId)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@BankAccHolder", model.BankAccHolder)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@BankAccNo", model.BankAccNo)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Descr", model.Descr)).Direction = ParameterDirection.Input;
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

        public Int64 InsertBankManagement(BankManagementModel bank, long logging_id)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_BankManagementInsert]", conn);
            
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@BankId", bank.BankId)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@WBankId", bank.WBankId)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@BankAccHolder", bank.BankAccHolder)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@BankAccNo", bank.BankAccNo)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Descr", bank.Descr)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsActive", bank.IsActive)).Direction = ParameterDirection.Input;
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