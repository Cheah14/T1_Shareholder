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
    public class RepoCountry : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        public List<CountryModel> GetCountry()
        {
            string sQuery = "SELECT * FROM [_tbCountry]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<CountryModel>(sQuery).ToList();
            }
        }

    }
}