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
    public class RepoGameSetting : BaseRepo
    {
        private string ErrorMessage { set; get; }
        public string GetErrorMessage
        {
            get { return ErrorMessage; }
        }
        public GameSettingModel GetGameId(int iGameId)
        {
            string sQuery = "SELECT * FROM [_igGame] WHERE IGameId=@IGameId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<GameSettingModel>(sQuery, new {IGameId = iGameId}).FirstOrDefault();
            }
        }
        public List <GamePresetModel> GetGamePreset(int iGameId)
        {
            string sQuery = "SELECT * FROM [vwBOffice_igGamePreset] WHERE IGameId=@IGameId ORDER BY [DateCreate] DESC";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<GamePresetModel>(sQuery, new {IGameId = iGameId}).ToList();
            }
        }
        public GamePresetModel GetGamePresetByResultId(int iOResultId)
        {
            string sQuery = "SELECT * FROM [vwBOffice_igGamePreset] WHERE IOResultId=@IOResultId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<GamePresetModel>(sQuery, new {IOResultId = iOResultId}).FirstOrDefault();
            }
        }
        public List <GameResultConfigureModel> GetGameResult(int iOResultId)
        {
            string sQuery = "SELECT * FROM [vwBOffice_igGameResultconfigures] WHERE IOResultId=@IOResultId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<GameResultConfigureModel>(sQuery, new {IOResultId = iOResultId}).ToList();
            }
        }
        public List <GameResultConfigureModel> GetGameResultSeq(int iOResultId)
        {
            string sQuery = "SELECT Seq FROM [vwBOffice_igGameResultconfigures] WHERE IOResultId=@IOResultId ORDER BY [Seq] DESC";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<GameResultConfigureModel>(sQuery, new {IOResultId = iOResultId}).ToList();
            }
        }
        public List <GameSettingModel> GetGamesetting()
        {
            string sQuery = "SELECT * FROM [_igGame]";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<GameSettingModel>(sQuery).ToList();
            }
        }
        public List <GameSettingModel> GetGameName(int iGameId)
        {
            string sQuery = "SELECT * FROM [_igGame] WHERE IGameId=@IGameId";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<GameSettingModel>(sQuery, new {IGameId = iGameId}).ToList();
            }
        }

        public int UpdateGameSetting(GameSettingModel gamesetting, long logging_id)
        {
            using(SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_GameSettingUpdate", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("IGameId", gamesetting.IGameId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Name", gamesetting.Name)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Descr", gamesetting.Descr)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DelayClose", gamesetting.DelayClose)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DelayResult", gamesetting.DelayResult)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("StakeMIN", gamesetting.StakeMin)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("StakeMAX", gamesetting.StakeMax)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("IsActive", gamesetting.IsActive)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", logging_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    return Int32.Parse(cmd.Parameters["@Id"].SqlValue.ToString());
                }
            }
        }

        public GamePresetModel GetGameResultInsert(int iGameId, int iRefId)
        {
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();
                
                using (SqlCommand cmd = new SqlCommand("spBOffice_igGamePresetResult", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MIGameId", SqlDbType.Int) { Value = iGameId });
                    cmd.Parameters.Add(new SqlParameter("@MIRefId", SqlDbType.Int) { Value = iRefId });

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        GamePresetModel result = new GamePresetModel();
                        cmd.Parameters.Add(new SqlParameter("MIGameId", iGameId)).Direction = ParameterDirection.Input;
                        cmd.Parameters.Add(new SqlParameter("MIRefId", iRefId)).Direction = ParameterDirection.Input;
                        
                        while (reader.Read())
                        {
                            result.IOResultId = Convert.ToInt32(reader["IOResultId"]);
                            result.IGameId = Convert.ToInt32(reader["IGameId"]);
                            result.GameName = reader["GameName"].ToString();
                            result.DateCreate = (DateTime)reader["DateCreate"];
                            result.IRefId = Convert.ToInt32(reader["IRefId"]);
                            result.Status = reader["Status"].ToString();
                            result.LogBy = Convert.ToInt32(reader["LogBy"]);
                            result.LogByName = reader["LogByName"].ToString();
                            result.LogDate = (DateTime)reader["LogDate"];
                            result.Result = reader["Result"].ToString();
                        
                        }
                        return result;
                    }
                }
            }
        }

        public int UpdateGameConfigures(GamePresetModel gamesetting, long logging_id)
        {
            using(SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_GameSettingConfiguresUpdate", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("IGameId", gamesetting.IGameId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("IOResultId", gamesetting.IOResultId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Status", gamesetting.Status)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", logging_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    return Int32.Parse(cmd.Parameters["@Id"].SqlValue.ToString());
                    
                }
            }
        }

        public int InsertGameConfigures(int IOResultId, int Seq, string Result, bool Status, long logging_id)
        {
            using(SqlConnection connection = new SqlConnection(base.Connection))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("spBoffice_GameSettingAdvancedInsert", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("IOResultId", IOResultId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Seq", Seq)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Result", Result)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("IsActive", Status)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", logging_id)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt)).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(new SqlParameter("@Msg", SqlDbType.NVarChar, -1));
                    cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;

                    cmd.ExecuteScalar();

                    ErrorMessage = cmd.Parameters["@Msg"].SqlValue.ToString();
                    return Int32.Parse(cmd.Parameters["@Id"].SqlValue.ToString());
                    
                }
            }
        }

    }
}