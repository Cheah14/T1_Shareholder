using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using netcore6Project.Models;

namespace netcore6Project.Repo
{
    public class RepoGameResultList : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
    }
}