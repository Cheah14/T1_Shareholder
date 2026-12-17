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
    public class RepoReferralList : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        public List<ReferralSettingModel> GetReferralSetting()
        {
            string sQuery = "SELECT * FROM [vwBOffice_ReferralRank]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<ReferralSettingModel>(sQuery).ToList();
            }
        }
        public ReferralListModel GetReferralMemberList(long memberId)
        {
            string sQuery = "SELECT * FROM [vwBOffice_ReferralDownLineList] WHERE [MemberId]=@MemberId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<ReferralListModel>(sQuery, new { MemberId = memberId }).FirstOrDefault();
            }
        }

        public ReferralListModel GetReferralTeamReportList(long memberId)
        {
            string sQuery = "SELECT * FROM [vwBOffice_ReferralTeamReport] WHERE [MemberId]=@MemberId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<ReferralListModel>(sQuery, new { MemberId = memberId }).FirstOrDefault();
            }
        }
        public ReferralListModel GetReferralTeamReport(long memberid)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                
                using (SqlCommand cmd = new SqlCommand("spBO_ReportReferralGroupStats", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MId", SqlDbType.Int) { Value = memberid });

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        ReferralListModel result = new ReferralListModel();
                        cmd.Parameters.Add(new SqlParameter("MId", memberid)).Direction = ParameterDirection.Input;
                        while (reader.Read())
                        {
                            result.RegisterPeople = Convert.ToInt32(reader["RegisterPeople"]);
                            result.DepositPeople = Convert.ToInt32(reader["DepositPeople"]);
                            result.WithdrawPeople = Convert.ToInt32(reader["WithdrawPeople"]);
                            result.DepositAmount = Convert.ToDecimal(reader["DepositAmount"]);
                            result.WithdrawAmount = Convert.ToDecimal(reader["WithdrawAmount"]);
                            result.Bonus = Convert.ToDecimal(reader["Bonus"]);
                            result.Rebate = Convert.ToDecimal(reader["Rebate"]);
                            result.GameWinning = Convert.ToDecimal(reader["GameWinning"]);
                            result.GameBetting = Convert.ToDecimal(reader["GameBetting"]);
                            result.GameProfitAndLoss = Convert.ToDecimal(reader["GameProfitAndLoss"]);
                        }
                        
                        return result;
                    }
                }
            }
        }

    }
}