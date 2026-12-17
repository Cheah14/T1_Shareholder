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
    public class RepoTransactionDetails : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        public List<TransactionDetailsModel> GetTransType()
        {
            string sQuery = "SELECT * FROM [_tbTransType]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<TransactionDetailsModel>(sQuery).ToList();
            }
        }
    }
}