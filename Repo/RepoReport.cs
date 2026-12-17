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
    public class RepoReport : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        
        public Int64 UpdateAdjustPayout(long GCategoryId, long CurrencyId, DateTime SelectedDate, decimal PercentStake, decimal StakeAmount, decimal PercentExpense, decimal ExpensesAmount, decimal PercentPayout, decimal PayoutAmount, long userid)
        {
            using (SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_UpdateAdjustPayout]", conn);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@GCategoryId", GCategoryId)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@CurrencyId", CurrencyId)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@SelectedDate", SelectedDate)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@StakePercent", PercentStake)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@StakeAmount", StakeAmount)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ExpensesPercent", PercentExpense)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@ExpensesAmount", ExpensesAmount)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@PayoutPercent", PercentPayout)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@PayoutAmount", PayoutAmount)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@UserId", userid)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                cmd.ExecuteScalar();

                ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                Int64 Id = int.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                return Id;
            }
        }   
       

       public List<ModelReport> GetProfitDetail(long parentMemberId, DateTime dateFrom, DateTime dateEnd, int currencyId, long loggingMemberId)
       {
            var result = new List<ModelReport>();

            using (SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("[spBO_AdminProfitLossByCategory_Downlines]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@Parent_MemberId", parentMemberId));
                    cmd.Parameters.Add(new SqlParameter("@DateFrom", dateFrom));
                    cmd.Parameters.Add(new SqlParameter("@DateEnd", dateEnd));
                    cmd.Parameters.Add(new SqlParameter("@CurrencyId", currencyId));
                    cmd.Parameters.Add(new SqlParameter("@LOGGING_MemberId", loggingMemberId));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new ModelReport
                            {
                                MemberId = reader["MemberId"] != DBNull.Value ? Convert.ToInt64(reader["MemberId"]) : 0,
                                LoginUsername = reader["LoginUsername"] != DBNull.Value ? reader["LoginUsername"].ToString() : "",
                                Agent_PT = reader["Agent_PT"] != DBNull.Value ? Convert.ToDecimal(reader["Agent_PT"]) : 0,
                                StakeAmount = reader["StakeAmount"] != DBNull.Value ? Convert.ToDecimal(reader["StakeAmount"]) : 0,
                                PayoutAmount = reader["PayoutAmount"] != DBNull.Value ? Convert.ToDecimal(reader["PayoutAmount"]) : 0,
                                Gross = reader["Gross"] != DBNull.Value ? Convert.ToDecimal(reader["Gross"]) : 0,
                                ExpensesAmount = reader["ExpensesAmount"] != DBNull.Value ? Convert.ToDecimal(reader["ExpensesAmount"]) : 0,
                                Net = reader["Net"] != DBNull.Value ? Convert.ToDecimal(reader["Net"]) : 0,
                                PT_Amount = reader["PT_Amount"] != DBNull.Value ? Convert.ToDecimal(reader["PT_Amount"]) : 0
                            });
                        }
                    }
                }
            }

            return result;
        }

        public List<ModelReport> GetProfitDetailAgent(long parentMemberId, DateTime dateFrom, DateTime dateEnd, int currencyId, long loggingMemberId)
        {
            var result = new List<ModelReport>();

            using (SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("[spBO_AgentProfitLossByCategory_Downlines]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@Parent_MemberId", parentMemberId));
                    cmd.Parameters.Add(new SqlParameter("@DateFrom", dateFrom));
                    cmd.Parameters.Add(new SqlParameter("@DateEnd", dateEnd));
                    cmd.Parameters.Add(new SqlParameter("@CurrencyId", currencyId));
                    cmd.Parameters.Add(new SqlParameter("@LOGGING_MemberId", loggingMemberId));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new ModelReport
                            {
                                MemberId = reader["MemberId"] != DBNull.Value ? Convert.ToInt64(reader["MemberId"]) : 0,
                                LoginUsername = reader["LoginUsername"] != DBNull.Value ? reader["LoginUsername"].ToString() : "",
                                _Acctype = reader["_Acctype"] != DBNull.Value ? reader["_Acctype"].ToString() : "",
                                Agent_PT = reader["Agent_PT"] != DBNull.Value ? Convert.ToDecimal(reader["Agent_PT"]) : 0,
                                StakeAmount = reader["StakeAmount"] != DBNull.Value ? Convert.ToDecimal(reader["StakeAmount"]) : 0,
                                PayoutAmount = reader["PayoutAmount"] != DBNull.Value ? Convert.ToDecimal(reader["PayoutAmount"]) : 0,
                                Gross = reader["Gross"] != DBNull.Value ? Convert.ToDecimal(reader["Gross"]) : 0,
                                ExpensesAmount = reader["ExpensesAmount"] != DBNull.Value ? Convert.ToDecimal(reader["ExpensesAmount"]) : 0,
                                Net = reader["Net"] != DBNull.Value ? Convert.ToDecimal(reader["Net"]) : 0,
                                PT_Amount = reader["PT_Amount"] != DBNull.Value ? Convert.ToDecimal(reader["PT_Amount"]) : 0,
                                PT_Total = reader["PT_Total"] != DBNull.Value ? Convert.ToDecimal(reader["PT_Total"]) : 0,
                                Stake_Total = reader["Stake_Total"] != DBNull.Value ? Convert.ToDecimal(reader["Stake_Total"]) : 0,
                                
                               
                            });
                        }
                    }
                }
            }

            return result;
        }

        public List<ModelReportDetails> GetProfitDetailMember(long MemberId, DateTime dateFrom, DateTime dateEnd, int currencyId, long loggingMemberId)
        {
            var result = new List<ModelReportDetails>();

            using (SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("[spBO_AdminDirectDownline_ProfitLossByCategory]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@MemberId", MemberId));
                    cmd.Parameters.Add(new SqlParameter("@DateFrom", dateFrom));
                    cmd.Parameters.Add(new SqlParameter("@DateEnd", dateEnd));
                    cmd.Parameters.Add(new SqlParameter("@CurrencyId", currencyId));
                    cmd.Parameters.Add(new SqlParameter("@LOGGING_MemberId", loggingMemberId));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new ModelReportDetails
                            {
                                MemberId = reader["MemberId"] != DBNull.Value ? Convert.ToInt64(reader["MemberId"]) : 0,
                                LoginUsername = reader["LoginUsername"] != DBNull.Value ? reader["LoginUsername"].ToString() : "",
                                GCategoryId = reader["GCategoryId"] != DBNull.Value ? Convert.ToInt32(reader["GCategoryId"]) : 0,
                                CategoryName = reader["CategoryName"] != DBNull.Value ? reader["CategoryName"].ToString() : "",
                                Stake = reader["Stake"] != DBNull.Value ? Convert.ToDecimal(reader["Stake"]) : 0,
                                Payout = reader["Payout"] != DBNull.Value ? Convert.ToDecimal(reader["Payout"]) : 0,
                                Gross = reader["Gross"] != DBNull.Value ? Convert.ToDecimal(reader["Gross"]) : 0,
                                Expenses = reader["Expenses"] != DBNull.Value ? Convert.ToDecimal(reader["Expenses"]) : 0,
                                Net = reader["Net"] != DBNull.Value ? Convert.ToDecimal(reader["Net"]) : 0,
                                AgentPT = reader["AgentPT"] != DBNull.Value ? Convert.ToDecimal(reader["AgentPT"]) : 0,
                            });
                        }
                    }
                }
            }

            return result;
        }

        public List<ModelReportDetails> GetProfitDetailDetailsAgent(long MemberId, DateTime dateFrom, DateTime dateEnd, int currencyId, long loggingMemberId)
        {
            var result = new List<ModelReportDetails>();

            using (SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                //spBO_AgentProfitLossByCategory_MemberDetail
                using (SqlCommand cmd = new SqlCommand("[spBO_AgentProfitLossByCategory_MemberDetail]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@MemberId", MemberId));
                    cmd.Parameters.Add(new SqlParameter("@DateFrom", dateFrom));
                    cmd.Parameters.Add(new SqlParameter("@DateEnd", dateEnd));
                    cmd.Parameters.Add(new SqlParameter("@CurrencyId", currencyId));
                    cmd.Parameters.Add(new SqlParameter("@LOGGING_MemberId", loggingMemberId));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new ModelReportDetails
                            {
                                MemberId = reader["MemberId"] != DBNull.Value ? Convert.ToInt64(reader["MemberId"]) : 0,
                                LoginUsername = reader["LoginUsername"] != DBNull.Value ? reader["LoginUsername"].ToString() : "",
                                GCategoryId = reader["GCategoryId"] != DBNull.Value ? Convert.ToInt32(reader["GCategoryId"]) : 0,
                                CategoryName = reader["CategoryName"] != DBNull.Value ? reader["CategoryName"].ToString() : "",
                                Stake = reader["Stake"] != DBNull.Value ? Convert.ToDecimal(reader["Stake"]) : 0,
                                Payout = reader["Payout"] != DBNull.Value ? Convert.ToDecimal(reader["Payout"]) : 0,
                                Gross = reader["Gross"] != DBNull.Value ? Convert.ToDecimal(reader["Gross"]) : 0,
                                Expenses = reader["Expenses"] != DBNull.Value ? Convert.ToDecimal(reader["Expenses"]) : 0,
                                Net = reader["Net"] != DBNull.Value ? Convert.ToDecimal(reader["Net"]) : 0,
                            });
                        }
                    }
                }
            }

            return result;
        }


        public List<ReportListModel> GetProfitAndLoss(
            string fromDate ,
            string toDate ,
            int? currencyId,
            long userId )
        {
            var list = new List<ReportListModel>();

            using SqlConnection connection = new(base.Connection);
            connection.Open();
            using SqlCommand cmd = new("spBO_AgentProfitLossByCategory", connection);
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DateFrom", (object)fromDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DateEnd", (object)toDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CurrencyId", (object)currencyId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LOGGING_MemberId", (object)userId ?? DBNull.Value);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var report = new ReportListModel
                        {
                            GCategoryId = Convert.ToInt32(reader["GCategoryId"]),
                            Name = reader["Name"].ToString(),
                            TotalStake = reader["TotalStake"] != DBNull.Value ? Convert.ToDecimal(reader["TotalStake"]) : 0,
                            TotalValid = reader["TotalValid"] != DBNull.Value ? Convert.ToDecimal(reader["TotalValid"]) : 0,
                            TotalPayout = reader["TotalPayout"] != DBNull.Value ? Convert.ToDecimal(reader["TotalPayout"]) : 0,
                            Gross = reader["Gross"] != DBNull.Value ? Convert.ToDecimal(reader["Gross"]) : 0,
                            TotalExpenses = reader["TotalExpenses"] != DBNull.Value ? Convert.ToDecimal(reader["TotalExpenses"]) : 0,
                            Net = reader["Net"] != DBNull.Value ? Convert.ToDecimal(reader["Net"]) : 0,
                            Priority = Convert.ToInt32(reader["Priority"]),
                            UrlLogo = reader["UrlLogo"].ToString(),
                            ExpenseSUM = reader["ExpenseSUM"] != DBNull.Value ? Convert.ToDecimal(reader["ExpenseSUM"]) : 0,
                        };
                        list.Add(report);
                    }
                }
            }

            return list;
        }
 
 
    }
}