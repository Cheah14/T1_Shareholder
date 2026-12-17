using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using netcore6Project.Models;
using System.Dynamic;


namespace netcore6Project.Repo
{
    public class RepoMemberBalance : BaseRepo
    {
        public RepoMemberBalance()
        {

        }
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }

        public List<MemberBalanceModel> GetWalletBalance(int memberId)
        {
            string sQuery = "SELECT TotalAsset, CurrencyName FROM [vwBOffice_MemberBalance] WHERE [MemberId]=@MemberId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberBalanceModel>(sQuery, new { MemberId = memberId }).ToList();
            }
        }

        public MemberBalanceModel GetLoggingUser(long memberId)
        {
            string sQuery = "SELECT MemberId, LoginUsername, TotalAsset2, CurrencyName FROM [vwBOffice_MemberBalanceALL] WHERE [MemberId]=@MemberId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberBalanceModel>(sQuery, new { MemberId = memberId }).FirstOrDefault();
            }
        }

        public List<MemberBalanceModel> GetTotalAsset(int memberId)
        {
            string sQuery = "SELECT TotalAsset2, CurrencyName FROM [vwBOffice_MemberBalanceALL] WHERE [MemberId]=@MemberId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberBalanceModel>(sQuery, new { MemberId = memberId }).ToList();
            }
        }

        public MemberBalanceModel GetTotalAsset2(long memberId)
        {
            string sQuery = "SELECT TotalAsset2, CurrencyName FROM [vwBOffice_MemberBalanceALL] WHERE [MemberId]=@MemberId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberBalanceModel>(sQuery, new { MemberId = memberId }).FirstOrDefault();
            }
        }

        public List<MemberWalletBalanceModel> GetTotalBalance(int memberId)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                return connection.Query<MemberWalletBalanceModel>(
                    "spBO_WalletBalanceSummary",
                    new { LOGGING_MemberId = memberId },
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }
        public List<MemberWalletBalanceModel> GetTotalBalance3(long memberId)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                return connection.Query<MemberWalletBalanceModel>(
                    "spBO_WalletBalanceSummary",
                    new { LOGGING_MemberId = memberId },
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public List<MemberWalletBalanceModel> GetTotalBalance2(long memberId)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                return connection.Query<MemberWalletBalanceModel>(
                    "spBO_WalletBalanceSummary",
                    new { LOGGING_MemberId = memberId },
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }
    }
}