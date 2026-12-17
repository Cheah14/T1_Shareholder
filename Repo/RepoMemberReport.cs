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
    public class RepoMemberReport : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }

        public List <MemberModel> GetUsernameByParent(long id)
        {
            string sQuery = "SELECT TOP 20 [MemberId],[LoginUsername] FROM [vwBOffice_Member] WHERE [MemberId_Parent]=@id";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberModel>(sQuery, new { id = id }).ToList();
            }
        }
        public List <MemberModel> GetUsernameByParentAll(string searchQuery)
        {
            string sQuery = "SELECT TOP 20 [MemberId],[LoginUsername] FROM [vwBOffice_MemberALL] WHERE [LoginUsername] LIKE @SearchQuery";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                searchQuery = "%" + searchQuery + "%"; 
                return connection.Query<MemberModel>(sQuery, new { SearchQuery = searchQuery }).ToList();
            }
        }

        public List <MemberModel> GetUsername2ByParent(long id, string searchQuery)
        {
            string sQuery = "SELECT TOP 20 [MemberId],[LoginUsername] FROM [vwBOffice_Member] WHERE [MemberId_Parent]=@id AND [LoginUsername] LIKE @SearchQuery";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                searchQuery = "%" + searchQuery + "%"; 
                return connection.Query<MemberModel>(sQuery, new { id = id, SearchQuery = searchQuery }).ToList();
            }
        }

        public List <MemberModel> GetUsername2ByParentAdmin(long id, string searchQuery)
        {
            string sQuery = "SELECT TOP 20 [MemberId],[LoginUsername] FROM [vwBOffice_Member] WHERE [_AccType]='1' AND [LoginUsername] LIKE @SearchQuery";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                searchQuery = "%" + searchQuery + "%"; 
                return connection.Query<MemberModel>(sQuery, new { id = id, SearchQuery = searchQuery }).ToList();
            }
        }

        public List<MemberReportModel> GetMemberReport()
        {
            List<MemberReportModel> resultList = new List<MemberReportModel>();

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                
                using (SqlCommand cmd = new SqlCommand("spBoffice_MemberTransSummary", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@FilterUsername", SqlDbType.VarChar) { Value = "" });
                    cmd.Parameters.Add(new SqlParameter("@FilterLvl", SqlDbType.Int) { Value = "1" });
                    cmd.Parameters.Add(new SqlParameter("@DateBegin", SqlDbType.DateTime) { Value = "1753-01-01" });
                    cmd.Parameters.Add(new SqlParameter("@DateEnd", SqlDbType.DateTime) { Value = "9999-12-31" });

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        cmd.Parameters.Add(new SqlParameter("FilterUsername", "")).Direction = ParameterDirection.Input;
                        cmd.Parameters.Add(new SqlParameter("FilterLvl", "1")).Direction = ParameterDirection.Input;
                        cmd.Parameters.Add(new SqlParameter("DateBegin", "1753-01-01")).Direction = ParameterDirection.Input;
                        cmd.Parameters.Add(new SqlParameter("DateEnd", "9999-12-31")).Direction = ParameterDirection.Input;
                        while (reader.Read())
                        {
                            MemberReportModel result = new MemberReportModel();
                            result.MemberId = Convert.ToInt32(reader["MemberId"]);
                            result.Username = reader["Username"].ToString();
                            result.TotalDeposit = Convert.ToDecimal(reader["TotalDeposit"]);
                            result.TotalWithdraw = Convert.ToDecimal(reader["TotalWithdraw"]);
                            result.TotalWithdrawFee = Convert.ToDecimal(reader["TotalWithdrawFee"]);
                            result.TotalOriGameBetting = Convert.ToDecimal(reader["TotalOriGameBetting"]);
                            result.TotalOriGameWinning = Convert.ToDecimal(reader["TotalOriGameWinning"]);
                            result.TotalBonusAmt = Convert.ToDecimal(reader["TotalBonusAmt"]);
                            result.TotalRebateAmt = Convert.ToDecimal(reader["TotalRebateAmt"]);
                            result.TotalManualTransferIn = Convert.ToDecimal(reader["TotalManualTransferIn"]);
                            result.TotalManualTransferOut = Convert.ToDecimal(reader["TotalManualTransferOut"]);
                            result.TotalSlotGameBetting = Convert.ToDecimal(reader["TotalSlotGameBetting"]);
                            result.TotalSlotGameWinning = Convert.ToDecimal(reader["TotalSlotGameWinning"]);
                            result.TotalLiveGameBetting = Convert.ToDecimal(reader["TotalLiveGameBetting"]);
                            result.TotalLiveGameWinning = Convert.ToDecimal(reader["TotalLiveGameWinning"]);
                            result.TotalSportGameBetting = Convert.ToDecimal(reader["TotalSportGameBetting"]);
                            result.TotalSportGameWinning = Convert.ToDecimal(reader["TotalSportGameWinning"]);
                            resultList.Add(result);
                        }
                        return resultList;
                    }
                }
            }
        }
    }
}