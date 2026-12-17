using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;


namespace netcore6Project.Repo
{
    public class RepoLogin : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        public IEnumerable<DTO.LoginDTO> GetAll(bool is_filter_date, string filter_date = "")
        {
            string sQuery = "SELECT * FROM [vwAnnouncement]";
            if (is_filter_date) {
                sQuery += " WHERE [DateBegin]<@FilterDate AND [DateEnd]>@FilterDate";
            }
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<DTO.LoginDTO>(sQuery, new { FilterDate = filter_date });
            }
        }

        public DTO.LoginDTO getBaseCurrency()
        {
            string sQuery = "SELECT * FROM [_tbCurrency] where [CurrencyId]=1";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<DTO.LoginDTO>(sQuery, new { CurrencyId = 1 }).FirstOrDefault();
            }
        }

        public DataTable SignIn(string user_name, string password, string session_code, string RemoteIPAddr, string remote_agent, string clientIdentifier, string RemoteLocation, string RemoteCordinate, string RemoteTimezone, string RemoteISP)
        {
            using SqlConnection connection = new(base.Connection);
            connection.Open();

            using SqlCommand cmd = new("spBoffice_Authentication_Agent", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("LoginUsername", user_name)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("LoginPassword", password)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("SessionCode", session_code)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("RemoteIPAddr", RemoteIPAddr)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("RemoteAgent", remote_agent)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("ClientIdentifier", clientIdentifier)).Direction = ParameterDirection.Input;
            //cmd.Parameters.Add(new SqlParameter("RemoteLocation", RemoteLocation)).Direction = ParameterDirection.Input;
            //cmd.Parameters.Add(new SqlParameter("RemoteCordinate", RemoteCordinate)).Direction = ParameterDirection.Input;
            //cmd.Parameters.Add(new SqlParameter("RemoteTimezone", RemoteTimezone)).Direction = ParameterDirection.Input;
            //cmd.Parameters.Add(new SqlParameter("RemoteISP", RemoteISP)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
            cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
            cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

            using SqlDataReader read = cmd.ExecuteReader();
            DataTable tbl = new();
            tbl.Load(read);
            return tbl;
        }
    }
}