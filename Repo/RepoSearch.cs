using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;

namespace netcore6Project.Repo
{
    public class RepoSearch : BaseRepo
    {
        public DataTable SearchList(string table_view, string table_field, string table_filter, string table_sort, int page_index, int page_size, string search_value, int is_Asc, long logging_userId)
        {
            using (SqlConnection con = new SqlConnection(base.Connection))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "[_spSearchList]";

                    cmd.Parameters.Add(new SqlParameter("TableView", table_view)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableField", table_field)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableFilter", table_filter)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableSort", table_sort)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("PageIndex", (page_index -1 ))).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("PageSize", page_size)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Asc", is_Asc)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("SearchValue", search_value)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", logging_userId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("RecordCount", SqlDbType.Int)).Direction = ParameterDirection.Output;
                    
                    SqlDataReader read = cmd.ExecuteReader();

                    DataTable tbl = new DataTable();
                    tbl.Load(read);

                    base.ResultCount = Int32.Parse(cmd.Parameters["RecordCount"].SqlValue.ToString());

                    return tbl;
                }
            }
        }

        public DataTable SearchList_V2(string table_view, string ParamObject, string table_field, string table_filter, string table_sort, int page_index, int page_size, string search_value, int is_Asc, long logging_userId)
        {
            ResultCount = 0;
            
            if (table_view == null) return null;
            String Fields = "";
            if (table_view == null)
            {
                Fields += " * ";
            }
            else
            {
                for (Int16 i = 0; i < table_field.Length; i++)
                {
                    Fields += table_field[i].ToString().Trim();
                }
                Fields = Fields.Substring(0);
            }
            using (SqlConnection con = new SqlConnection(base.Connection))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "[_spSearchList_v2]";
                    
                    cmd.Parameters.Add(new SqlParameter("TypeObject", "S")).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableObject", table_view)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ParamObject", ParamObject)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableField", Fields)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableFilter", table_filter)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableSort", table_sort)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("PageIndex", (page_index -1 ))).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("PageSize", page_size)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("SearchValue", search_value)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", logging_userId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("RecordCount", SqlDbType.Int)).Direction = ParameterDirection.Output;
                    
                    SqlDataReader read = cmd.ExecuteReader();

                    DataTable tbl = new DataTable();
                    tbl.Load(read);

                    base.ResultCount = Int32.Parse(cmd.Parameters["RecordCount"].SqlValue.ToString());

                    return tbl;
                }
            }
        }

        public DataTable SearchList_V2_MemberReport(string table_view, string ParamObject, string table_field, string table_filter, string table_sort, int page_index, int page_size, string search_value, int is_Asc, long logging_userId)
        {
            ResultCount = 0;
            
            if (table_view == null) return null;
            String Filter = "";
            if (table_filter != ""){
                Filter = "";
            }
            String Fields = "";
            if (table_view == null)
            {
                Fields += " * ";
            }
            else
            {
                for (Int16 i = 0; i < table_field.Length; i++)
                {
                    Fields += table_field[i].ToString().Trim();
                }
                Fields = Fields.Substring(0);
            }
            using (SqlConnection con = new SqlConnection(base.Connection))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "[_spSearchList_v2]";
                    
                    cmd.Parameters.Add(new SqlParameter("TypeObject", "S")).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableObject", table_view)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ParamObject", ParamObject)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableField", Fields)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableFilter", Filter)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableSort", table_sort)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("PageIndex", (page_index -1 ))).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("PageSize", page_size)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("SearchValue", search_value)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", logging_userId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("RecordCount", SqlDbType.Int)).Direction = ParameterDirection.Output;
                    
                    SqlDataReader read = cmd.ExecuteReader();

                    DataTable tbl = new DataTable();
                    tbl.Load(read);

                    base.ResultCount = Int32.Parse(cmd.Parameters["RecordCount"].SqlValue.ToString());

                    return tbl;
                }
            }
        }
        public DataTable SearchList_V2_FirstDepositReport(string table_view, string ParamObject, string table_field, string table_filter, string table_sort, int page_index, int page_size, string search_value, int is_Asc, long logging_userId)
        {
            ResultCount = 0;
            
            if (table_view == null) return null;
            String Fields = "";
            if (table_view == null)
            {
                Fields += " * ";
            }
            else
            {
                for (Int16 i = 0; i < table_field.Length; i++)
                {
                    Fields += table_field[i].ToString().Trim();
                }
                Fields = Fields.Substring(0);
            }
            using (SqlConnection con = new SqlConnection(base.Connection))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "[_spSearchList_v2]";
                    
                    cmd.Parameters.Add(new SqlParameter("TypeObject", "S")).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableObject", table_view)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ParamObject", ParamObject)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableField", Fields)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableFilter", table_filter)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableSort", table_sort)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("PageIndex", (page_index -1 ))).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("PageSize", page_size)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("SearchValue", search_value)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", logging_userId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("RecordCount", SqlDbType.Int)).Direction = ParameterDirection.Output;
                    
                    SqlDataReader read = cmd.ExecuteReader();

                    DataTable tbl = new DataTable();
                    tbl.Load(read);

                    base.ResultCount = Int32.Parse(cmd.Parameters["RecordCount"].SqlValue.ToString());

                    return tbl;
                }
            }
        }

        // V2 Read
        public DataTable Read_V2(String type_object, String table_object, String param_object, String table_field, String table_filter, String table_sort, Int32 page_index, Int32 page_size, String search_value, Int64 logging_userId, out Int32 record_count)
        {
            using (SqlConnection con = new SqlConnection(base.Connection))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "_spSearchList_v2";

                    cmd.Parameters.Add(new SqlParameter("TypeObject", type_object)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableObject", table_object)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("ParamObject", param_object)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableField", table_field)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableFilter", table_filter)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("TableSort", table_sort)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("PageIndex", page_index)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("PageSize", page_size)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("SearchValue", search_value)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_UserId", logging_userId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("RecordCount", SqlDbType.Int)).Direction = ParameterDirection.Output;


                    using (SqlDataReader read = cmd.ExecuteReader())
                    {
                        DataTable tbl = new DataTable();
                        tbl.Load(read);

                        con.Close();
                        con.Dispose();

                        record_count = Int32.Parse(cmd.Parameters["RecordCount"].SqlValue.ToString());

                        return tbl;
                    }
                }
            }
        }

        public int GetMemberIdbysearchusername(string username)
        {
            string sQuery = "SELECT [MemberId] FROM [vwBOffice_Member] WHERE [LoginUsername]=@username";
            
            using (SqlConnection connection = new SqlConnection(base.Connection))
            {
                return connection.Query<int>(sQuery, new {username = username}).FirstOrDefault();
            }
        }

        public DataTable GetAccountChange(long memberId,DateTime? dateFrom,DateTime? dateTo,string type,string wallettype, string status, int currencyId, long userId)
        {
            using (SqlConnection con = new SqlConnection(base.Connection))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    // cmd.CommandText = "spBO_ReportAcoountChange";
                    cmd.CommandText = "spBO_MemberLog_WalletTransaction";

                    cmd.Parameters.Add(new SqlParameter("DateFrom", dateFrom)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DateEnd", dateTo)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MemberId", memberId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Type", type)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("WalletType", wallettype)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Status", status)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("CurrencyId", currencyId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", userId)).Direction = ParameterDirection.Input;

                    using (SqlDataReader read = cmd.ExecuteReader())
                    {
                        DataTable tbl = new DataTable();
                        tbl.Load(read);
                        //Console.WriteLine("Records fetched: " + tbl.Rows.Count);
                        con.Close();
                        con.Dispose();
                        return tbl;
                    }
                }
            }
        }

        public DataTable GetDepositWithdraw(long memberId,DateTime? dateFrom,DateTime? dateTo,string type,string status, int currencyId, long userId)
        {
            using (SqlConnection con = new SqlConnection(base.Connection))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    // cmd.CommandText = "spBO_ReportDepositWithdraw";
                    cmd.CommandText = "spBO_MemberLog_WalletDepositWithdraw";

                    cmd.Parameters.Add(new SqlParameter("DateFrom", dateFrom)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DateEnd", dateTo)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MemberId", memberId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Type", type)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Status", status)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("CurrencyId", currencyId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", userId)).Direction = ParameterDirection.Input;

                    using (SqlDataReader read = cmd.ExecuteReader())
                    {
                        DataTable tbl = new DataTable();
                        tbl.Load(read);
                        //Console.WriteLine("Records fetched: " + tbl.Rows.Count);
                        con.Close();
                        con.Dispose();
                        return tbl;
                    }
                }
            }
        }

        public DataTable GetWithdrawAccount(long memberId, DateTime? dateFrom,DateTime? dateTo, long userId)
        {
            using (SqlConnection con = new SqlConnection(base.Connection))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    // cmd.CommandText = "spBO_ReportWithdrawAccount";
                    cmd.CommandText = "spBO_MemberLog_WithdrawalBank";

                    cmd.Parameters.Add(new SqlParameter("DateFrom", dateFrom)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DateEnd", dateTo)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MemberId", memberId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", userId)).Direction = ParameterDirection.Input;

                    using (SqlDataReader read = cmd.ExecuteReader())
                    {
                        DataTable tbl = new DataTable();
                        tbl.Load(read);
                        //Console.WriteLine("Records fetched: " + tbl.Rows.Count);
                        con.Close();
                        con.Dispose();
                        return tbl;
                    }
                }
            }
        }

        public DataTable GetMemberSession2(long memberId, DateTime? dateFrom,DateTime? dateTo, long userId)
        {
            using (SqlConnection con = new SqlConnection(base.Connection))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    // cmd.CommandText = "spBO_ReportMemberSession";
                    cmd.CommandText = "spBO_MemberLog_Session";

                    cmd.Parameters.Add(new SqlParameter("DateFrom", dateFrom)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DateEnd", dateTo)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MemberId", memberId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", userId)).Direction = ParameterDirection.Input;

                    using (SqlDataReader read = cmd.ExecuteReader())
                    {
                        DataTable tbl = new DataTable();
                        tbl.Load(read);
                        //Console.WriteLine("Records fetched: " + tbl.Rows.Count);
                        con.Close();
                        con.Dispose();
                        return tbl;
                    }
                }
            }
        }

        public DataTable GetPromotioncampaign(long memberId,DateTime? dateFrom,DateTime? dateTo, long userId)
        {
            using (SqlConnection con = new SqlConnection(base.Connection))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    // cmd.CommandText = "spBO_CampaignContributorRecord";
                    cmd.CommandText = "spBO_MemberLog_CampaignContribution";

                    cmd.Parameters.Add(new SqlParameter("DateFrom", dateFrom)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DateEnd", dateTo)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MemberId", memberId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", userId)).Direction = ParameterDirection.Input;

                    using (SqlDataReader read = cmd.ExecuteReader())
                    {
                        DataTable tbl = new DataTable();
                        tbl.Load(read);
                        //Console.WriteLine("Records fetched: " + tbl.Rows.Count);
                        con.Close();
                        con.Dispose();
                        return tbl;
                    }
                }
            }
        }

        public DataTable GetWalletTransfer(long memberId,DateTime? dateFrom,DateTime? dateTo, long userId)
        {
            using (SqlConnection con = new SqlConnection(base.Connection))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    // cmd.CommandText = "spBO_ReportWalletTransfer";
                    cmd.CommandText = "spBO_MemberLog_WalletTransfer";

                    cmd.Parameters.Add(new SqlParameter("MemberId", memberId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DateFrom", dateFrom)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DateEnd", dateTo)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", userId)).Direction = ParameterDirection.Input;
                    
                    using (SqlDataReader read = cmd.ExecuteReader())
                    {
                        DataTable tbl = new DataTable();
                        tbl.Load(read);
                        //Console.WriteLine("Records fetched: " + tbl.Rows.Count);
                        con.Close();
                        con.Dispose();
                        return tbl;
                    }
                }
            }
        }

        public DataTable GetOTPRecord(long memberId,DateTime? dateFrom,DateTime? dateTo, string type, long userId)
        {
            using (SqlConnection con = new SqlConnection(base.Connection))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    // cmd.CommandText = "spBO_ReportOTPRecord";
                    cmd.CommandText = "spBO_MemberLog_OTPRecord";

                    cmd.Parameters.Add(new SqlParameter("DateFrom", dateFrom)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("DateEnd", dateTo)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("MemberId", memberId)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("Type", type)).Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(new SqlParameter("LOGGING_MemberId", userId)).Direction = ParameterDirection.Input;

                    using (SqlDataReader read = cmd.ExecuteReader())
                    {
                        DataTable tbl = new DataTable();
                        tbl.Load(read);
                        //Console.WriteLine("Records fetched: " + tbl.Rows.Count);
                        con.Close();
                        con.Dispose();
                        return tbl;
                    }
                }
            }
        }
    }
}