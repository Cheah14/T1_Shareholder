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
    public class RepoAnnouncement : BaseRepo
    {
        private string ErrorMessage { set; get; }
        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        public AnnouncementModel GetAnnouncementSetting(int message_id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_AnnouncementSettingDetails] where [MessageId]=@MessageId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<AnnouncementModel>(sQuery, new { MessageId = message_id }).FirstOrDefault();
            }
        }
        public List<AnnouncementModel> GetTop5AnnouncementSetting()
        {
            string sQuery = "SELECT TOP 5 * FROM [vwBOffice_AnnouncementSetting] WHERE [Status]='A' AND [_MessageType]='A' AND [Language]='en-US' ORDER BY [DatePublish] DESC";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<AnnouncementModel>(sQuery).ToList();
            }
        }
        public List <AnnouncementCNModel> GetTop5AnnouncementCNSetting()
        {
            string sQuery = "SELECT TOP 5 * FROM [vwBOffice_AnnouncementSetting] WHERE [Status]='A' AND [_MessageType]='A' AND [Language]='zh-CN' ORDER BY [DatePublish] DESC";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<AnnouncementCNModel>(sQuery).ToList();
            }
        }

        public List <LeaderboardModel> GetLeaderboardList()
        {
            string sQuery = "SELECT * FROM [vwBO_LeadBatchOverall] WHERE [IsActive]='1' ORDER BY [RankSeq] ASC";
            
            using (SqlConnection connection = new SqlConnection(base.ConnectionEvent))
            {
                connection.Open();
                return connection.Query<LeaderboardModel>(sQuery).ToList();
            }
        }
        
        public List <AnnouncementModel> GetTop5AnnouncementSettingTitle()
        {
            string sQuery = "SELECT TOP 5 [MessageId],[Title0],[Title1] FROM [vwBOffice_AnnouncementSetting] WHERE [Status]='A' AND _MessageType='M' ORDER BY [DatePublish] DESC";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<AnnouncementModel>(sQuery).ToList();
            }
        }
        public List<AnnouncementModel>GetLatestAnnouncement(int messageid)
        {
            string sQuery = "SELECT TOP 1 [MessageId],[Title0],[DatePublish],[Content0],[Title1],[Content1] FROM [vwBOffice_AnnouncementSetting] WHERE MessageId=@MessageId ORDER BY [DatePublish] DESC";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<AnnouncementModel>(sQuery, new {MessageId = messageid}).ToList();
            }
        }
        public List <AnnouncementModel> GetAnnouncementSettingAll(int message_id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_AnnouncementSetting] where [MessageId]=@MessageId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<AnnouncementModel>(sQuery, new { MessageId = message_id }).ToList();
            }
        }
        public List <MemberModel> GetUsername()
        {
            string sQuery = "SELECT [MemberId],[LoginUsername] FROM [vwBOffice_Member]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberModel>(sQuery).ToList();
            }
        }
        public List <MemberModel> SearchUsername(string username)
        {
            string sQuery = "SELECT [LoginUsername] FROM [vwBOffice_Member] where [LoginUsername]=@LoginUsername";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberModel>(sQuery, new { LoginUsername = username }).ToList();
            }
        }
        public int GetMemberId(string username)
        {
            string sQuery = "SELECT [MemberId] FROM [vwBOffice_Member] where [LoginUsername]=@Username";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<int>(sQuery, new { Username = username }).FirstOrDefault();
            }
        }
        public int GetAgentCreditDisplay()
        {
            string sQuery = "SELECT [Descr] FROM [_tbSetting] where [SettingGroup]=@Username";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<int>(sQuery, new { Username = "Agent_Credit_Display" }).FirstOrDefault();
            }
        }
        

        public int InsertAnnouncementSetting(int message_id, string message_type, int member_id, DateTime date_publish, string language, string AllContent, string img_url, string status, long LOGGING_UserId)
        {
            using(SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_AnnouncementMaintenance", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("MessageId", message_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("_MessageType", message_type)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MemberId", member_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DatePublish", date_publish)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ImageUrl", img_url)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("AllContent", AllContent)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Status", status)).Direction = ParameterDirection.Input;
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
        public Int64 UpdateAnnouncementSetting(int message_id, string message_type, int member_id, DateTime date_publish, string language, string AllContent, string img_url, string status, long LOGGING_UserId)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_AnnouncementMaintenance]", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("MessageId", message_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("_MessageType", message_type)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MemberId", member_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DatePublish", date_publish)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ImageUrl", img_url)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("AllContent", AllContent)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Status", status)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", LOGGING_UserId)).Direction = ParameterDirection.Input;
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

        public AnnouncementModel GetAnnouncementData(int message_id)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_AnnouncementDetailData", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@AnnouncementID", SqlDbType.Int) { Value = message_id });

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        AnnouncementModel result = new AnnouncementModel();
                        List<string> languages = new List<string>();
                        List<string> titles = new List<string>();
                        List<string> contents = new List<string>();

                        cmd.Parameters.Add(new SqlParameter("AnnouncementID", message_id)).Direction = ParameterDirection.Input;

                        while (reader.Read())
                        {
                            languages.Add(reader["Language"].ToString());
                            titles.Add(reader["Title"].ToString());
                            contents.Add(reader["Content"].ToString());

                            result.MessageId = Convert.ToInt32(reader["MessageId"]);
                            result.DatePublish = Convert.ToDateTime(reader["DatePublish"]);
                            result.Status = reader["Status"].ToString();
                            result._MessageType = reader["_MessageType"].ToString();
                            result.MessageDescr = reader["MessageDescr"].ToString();
                            result.Priority = Convert.ToInt32(reader["Priority"]);
                            result.ImageUrl = reader["ImageUrl"].ToString();
                        }

                        result.LanguageAll = languages.ToArray(); 
                        result.TitleAll = titles.ToArray(); 
                        result.ContentAll = contents.ToArray(); 

                        return result;
                    }
                }
            }
        }

        public MemberAnalysisModel GetMemberAnaylsis(long user_id)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBOffice_MemberAnalysis", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@LOGGING_MemberId", SqlDbType.Int) { Value = user_id });

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        MemberAnalysisModel result = new MemberAnalysisModel();

                        cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", user_id)).Direction = ParameterDirection.Input;

                        while (reader.Read())
                        {
                            result.TotalAgentCount = Convert.ToInt32(reader["TotalAgentCount"]);
                            result.TotalMemberCount = Convert.ToInt32(reader["TotalMemberCount"]);
                            result.TodayAgentCount = Convert.ToInt32(reader["TodayAgentCount"]);
                            result.TodayMemberCount = Convert.ToInt32(reader["TodayMemberCount"]);
                        }
                        return result;
                    }
                }
            }
        }

        public OverallSalesByCategoryModel GetOverallSalesByCategory(int year, int month_selected, long user_id)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBOffice_OverallSalesByCategory", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@YearSelect", SqlDbType.Int) { Value = year });
                    cmd.Parameters.Add(new SqlParameter("@MonthSelect", SqlDbType.Int) { Value = month_selected });
                    cmd.Parameters.Add(new SqlParameter("@LOGGING_MemberId", SqlDbType.Int) { Value = user_id });

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        OverallSalesByCategoryModel result = new OverallSalesByCategoryModel();
                        List<string> category = new List<string>(); 
                        List<decimal> turnover = new List<decimal>();
                        List<decimal> profit = new List<decimal>();

                        while (reader.Read())
                        {
                            try
                            {
                                category.Add(reader["Category"].ToString());
                                turnover.Add(Convert.ToDecimal(reader["Turnover"]));
                                profit.Add(Convert.ToDecimal(reader["Profit"]));
                            }
                            catch (IndexOutOfRangeException ex)
                            {
                                Console.WriteLine($"Column not found: {ex.Message}");
                                throw;
                            }
                        }

                        result.CategoryAll = category.ToArray();
                        result.TurnoverAll = turnover.ToArray(); 
                        result.ProfitAll = profit.ToArray(); 

                        return result;
                    }
                }
            }
        }

        public MemberModel GetMemberDetails(long member_id)
        {
            string sQuery = "SELECT * FROM [vwBO_MemberAgent] where [MemberId]=@MemberId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberModel>(sQuery, new { MemberId = member_id }).FirstOrDefault();
            }
        }

        public List<MemberPackageModel> GetMemberPackage(long member_id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_MemberPackage] where [MemberId]=@MemberId";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberPackageModel>(sQuery, new { MemberId = member_id }).ToList();
            }
        }

        public List<LeaderboardModel> GetLeaderboardList2(DateOnly date, long userId)
        {
            var result = new List<LeaderboardModel>();

            using (SqlConnection connection = new SqlConnection(base.ConnectionEvent))
            using (SqlCommand cmd = new SqlCommand("spBO_LeadBatchOverall", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Parameters must be added BEFORE ExecuteReader, and only once
                cmd.Parameters.Add(new SqlParameter("@Date", SqlDbType.Date) 
                { 
                    Value = date.ToDateTime(TimeOnly.MinValue) 
                });
                cmd.Parameters.Add(new SqlParameter("@LOGGING_MemberId", SqlDbType.BigInt) 
                { 
                    Value = userId 
                });

                try
                {
                    connection.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new LeaderboardModel
                            {
                                LBatchId    = Convert.ToInt64(reader["LBatchId"]),
                                RankSeq     = Convert.ToInt32(reader["RankSeq"]),
                                Username    = reader["Username"].ToString(),
                                Score       = Convert.ToDecimal(reader["Score"]),
                                EventId     = Convert.ToInt32(reader["EventId"]),
                                BatchSeq    = Convert.ToInt32(reader["BatchSeq"]),
                                PeriodBegin = Convert.ToDateTime(reader["PeriodBegin"]),
                                PeriodEnd   = Convert.ToDateTime(reader["PeriodEnd"]),
                                IsActive    = Convert.ToBoolean(reader["IsActive"]),
                                DateBegin   = Convert.ToDateTime(reader["DateBegin"]),
                                DateEnd     = Convert.ToDateTime(reader["DateEnd"]),
                                Event       = reader["Event"].ToString()
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    // Replace with your actual logging mechanism (e.g. Serilog, NLog, ILogger)
                    // logger.LogError(ex, "Failed to retrieve leaderboard for date {Date}, user {UserId}", date, userId);
                    throw; // re-throw so calling layer knows the operation failed — don't swallow silently
                }
            }

            return result;
        }

        



        
    }
}