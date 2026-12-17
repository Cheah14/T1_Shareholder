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
    public class RepoGlobalReport : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        public GlobalReportModel GetTotalUSD(int basecurrency)
        {
            string sQuery = "SELECT * FROM [vwBOffice_TotalWalletBalance] WHERE [CurrencyId] = CurrencyId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<GlobalReportModel>(sQuery, new { CurrencyId = basecurrency }).FirstOrDefault();
            }
        }
        public List<GlobalReportModel> GetTotalWalletBal()
        {
            string sQuery = "SELECT * FROM [vwBOffice_TotalWalletBalance] WHERE [IsActive] = 1";
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<GlobalReportModel>(sQuery).ToList();
            }
        }
        public GlobalReportModel GetGlobalReport(int basecurrency)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                
                using (SqlCommand cmd = new SqlCommand("spBO_GlobalReport", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MFromDate", SqlDbType.DateTime) { Value = "1753-01-01" });
                    cmd.Parameters.Add(new SqlParameter("@MToDate", SqlDbType.DateTime) { Value = "9999-12-31" });
                    cmd.Parameters.Add(new SqlParameter("@MBaseCurrency", SqlDbType.Int) { Value = basecurrency });

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        GlobalReportModel result = new GlobalReportModel();
                        cmd.Parameters.Add(new SqlParameter("MFromDate", "1753-01-01")).Direction = ParameterDirection.Input;
                        cmd.Parameters.Add(new SqlParameter("MToDate", "9999-12-31")).Direction = ParameterDirection.Input;
                        cmd.Parameters.Add(new SqlParameter("MBaseCurrency", basecurrency)).Direction = ParameterDirection.Input;
                        while (reader.Read())
                        {
                            result.HistoryRegisterMember = Convert.ToInt32(reader["HistoryRegisterMember"]);
                            result.HistoryRealNameMember = Convert.ToInt32(reader["HistoryRealNameMember"]);
                            result.RegisterMember = Convert.ToInt32(reader["RegisterMember"]);
                            result.RealNameMember = Convert.ToInt32(reader["RealNameMember"]);
                            result.GameWinning = Convert.ToDecimal(reader["GameWinning"]);
                            result.GameBetting = Convert.ToDecimal(reader["GameBetting"]);
                            result.GameProfitAndLoss = Convert.ToDecimal(reader["GameProfitAndLoss"]);
                            result.GamePLRate = Convert.ToDecimal(reader["GamePLRate"]);
                            result.CryptoDeposit = Convert.ToDecimal(reader["CryptoDeposit"]);
                            result.CryptoWithdraw = Convert.ToDecimal(reader["CryptoWithdraw"]);
                            result.CryptoWithdrawFee = Convert.ToDecimal(reader["CryptoWithdrawFee"]);
                            result.CryptoDepositPeople = Convert.ToInt32(reader["CryptoDepositPeople"]);
                            result.CryptoWithdrawPoeple = Convert.ToInt32(reader["CryptoWithdrawPoeple"]);
                            result.BankDeposit = Convert.ToDecimal(reader["BankDeposit"]);
                            result.BankDepositPeople = Convert.ToInt32(reader["BankDepositPeople"]);
                            result.BankWithdraw = Convert.ToDecimal(reader["BankWithdraw"]);
                            result.BankWithdrawPeople = Convert.ToInt32(reader["BankWithdrawPeople"]);
                            result.FirstCharge = Convert.ToDecimal(reader["FirstCharge"]);
                            result.FirstChargePeople = Convert.ToInt32(reader["FirstChargePeople"]);
                            result.SecondCharge = Convert.ToDecimal(reader["SecondCharge"]);
                            result.SecondChargePeople = Convert.ToInt32(reader["SecondChargePeople"]);
                            result.ThirdCharge = Convert.ToDecimal(reader["ThirdCharge"]);
                            result.ThirdChargePeople = Convert.ToInt32(reader["ThirdChargePeople"]);
                            result.ManualIncrease = Convert.ToDecimal(reader["ManualIncrease"]);
                            result.ManualDecrease = Convert.ToDecimal(reader["ManualDecrease"]);
                            result.ManualIncreasePeople = Convert.ToInt32(reader["ManualIncreasePeople"]);
                            result.ManualDecreasePeople = Convert.ToInt32(reader["ManualDecreasePeople"]);
                            result.ActivityBonus = Convert.ToDecimal(reader["ActivityBonus"]);
                            result.ActivityBonusPeople = Convert.ToInt32(reader["ActivityBonusPeople"]);
                            result.Rebate = Convert.ToDecimal(reader["Rebate"]);
                            result.BaseCurrency = reader["BaseCurrency"].ToString();
                        }
                        return result;
                    }
                }
            }
        }

        public GlobalReportModel GetGlobalReportDate(DateTime fromDate, DateTime toDate, int basecurrency)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                
                using (SqlCommand cmd = new SqlCommand("spBO_GlobalReport", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MFromDate", SqlDbType.DateTime) { Value = fromDate });
                    cmd.Parameters.Add(new SqlParameter("@MToDate", SqlDbType.DateTime) { Value = toDate });
                    cmd.Parameters.Add(new SqlParameter("@MBaseCurrency", SqlDbType.Int) { Value = basecurrency });

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        GlobalReportModel result = new GlobalReportModel();
                        cmd.Parameters.Add(new SqlParameter("MFromDate", fromDate)).Direction = ParameterDirection.Input;
                        cmd.Parameters.Add(new SqlParameter("MToDate", toDate)).Direction = ParameterDirection.Input;
                        
                        while (reader.Read())
                        {
                            result.HistoryRegisterMember = Convert.ToInt32(reader["HistoryRegisterMember"]);
                            result.HistoryRealNameMember = Convert.ToInt32(reader["HistoryRealNameMember"]);
                            result.RegisterMember = Convert.ToInt32(reader["RegisterMember"]);
                            result.RealNameMember = Convert.ToInt32(reader["RealNameMember"]);
                            result.GameWinning = Convert.ToDecimal(reader["GameWinning"]);
                            result.GameBetting = Convert.ToDecimal(reader["GameBetting"]);
                            result.GameProfitAndLoss = Convert.ToDecimal(reader["GameProfitAndLoss"]);
                            result.GamePLRate = Convert.ToDecimal(reader["GamePLRate"]);
                            result.CryptoDeposit = Convert.ToDecimal(reader["CryptoDeposit"]);
                            result.CryptoWithdraw = Convert.ToDecimal(reader["CryptoWithdraw"]);
                            result.CryptoWithdrawFee = Convert.ToDecimal(reader["CryptoWithdrawFee"]);
                            result.CryptoDepositPeople = Convert.ToInt32(reader["CryptoDepositPeople"]);
                            result.CryptoWithdrawPoeple = Convert.ToInt32(reader["CryptoWithdrawPoeple"]);
                            result.BankDeposit = Convert.ToDecimal(reader["BankDeposit"]);
                            result.BankDepositPeople = Convert.ToInt32(reader["BankDepositPeople"]);
                            result.BankWithdraw = Convert.ToDecimal(reader["BankWithdraw"]);
                            result.BankWithdrawPeople = Convert.ToInt32(reader["BankWithdrawPeople"]);
                            result.FirstCharge = Convert.ToDecimal(reader["FirstCharge"]);
                            result.FirstChargePeople = Convert.ToInt32(reader["FirstChargePeople"]);
                            result.SecondCharge = Convert.ToDecimal(reader["SecondCharge"]);
                            result.SecondChargePeople = Convert.ToInt32(reader["SecondChargePeople"]);
                            result.ThirdCharge = Convert.ToDecimal(reader["ThirdCharge"]);
                            result.ThirdChargePeople = Convert.ToInt32(reader["ThirdChargePeople"]);
                            result.ManualIncrease = Convert.ToDecimal(reader["ManualIncrease"]);
                            result.ManualDecrease = Convert.ToDecimal(reader["ManualDecrease"]);
                            result.ManualIncreasePeople = Convert.ToInt32(reader["ManualIncreasePeople"]);
                            result.ManualDecreasePeople = Convert.ToInt32(reader["ManualDecreasePeople"]);
                            result.ActivityBonus = Convert.ToDecimal(reader["ActivityBonus"]);
                            result.ActivityBonusPeople = Convert.ToInt32(reader["ActivityBonusPeople"]);
                            result.Rebate = Convert.ToDecimal(reader["Rebate"]);
                            result.BaseCurrency = reader["BaseCurrency"].ToString();
                        }
                        return result;
                    }
                }
            }
        }
    }
}