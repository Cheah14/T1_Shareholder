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
    public class RepoMemberGroup : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        public MemberGroupModel GetMemberGroup(string member_group)
        {
            string sQuery = "SELECT * FROM [vwBOffice_MemberGroup] where [MemberGroup]=@MemberGroup";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<MemberGroupModel>(sQuery, new { MemberGroup = member_group}).FirstOrDefault();
            }
        }
        public List<MemberGroupListModel> GetMemberGroupList()
        {
            string sQuery = "SELECT * FROM [vwBOffice_MemberGroup]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<MemberGroupListModel>(sQuery).ToList();
            }
        }

        public Int64 UpdateMemberGroup(MemberGroupModel model, long logging_id)
        {
            using(SqlConnection conn = new SqlConnection(base.Connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("[spBoffice_MemberGroupUpdate]", conn);
            
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@MemberGroup", model.MemberGroup)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Name", model.Name)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Descr", model.Descr)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Req_BetAmt_Total", model.Req_BetAmt_Total)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Req_BetAmt_AVG", model.Req_BetAmt_AVG)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Req_BetAmt_MAX", model.Req_BetAmt_MAX)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Req_DepositAmt_Total", model.Req_DepositAmt_Total)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Req_DepositAmt_AVG", model.Req_DepositAmt_AVG)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Req_DepositAmt_MIN", model.Req_DepositAmt_MIN)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Req_DepositAmt_MAX", model.Req_DepositAmt_MAX)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Req_DepositCnt_Total", model.Req_DepositCnt_Total)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@Priority", model.Priority)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@IsActive", model.IsActive)).Direction = ParameterDirection.Input;
                cmd.Parameters.Add(new SqlParameter("@LOGGING_UserId", logging_id)).Direction = ParameterDirection.Input;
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
}