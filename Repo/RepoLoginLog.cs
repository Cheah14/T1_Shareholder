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
    public class RepoLoginLog : BaseRepo
    {
        public RepoLoginLog()
        {

        }
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
    }
}
