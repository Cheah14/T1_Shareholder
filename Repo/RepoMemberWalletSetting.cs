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
    public class RepoMemberWalletSetting : BaseRepo
    {
        private string ErrorMessage { set; get; }
        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }

        public List<MemberWalletSettingModel> GetMemberWalletSetting()
        {
            string sQuery = "SELECT * FROM [vwBOffice_MemberWalletSetting]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<MemberWalletSettingModel>(sQuery).ToList();
            }
        }
        public List<MemberWalletSettingModel> GetMemberWalletBank()
        {
            string sQuery = "SELECT WBankId, Name FROM [vwBOffice_MemberWalletSetting]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<MemberWalletSettingModel>(sQuery).ToList();
            }
        }

        public MemberWalletSettingModel GetMemberWalletSettingDetail(int id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_MemberWalletSetting] WHERE [WBankId]=@WBankId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberWalletSettingModel>(sQuery, new { WBankId = id }).FirstOrDefault();
            }
        }
        public List<MemberWalletSettingModel> GetMemberWalletBankDetail()
        {
            string sQuery = "SELECT WBankId, Name FROM [vwBOffice_MemberWalletSetting]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<MemberWalletSettingModel>(sQuery).ToList();
            }
        }

        public List<MemberWalletSettingModel> GetBankName(int currencyid)
        {
            string sQuery = "SELECT WBankId, Name, IsActive FROM [_tbWalletBank] WHERE CurrencyId=@CurrencyId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<MemberWalletSettingModel>(sQuery, new {CurrencyId = currencyid}).ToList();
            }
        }

        public int UpdateMemberWalletSetting(int wbank_id, int country_id, string name, string descr, string fee_mode, decimal fee_value, decimal minwithdrawal, decimal maxwithdrawal, decimal mindeposit, decimal maxdeposit, bool verify_enable, string verify_url, bool is_active, int currency_id, long LOGGING_UserId)
        {
            using(SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_WalletBankSettingUpdate", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("WBankId", wbank_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("CountryId", country_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Name", name)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Descr", descr)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("FeeMode", fee_mode)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("FeeValue", fee_value)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MINWithdrawal", minwithdrawal)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MAXWithdrawal", maxwithdrawal)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MINDeposit", mindeposit)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MAXDeposit", maxdeposit)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("VerifyEnable", verify_enable)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("VerifyUrl", verify_url)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("IsActive", is_active)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("CurrencyId", currency_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", LOGGING_UserId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

                    cmd.ExecuteScalar();

                     ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                     return Int32.Parse(cmd.Parameters["@Id"].SqlValue.ToString());
                }
            }
        }

        public int InsertMemberWalletSetting(int wbank_id, string wallet_mode, int country_id, string name, string descr, string fee_mode, decimal fee_value, decimal minwithdrawal, decimal maxwithdrawal, decimal mindeposit, decimal maxdeposit, bool verify_enable, string verify_url, int priority, bool is_active, int currency_id, long LOGGING_UserId)
        {
            using(SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_WalletBankSettingInsert", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("WBankId", wbank_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("WalletMode", wallet_mode)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("CountryId", country_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Name", name)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Descr", descr)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("FeeMode", fee_mode)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("FeeValue", fee_value)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MINWithdrawal", minwithdrawal)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MAXWithdrawal", maxwithdrawal)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MINDeposit", mindeposit)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MAXDeposit", maxdeposit)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("VerifyEnable", verify_enable)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("VerifyUrl", verify_url)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Priority", priority)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("IsActive", is_active)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("CurrencyId", currency_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", LOGGING_UserId)).Direction = ParameterDirection.Input;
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