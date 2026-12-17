using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using netcore6Project.Models;

namespace netcore6Project.Repo
{
    public class RepoAgent : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }

        public MemberModel GetAgent(long member_id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_Agent]";

            using SqlConnection connection = new(base.Connection);
            connection.Open();
            return connection.Query<MemberModel>(sQuery).FirstOrDefault(m => m.MemberId == member_id);
        }

        public IEnumerable<SettingModel> GetAgentType()
        {
            string sQuery = "SELECT * FROM [vwBOffice_AgentAccType]";

            using SqlConnection connection = new(base.Connection);
            connection.Open();
            return connection.Query<SettingModel>(sQuery).ToList();
        }

        public int InsertNewAgent(string login_username, string login_password, string full_name, int acc_type, decimal win_limit, decimal agent_pt, decimal commision, long LOGGING_UserId)
        {
            using SqlConnection connection = new(base.Connection);
            connection.Open();

            using SqlCommand cmd = new("spBoffice_MemberInsert", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("LoginUsername", login_username)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("FullName", full_name)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("LoginPassword", login_password)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("_AccType", acc_type)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("WinLimit", win_limit)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("Agent_PT", agent_pt)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("Commission", commision)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", LOGGING_UserId)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
            cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
            cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

            cmd.ExecuteScalar();

            base.DatabaseMessage = cmd.Parameters["@Msg"].SqlValue.ToString() ?? "";
            return Int32.Parse(cmd.Parameters["@Id"].SqlValue.ToString());
        }

        public int UpdateAdjustmentValue(long member_id, decimal adjust_value, int currencyId, string remark, long LOGGING_UserId)
        {
            using SqlConnection connection = new(base.Connection);
            connection.Open();
            using SqlCommand cmd = new("spBO_TransTransfer", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("MemberId", member_id)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("CurrencyId", currencyId)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("Value", adjust_value)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("Remark", remark)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", LOGGING_UserId)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
            cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
            cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

            cmd.ExecuteScalar();

            ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString() ?? "";
            return Int32.Parse(cmd.Parameters["@Id"].SqlValue.ToString());
        }

        public DataTable AccountHierarchyParent(long member_id, long logging_userid)
        {
            using SqlConnection connection = new(base.Connection);
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("[spBoffice_AccountHierarchyParent]", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MemberId", member_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@LOGGING_UserId", logging_userid)).Direction = ParameterDirection.Input;
                
                    using (SqlDataReader read = cmd.ExecuteReader())
                    {
                        DataTable tbl = new DataTable();
                        tbl.Load(read);

                        base.ResultCount = tbl.Rows.Count;

                        return tbl;
                    }
                }
            
            } 
        }

        public int UpdateAdjustmentValueAgent(string mobileno, decimal Amount, string securePin, int currencyId, long LOGGING_UserId)
        {
            using SqlConnection connection = new(base.Connection);
            connection.Open();
            using SqlCommand cmd = new("spBO_TransTransferAgent", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("MobileNo", mobileno)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("Amount", Amount)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("SecurePin", securePin)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("CurrencyId", currencyId)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", LOGGING_UserId)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
            cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
            cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

            cmd.ExecuteScalar();

            ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString() ?? "";
            return Int32.Parse(cmd.Parameters["@Id"].SqlValue.ToString());
        }

        public List<AgentList2Model> GetAgents(
            string loginUsername,
            string fullName,
            string referralCode ,
            string directUpline ,
            string status ,
            string dateFilter ,
            string fromDate ,
            string toDate ,
            long? parentId )
        {
            var list = new List<AgentList2Model>();

            using SqlConnection connection = new(base.Connection);
            connection.Open();
            using SqlCommand cmd = new("spAGBO_AgentList", connection);
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DateFilterType", dateFilter);
                cmd.Parameters.AddWithValue("@DateBegin", (object)fromDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DateEnd", (object)toDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Username", (object)loginUsername ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FullName", (object)fullName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ReferralCode", (object)referralCode ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UplineUsername", (object)directUpline ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@LOGGING_MemberId", (object)parentId ?? DBNull.Value);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var agent = new AgentList2Model
                        {
                            MemberId = Convert.ToInt64(reader["MemberId"]),
                            FullName = reader["FullName"].ToString(),
                            LoginUsername = reader["LoginUsername"].ToString(),
                            Agent_PT = reader["Agent_PT"] != DBNull.Value ? Convert.ToDouble(reader["Agent_PT"]) : 0,
                            DateRegister = reader["DateRegister"] != DBNull.Value ? (DateTime?)reader["DateRegister"] : null,
                            _AccType = reader["_AccType"].ToString(),
                            AccTypeDescr = reader["AccTypeDescr"].ToString(),
                            ReferralCode = reader["ReferralCode"].ToString(),
                            CreditLimit = reader["CreditLimit"] != DBNull.Value ? Convert.ToDecimal(reader["CreditLimit"]) : 0,
                            CreditAvailable = reader["CreditAvailable"] != DBNull.Value ? Convert.ToDecimal(reader["CreditAvailable"]) : 0,
                            Commission = reader["Commission"] != DBNull.Value ? Convert.ToDecimal(reader["Commission"]) : 0,
                            CashBalance = reader["CashBalance"] != DBNull.Value ? Convert.ToDecimal(reader["CashBalance"]) : 0,
                            CreditBalance = reader["CreditBalance"] != DBNull.Value ? Convert.ToDecimal(reader["CreditBalance"]) : 0,
                            PointBalance = reader["PointBalance"] != DBNull.Value ? Convert.ToDecimal(reader["PointBalance"]) : 0,
                            Parent_Username = reader["Parent_Username"].ToString(),
                            Parent_FullName = reader["Parent_FullName"].ToString(),
                            PlayerCount = reader["PlayerCount"] != DBNull.Value ? Convert.ToInt32(reader["PlayerCount"]) : 0,
                            DownlineCount = reader["DownlineCount"] != DBNull.Value ? Convert.ToInt32(reader["DownlineCount"]) : 0,
                            DateLastLogin = reader["DateLastLogin"] != DBNull.Value ? (DateTime?)reader["DateLastLogin"] : null,
                            StatusDescr = reader["StatusDescr"].ToString(),
                            RecentActiveIP = reader["RecentActiveIP"].ToString()
                        };
                        list.Add(agent);
                    }
                }
            }

            return list;
        }
    }
}