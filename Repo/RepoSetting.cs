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
    public class RepoSetting : BaseRepo
    {
        private string ErrorMessage { set; get; }

        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        public List<SettingModel> GetSetting()
        {
            string sQuery = "SELECT * FROM [vwBOffice_Setting] where [SettingGroup] = 'MessageType'";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingModel>(sQuery).ToList();
            }
        }

        public List<SettingModel> GetMemberSetting()
        {
            string sQuery = "SELECT * FROM [vwBOffice_Setting] where [SettingGroup] = 'AccMode'";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingModel>(sQuery).ToList();
            }
        }

        public List<SettingModel> GetMemberAccType()
        {
            string sQuery = "SELECT * FROM [vwBOffice_Setting] where [SettingGroup] = 'AccType'";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingModel>(sQuery).ToList();
            }
        }

        public List<SettingModel> GetWalletSetting()
        {
            string sQuery = "SELECT * FROM [vwBOffice_Setting] where [SettingGroup] = 'FeeMode'";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingModel>(sQuery).ToList();
            }
        }

        public List<TransTypeModel> GetTransType()
        {
            string sQuery = "SELECT * FROM [_tbTransType]";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<TransTypeModel>(sQuery).ToList();
            }
        }

        public List<RiskTagModel> GetAllRiskTag()
        {
            string sQuery = "SELECT * FROM [vwBOffice_RiskTag] WHERE [IsActive] = '1'";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<RiskTagModel>(sQuery).ToList();
            }
        }

        public List<SettingTargetOccurModel> GetAllTargetOccur()
        {
            string sQuery = "SELECT * FROM [vwBO_SettingTargetOccur]";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<SettingTargetOccurModel>(sQuery).ToList();
            }
        }

        public List<ReportStatusModel> GetStatus()
        {
            string sQuery = "SELECT * FROM [_tbStatus] WHERE [TableName]='tbTrans'";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<ReportStatusModel>(sQuery).ToList();
            }
        }

        public List<ReportStatusModel> GetStatus3()
        {
            string sQuery = "SELECT * FROM [_tbStatus] WHERE [TableName]='wapiTrans'";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<ReportStatusModel>(sQuery).ToList();
            }
        }

        public List<TransTypeModel> GetTransType3()
        {
            string sQuery = "SELECT * FROM [_tbTransType] WHERE [TransTable]='Game'";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<TransTypeModel>(sQuery).ToList();
            }
        }

        public List<TransTypeModel> GetTransType2()
        {
            string sQuery = "SELECT * FROM [vwBO_TransTypeMasterTransactionLedger]";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<TransTypeModel>(sQuery).ToList();
            }
        }
        public List<GameProviderModel> GetGameProvider()
        {
            string sQuery = "SELECT * FROM [_tbGameProvider]";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<GameProviderModel>(sQuery).ToList();
            }
        }

        public List<GameVendorModel> GetGameVendor()
        {
            string sQuery = "SELECT * FROM [_tbGameVendor]";

            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                return connection.Query<GameVendorModel>(sQuery).ToList();
            }
        }


    }
}