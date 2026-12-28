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
    public class RepoMember : BaseRepo
    {
        public RepoMember()
        {

        }
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }

        public List<MemberModel> GetMemberID()
        {
            string sQuery = "SELECT [MemberId], [LoginUsername] FROM [vwBOffice_Member]";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<MemberModel>(sQuery).ToList();
            }
        }

        public MemberModel GetMember(long member_id)
        {
            string sQuery = "SELECT * FROM [vwBO_MemberPlayer] where [MemberId]=@MemberId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberModel>(sQuery, new { MemberId = member_id }).FirstOrDefault();
            }
        }
        public List<MemberWalletModel> GetMemberWallet(long member_id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_MemberWallet] WHERE MemberId=@MemberId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<MemberWalletModel>(sQuery, new { MemberId = member_id }).ToList();
            }
        }
        public List<MemberBalanceModel> GetMemberBalance(long member_id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_MemberWalletBalance] WHERE MemberId=@MemberId AND [IsActive] = 1";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<MemberBalanceModel>(sQuery, new { MemberId = member_id }).ToList();
            }
        }

        public MemberModel GetMemberDetail(long member_id)
        {
            
            string sQuery = "SELECT * FROM [vwBO_MemberPlayerDetail] where [MemberId]=@MemberId";
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberModel>(sQuery, new { MemberId = member_id }).FirstOrDefault();
            }
            
            /*
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                return connection.QueryFirstOrDefault<MemberModel>(
                    "spBO_MemberDetail",
                    new { 
                        MemberId = member_id,
                        LOGGING_UserId = member_id
                    },
                    commandType: CommandType.StoredProcedure
                );
            }
            */
        }
        
        public MemberModel GetMemberDetail2(long member_id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_MemberAllUser] where [MemberId]=@MemberId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberModel>(sQuery, new { MemberId = member_id }).FirstOrDefault();
            }
        }
        public MemberModel GetAllMemberDetail(long member_id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_MemberALL] where [MemberId]=@MemberId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberModel>(sQuery, new { MemberId = member_id }).FirstOrDefault();
            }
        }
        public MemberModel GetMemberDetailbyName(string loginUsername)
        {
            string sQuery = "SELECT * FROM [vwBOffice_Member] where [LoginUsername]=@LoginUsername";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberModel>(sQuery, new { LoginUsername = loginUsername }).FirstOrDefault();
            }
        }
        public List<MemberWalletModel> GetMemberWalletbyName(string loginUsername)
        {
            string sQuery = "SELECT * FROM [vwBOffice_MemberWallet] WHERE LoginUsername=@LoginUsername";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<MemberWalletModel>(sQuery, new { LoginUsername = loginUsername }).ToList();
            }
        }
        public int UpdateMemberDetail(int member_id, string full_name, decimal commision, decimal win_limit, decimal credit_limit, string risktag, string member_rank, string referral_rank, string status, long LOGGING_UserId)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_MemberDetailUpdate", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("MemberId", member_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("FullName", full_name)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Commission", commision)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("WinLimit", win_limit)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("CreditLimit", credit_limit)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("RiskTag", risktag)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MemberRank", member_rank)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ReferralRank", referral_rank)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Status", status)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", LOGGING_UserId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    return Int32.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                }
            }
        }
        public int UpdateMemberPassword(int member_id, string login_password, long LOGGING_UserId)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_MemberPasswordUpdate", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("MemberId", member_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LoginPassword", login_password)).Direction = ParameterDirection.Input;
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
        public int UpdateMemberSecurePin(int member_id, string secure_pin, long LOGGING_UserId)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_MemberSecurePinUpdate", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("MemberId", member_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("SecurePin", secure_pin)).Direction = ParameterDirection.Input;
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
        public int InsertNewMember(string login_username, string login_password, string full_name, int acc_type, string risktag, decimal win_limit, decimal credit_limit, decimal commision, decimal credit_amount, string member_rank, string referral_rank, long LOGGING_UserId)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_MemberInsert", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("LoginUsername", login_username)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("FullName", full_name)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LoginPassword", login_password)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("_AccType", acc_type)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("RiskTag", risktag)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("WinLimit", win_limit)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("CreditLimit", credit_limit)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Commission", commision)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("CreditAmount", credit_amount)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MemberRank", member_rank)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ReferralRank", referral_rank)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", LOGGING_UserId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    return Int32.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                }
            }
        }
        public List<MemberModel> GetSelfAgenPt(long memberid)
        {
            string sQuery = "SELECT * FROM [vwBOffice_MemberALL] WHERE MemberId=@MemberId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<MemberModel>(sQuery, new { MemberId = memberid }).ToList();
            }
        }
        public MemberModel GetSelfAgenPt2(long memberid)
        {
            string sQuery = "SELECT * FROM [vwBOffice_MemberALL] WHERE MemberId=@MemberId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<MemberModel>(sQuery, new { MemberId = memberid }).FirstOrDefault();
            }
        }
        public int InsertNewAgent(string login_username, string login_password, string full_name, int acc_type, decimal credit_limit, decimal agent_pt, decimal commision, long LOGGING_UserId)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_AgentInsert", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("LoginUsername", login_username)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("FullName", full_name)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LoginPassword", login_password)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("_AccType", acc_type)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("CreditLimit", credit_limit)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Agent_PT", agent_pt)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Commission", commision)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", LOGGING_UserId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    return Int32.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                }
            }
        }

        public int UpdateAgentDetail(int member_id, string full_name, decimal commision, decimal credit_limit, decimal agent_pt, string status, long LOGGING_UserId)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_AgentDetailUpdate", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("MemberId", member_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("FullName", full_name)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Commission", commision)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("CreditLimit", credit_limit)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Agent_PT", agent_pt)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Status", status)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", LOGGING_UserId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    return Int32.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                }
            }
        }

        public List<MemberSessionModel> GetMemberSession(long member_id)
        {
            string sQuery = "SELECT TOP 10 * FROM [vwBOffice_MemberSession] where [MemberId]=@MemberId ORDER BY [Date] DESC";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<MemberSessionModel>(sQuery, new { MemberId = member_id }).ToList();
            }
        }
        
        public List<MemberRankListModel> GetAllMemberRankList()
        {
            string sQuery = "SELECT * FROM [vwBOffice_MemberRank] WHERE [IsActive] = '1'";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberRankListModel>(sQuery).ToList();
            }
        }

        public List<ReferralRankListModel> GetAllReferralRankList()
        {
            string sQuery = "SELECT * FROM [vwBOffice_ReferralRank] WHERE [IsActive] = '1'";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<ReferralRankListModel>(sQuery).ToList();
            }
        }
        
        public List<WalletTransferLogModel> GetMemberWalletTransfer(long member_id)
        {
            string sQuery = "SELECT TOP 10 * FROM [vwBOffice_WalletTransferLog] where [SenderMemberId]=@MemberId ORDER BY [DateCreate] DESC";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<WalletTransferLogModel>(sQuery, new { MemberId = member_id }).ToList();
            }
        }
        public List<CommissionModel> GetMemberCommision(long member_id)
        {
            string sQuery = "SELECT TOP 10 * FROM [vwBOffice_BonusCommission] where [MemberId]=@MemberId ORDER BY [DateProcess] DESC";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<CommissionModel>(sQuery, new { MemberId = member_id }).ToList();
            }
        }

        public int UpdateMemberToAgent(long member_id, decimal adjustmentValue, long LOGGING_UserId)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_UpdateToAgent", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("MemberId", member_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("AgentPT", adjustmentValue)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", LOGGING_UserId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    return Int32.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                }
            }
        }

        public int UpdateAgentPT(long member_id, decimal adjustmentValue, long LOGGING_UserId)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_UpdateAgentPT", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("MemberId", member_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("AgentPT", adjustmentValue)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", LOGGING_UserId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    return Int32.Parse(cmd.Parameters["@Id"].SqlValue.ToString());

                }
            }
        }

        public List<AgentMemberList2Model> GetMembers(
            string loginUsername,
            string fullName,
            long? parentId )
        {
            var list = new List<AgentMemberList2Model>();

            using SqlConnection connection = new(base.Connection);
            connection.Open();
            using SqlCommand cmd = new("spAGBO_AgentMember", connection);
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Username", (object)loginUsername ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FullName", (object)fullName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LOGGING_MemberId", (object)parentId ?? DBNull.Value);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var agent = new AgentMemberList2Model
                        {
                            MemberId = reader["MemberId"] != DBNull.Value ? Convert.ToInt64(reader["MemberId"]) : 0,
                            FullName = reader["FullName"]?.ToString(),
                            LoginUsername = reader["LoginUsername"]?.ToString(),
                            DateRegister = reader["DateRegister"] != DBNull.Value ? (DateTime?)reader["DateRegister"] : null,
                            MobileNo = reader["MobileNo"]?.ToString(),
                            EmailAddr = reader["EmailAddr"]?.ToString(),
                            MemberRankDescr = reader["MemberRankDescr"]?.ToString(),
                            ReferralRankName = reader["ReferralRankName"]?.ToString(),
                            AccTypeDescr = reader["AccTypeDescr"]?.ToString(),
                            ReferralCode = reader["ReferralCode"]?.ToString(),
                            RiskTagDescr = reader["RiskTagDescr"]?.ToString(),
                            RiskTagColorHex = reader["RiskTagColorHex"]?.ToString(),
                            CurrencyId = reader["CurrencyId"] != DBNull.Value ? (int?)Convert.ToInt32(reader["CurrencyId"]) : null,
                            WinLimit = reader["WinLimit"] != DBNull.Value ? (decimal?)Convert.ToDecimal(reader["WinLimit"]) : null,
                            CreditLimit = reader["CreditLimit"] != DBNull.Value ? (decimal?)Convert.ToDecimal(reader["CreditLimit"]) : null,
                            Commission = reader["Commission"] != DBNull.Value ? (decimal?)Convert.ToDecimal(reader["Commission"]) : null,
                            CashBalance = reader["CashBalance"] != DBNull.Value ? (decimal?)Convert.ToDecimal(reader["CashBalance"]) : null,
                            CreditBalance = reader["CreditBalance"] != DBNull.Value ? (decimal?)Convert.ToDecimal(reader["CreditBalance"]) : null,
                            PointBalance = reader["PointBalance"] != DBNull.Value ? (decimal?)Convert.ToDecimal(reader["PointBalance"]) : null,
                            Parent_Username = reader["Parent_Username"]?.ToString(),
                            Parent_FullName = reader["Parent_FullName"]?.ToString(),
                            Parent_MobileNo = reader["Parent_MobileNo"]?.ToString(),
                            Parent_EmailAddr = reader["Parent_EmailAddr"]?.ToString(),
                            TotalDownlines = reader["TotalDownlines"] != DBNull.Value ? (int?)Convert.ToInt32(reader["TotalDownlines"]) : null,
                            PlayerCount = reader["PlayerCount"] != DBNull.Value ? (int?)Convert.ToInt32(reader["PlayerCount"]) : null,
                            DateLastLogin = reader["DateLastLogin"] != DBNull.Value ? (DateTime?)reader["DateLastLogin"] : null,
                            RecentActiveIP = reader["RecentActiveIP"]?.ToString(),
                            StatusDescr = reader["StatusDescr"]?.ToString()
                        };
                        list.Add(agent);
                    }
                }
            }

            return list;
        }

        public int UpdateMemberDetailNew(int member_id, string status, bool IsEnableTransfer, bool IsEnableWithdraw, bool IsEnableCampaign, long LOGGING_UserId)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_AgentDetailUpdate_T1", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("MemberId", member_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Status", status)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("IsEnableTransfer", IsEnableTransfer)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("IsEnableWithdraw", IsEnableWithdraw)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("IsEnableCampaign", IsEnableCampaign)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", LOGGING_UserId)).Direction = ParameterDirection.Input;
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