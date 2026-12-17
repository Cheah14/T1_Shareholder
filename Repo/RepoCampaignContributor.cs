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
    public class RepoCampaignContributor : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }

        public List<CampaignStatusModel> GetStatusList()
        {
            string sQuery = "SELECT * FROM [_tbStatus] WHERE [TableName]='tbCampaign'";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<CampaignStatusModel>(sQuery).ToList();
            }
        }

        public List<CampaignListModel> GetCampaignList()
        {
            string sQuery = "SELECT * FROM [vwBO_Campaign_List]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<CampaignListModel>(sQuery).ToList();
            }
        }

        public List<ActivityListModel> GetActivityList()
        {
            string sQuery = "SELECT * FROM [vwBO_Activity_List]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<ActivityListModel>(sQuery).ToList();
            }
        }

        public int UpdateCampaignContributor(int cContributorId, long LOGGING_UserId)
        {
            using SqlConnection connection = new(base.Connection);
            connection.Open();
            //spBo_CampaignContributorCancel
            using SqlCommand cmd = new("spBo_CampaignContributorCancel", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("CContributorId", cContributorId)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", LOGGING_UserId)).Direction = ParameterDirection.Input;
            cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
            cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
            cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

            cmd.ExecuteScalar();

            ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString() ?? "";
            return Int32.Parse(cmd.Parameters["@Id"].SqlValue.ToString());
        }

    }
}