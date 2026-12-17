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
    public class RepoCurrency : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        public List<CurrencyModel> GetCurrency()
        {
            string sQuery = "SELECT * FROM [_tbCurrency]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<CurrencyModel>(sQuery).ToList();
            }
        }
        public List<CurrencyModel> GetCurrencyStatus1()
        {
            string sQuery = "SELECT * FROM [_tbCurrency] WHERE [Isactive] = 1";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<CurrencyModel>(sQuery).ToList();
            }
        }
        public List<CurrencyModel> GetAllCurrency()
        {
            string sQuery = "SELECT * FROM [_tbCurrency]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<CurrencyModel>(sQuery).ToList();
            }
        }
        public List<CurrencyModel> GetBankCurrency()
        {
            string sQuery = "SELECT * FROM [_tbCurrency] WHERE [CurrencyId] <> 100 AND [CurrencyId] <> 101";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<CurrencyModel>(sQuery).ToList();
            }
        }
        public List<CurrencyModel> GetCurrencyName()
        {
            string sQuery = "SELECT CurrencyId, CurrencyName FROM [vwBOffice_BankManagementCurrencyName]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<CurrencyModel>(sQuery).ToList();
            }
        }
        public List<CurrencyModel>GetCurrencyId(int currencyid)
        {
            string sQuery = "SELECT * FROM [_tbCurrency] WHERE CurrencyId=@CurrencyId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<CurrencyModel>(sQuery, new {CurrencyId = currencyid}).ToList();
            }
        }

        public CurrencyModel GetCurrencybyId(int currencyid)
        {
            string sQuery = "SELECT * FROM [_tbCurrency] WHERE CurrencyId=@CurrencyId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<CurrencyModel>(sQuery, new { CurrencyId = currencyid }).FirstOrDefault();
            }
        }

        public Int64 UpdateCurrency(CurrencyModel currency, long logging_id)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_CurrencyUpdate]", conn);
            
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@CurrencyId", currency.CurrencyId)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Name", currency.Name)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Descr", currency.Descr)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@RateConvert", currency.RateConvert)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@RateBuyIn", currency.RateBuyIn)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@RateSellOut", currency.RateSellOut)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Priority", currency.Priority)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsActive", currency.IsActive)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ImageUrl", currency.ImageUrl)).Direction = ParameterDirection.Input;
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

        public Int64 InsertCurrency(CurrencyModel currency, long logging_id)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_CurrencyInsert]", conn);
            
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@Name", currency.Name)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Descr", currency.Descr)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@RateConvert", currency.RateConvert)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@RateBuyIn", currency.RateBuyIn)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@RateSellOut", currency.RateSellOut)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Priority", currency.Priority)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsActive", currency.IsActive)).Direction = ParameterDirection.Input;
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