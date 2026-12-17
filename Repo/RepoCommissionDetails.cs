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
    public class RepoCommissionDetails : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        public CommissionDetailsModel GetDetailsMemberList(long id)
        {
            string sQuery = "SELECT * FROM [vwBOffice_BonusCommissionDetails] WHERE [BCommissionId] = @BCommissionId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<CommissionDetailsModel>(sQuery, new { BCommissionId = id }).FirstOrDefault();
            }
        }
    }
}