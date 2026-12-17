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
    public class RepoMessageSetting : BaseRepo
    {
        private string ErrorMessage { set; get; }
        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        public MessageSettingModel GetMessageSetting(int message_id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_MessageSetting] where [MessageId]=@MessageId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MessageSettingModel>(sQuery, new { MessageId = message_id }).FirstOrDefault();
            }
        }
        public List <MessageSettingModel> GetMessageSettingAll(int message_id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_MessageSetting] where [MessageId]=@MessageId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MessageSettingModel>(sQuery, new { MessageId = message_id }).ToList();
            }
        }
        public List <MemberModel> GetUsername()
        {
            string sQuery = "SELECT TOP 30 [MemberId],[LoginUsername] FROM [vwBOffice_Member]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberModel>(sQuery).ToList();
            }
        }

        public List <MemberModel> GetUsername2(string searchQuery)
        {
            string sQuery = "SELECT TOP 30 [MemberId],[LoginUsername] FROM [vwBOffice_Member] WHERE [LoginUsername] LIKE @SearchQuery";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                searchQuery = "%" + searchQuery + "%";
                return connection.Query<MemberModel>(sQuery, new { SearchQuery = searchQuery }).ToList();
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

        public int InsertMessageSetting(int message_id, string message_type, int member_id, DateTime date_publish, string language, string AllContent, string img_url, string status, long LOGGING_UserId)
        {
            using(SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_MessageSettingMaintenance", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("MessageId", message_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("_MessageType", message_type)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MemberId", member_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DatePublish", date_publish)).Direction = ParameterDirection.Input;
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
        public Int64 UpdateMessageSetting(int message_id, string message_type, int member_id, DateTime date_publish, string language, string AllContent, string img_url, string status, long LOGGING_UserId)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_MessageSettingMaintenance]", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("MessageId", message_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("_MessageType", message_type)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MemberId", member_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DatePublish", date_publish)).Direction = ParameterDirection.Input;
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

        public MessageSettingModel GetMessageSettingData(int message_id)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_MessageSettingDetailData", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MessageID", SqlDbType.Int) { Value = message_id });

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        MessageSettingModel result = new MessageSettingModel();
                        List<string> languages = new List<string>(); 
                        List<string> titles = new List<string>();
                        List<string> contents = new List<string>();

                        cmd.Parameters.Add(new SqlParameter("MessageID", message_id)).Direction = ParameterDirection.Input;

                        while (reader.Read())
                        {
                            languages.Add(reader["Language"].ToString());
                            titles.Add(reader["Title"].ToString());
                            contents.Add(reader["Content"].ToString());

                            result.MessageId = Convert.ToInt32(reader["MessageId"]);
                            result.MemberId = Convert.ToInt32(reader["MemberId"]);
                            result.LoginUsername = reader["LoginUsername"].ToString();
                            result.DatePublish = Convert.ToDateTime(reader["DatePublish"]);
                            result.Status = reader["Status"].ToString();
                            result._MessageType = reader["_MessageType"].ToString();
                            result.MessageDescr = reader["MessageDescr"].ToString();
                            result.Priority = Convert.ToInt32(reader["Priority"]);
                        }

                        result.LanguageAll = languages.ToArray();
                        result.TitleAll = titles.ToArray(); 
                        result.ContentAll = contents.ToArray(); 

                        return result;
                    }
                }
            }
        }



        
    }
}