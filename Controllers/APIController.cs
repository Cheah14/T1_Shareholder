using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using netcore6Project.Models;
using netcore6Project.Repo;
using System.Text.RegularExpressions;
using netcore6Project.Resources;
using Amazon.Runtime.Internal;
using Newtonsoft.Json;
using System.Dynamic;

namespace netcore6Project.Controllers
{
    public class APIController : BaseController
    {
        #region Member
        public IActionResult GetMemberDetail(long memberId)
        {
            var Repo = new RepoMember();
            var MemberModel = Repo.GetMemberDetail(memberId);
            MemberModel.memberbalanceModel = Repo.GetMemberBalance(memberId);
            return Ok(MemberModel);
        }
        public IActionResult GetMemberDetail2(long memberId)
        {
            var Repo = new RepoMember();
            var MemberModel = Repo.GetMemberDetail2(memberId);
            MemberModel.memberbalanceModel = Repo.GetMemberBalance(memberId);
            return Ok(MemberModel);
        }


        public IActionResult GetMemberSession(long memberId)
        {
            var Repo = new RepoMember();
            var MemberModel2 = Repo.GetMemberSession(memberId);
            return Ok(MemberModel2);
        }

        public IActionResult GetMemberWalletTransfer(long memberId)
        {
            var Repo = new RepoMember();
            var MemberModel3 = Repo.GetMemberWalletTransfer(memberId);
            return Ok(MemberModel3);
        }
        public IActionResult GetMemberCommision(long memberId)
        {
            var Repo = new RepoMember();
            var MemberModel4 = Repo.GetMemberCommision(memberId);
            return Ok(MemberModel4);
        }

        public IActionResult GetUserDetail(long memberId)
        {
            var Repo = new RepoMember();
            var MemberModel = Repo.GetAllMemberDetail(memberId);
            MemberModel.memberbalanceModel = Repo.GetMemberBalance(memberId);
            return Ok(MemberModel);
        }

        public IActionResult GetReferralMemberDetail(long memberId)
        {
            var Repo = new RepoMember();
            var MemberModel = Repo.GetMemberDetail(memberId);
            MemberModel.memberwalletModel = Repo.GetMemberWallet(memberId);
            return Ok(MemberModel);
        }
        #endregion

        #region Member
        public IActionResult GetMemberDetailbyName(string loginUsername)
        {
            var Repo = new RepoMember();
            var MemberModel = Repo.GetMemberDetailbyName(loginUsername);
            MemberModel.memberwalletModel = Repo.GetMemberWalletbyName(loginUsername);
            return Ok(MemberModel);
        }
        #endregion

        #region dataTable
        [HttpGet]
        public IActionResult SearchList(string table_name, string custom_filter, string column_name, string sort_column, string agentId, string createbyId, string walletId, string parentId, string username, string newagentId)
        {
            var repo = new RepoSearch();

            string vwName = String.IsNullOrEmpty(table_name) ? String.Empty : table_name;
            string customFilter = String.IsNullOrEmpty(custom_filter) ? String.Empty : custom_filter;
            string columnsName = String.IsNullOrEmpty(column_name) ? String.Empty : column_name;
            string sortColumn = String.IsNullOrEmpty(sort_column) ? String.Empty : sort_column;
            
            string orderBy = HttpContext.Request.Query["orderBy"].ToString() ?? sortColumn; 
            string query = HttpContext.Request.Query["query"].ToString();
            int pageIndex = int.Parse(HttpContext.Request.Query["page"].ToString());
            int limit = int.Parse(HttpContext.Request.Query["limit"].ToString());
            int isAsc = int.Parse(HttpContext.Request.Query["ascending"].ToString());
            string customQueries = HttpContext.Request.Query["customQueries"].ToString();
            string [] filterQueriesArr = customQueries.Split(',');
            if (!string.IsNullOrEmpty(agentId))
                {
                    customFilter += $" AND Parent_MemberId = '{agentId}'"; 
                }
            if (!string.IsNullOrEmpty(newagentId))
                {
                    customFilter += $" AND MemberId_Parent = '{newagentId}'"; 
                }
            if (!string.IsNullOrEmpty(createbyId))
                {
                    customFilter += $" AND MemberId_Parent = '{createbyId}'"; 
                }
            if (!string.IsNullOrEmpty(walletId))
                {
                    customFilter += $" AND SenderMemberId = '{walletId}'"; 
                }
            if (!string.IsNullOrEmpty(parentId))
                {
                    customFilter += $" AND Parent_MemberId = '{parentId}'";  
                }
            if (!string.IsNullOrEmpty(username))
                {
                    int memberid = repo.GetMemberIdbysearchusername(username);
                    if (memberid != 0)
                    {
                         customFilter += $" OR Parent_MemberId = '{memberid}'";  
                    }
                   
                }   

            // string table_view, string table_field, string table_filter, string table_sort, int page_index, int page_size, string search_value, int logging_userId
            // sortColumn parameters changed to orderBy, modified by chin 17-10-2019
            DataTable result = repo.SearchList(vwName, columnsName, customFilter, orderBy, pageIndex, limit, query, isAsc, 9);

            StringBuilder JSONString = new StringBuilder();

            if (result.Rows.Count > 0 && result != null)
            {
                JSONString.Append("[");
                for (int i = 0; i < result.Rows.Count; i++)
                {
                    JSONString.Append("{");
                    for (int j = 0; j < result.Columns.Count; j++)
                    {
                        if (j < result.Columns.Count - 1)
                        {
                            // if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            // {
                            //     string DateFormat = Config.Define.DateFormat.DATETIME;
                            //     if (result.Columns[j].ColumnName == "Date") 
                            //     {
                            //         DateFormat = Config.Define.DateFormat.DATE;
                            //     }
                            //     string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                            //     JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\",");
                                
                            //     var columnValue = result.Rows[i][j]; 
                            //     if (columnValue == null || string.IsNullOrEmpty(columnValue.ToString()))
                            //     {
                            //         JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                            //     }
                            //     else
                            //     {
                            //         JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + columnValue.ToString() + "\",");
                            //     }
                            // }
                            if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            {
                                string DateFormat = Config.Define.DateFormat.DATETIME;
                                // if (result.Columns[j].ColumnName == "Date") 
                                // {
                                //     DateFormat = Config.Define.DateFormat.DATETIME;
                                // }
                                string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                                
                                // Append only if resultDate is not null or empty
                                if (!string.IsNullOrEmpty(resultDate))
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\",");
                                }
                                else 
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                                }
                            }
                            else if (result.Columns[j].DataType.ToString() == "System.Decimal")
                            {
                                CultureInfo culture = new CultureInfo("en-US");
                                decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString("G", culture) + "\",");
                            }
                            // else if(result.Columns[j].DataType.ToString() == "System.Decimal")
                            // {
                            //     CultureInfo culture = new CultureInfo("en-US");
                            //     decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                            //     JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString(Config.Define.DateFormat.DECIMAL) + "\",");
                            // }

                            // else if(result.Columns[j].DataType.ToString() == "System.String")
                            // {
                            //     if(string.IsNullOrEmpty(result.Columns[j].DataType.ToString()))
                            //     {
                            //         JSONString.Append("-----");
                            //     }
                            // }
                            else if (result.Columns[j].DataType.ToString() == "System.String")
                            {
                                var columnValue = result.Rows[i][j]; 

                                if (columnValue == null || string.IsNullOrEmpty(columnValue.ToString()))
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                                    //JSONString.Append("-----");
                                }
                                else
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + columnValue.ToString() + "\",");
                                    //JSONString.Append(columnValue.ToString());
                                }
                            }
                            else
                            {
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + result.Rows[i][j].ToString() + "\",");
                            }
                        }
                        else if (j == result.Columns.Count - 1)
                        {
                            if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            {
                                string DateFormat = Config.Define.DateFormat.DATETIME;
                                if (result.Columns[j].ColumnName == "Date") 
                                {
                                    DateFormat = Config.Define.DateFormat.DATETIME;
                                }
                                string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\"");
                            }
                            else if (result.Columns[j].DataType.ToString() == "System.Decimal")
                            {
                                CultureInfo culture = new CultureInfo("en-US");
                                decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString(Config.Define.DateFormat.DECIMAL) + "\"");
                            }
                            else
                            {
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + result.Rows[i][j].ToString() + "\"");
                            }
                        }
                    }
                    if (i == result.Rows.Count - 1)
                    {
                        JSONString.Append("}");
                    }
                    else
                    {
                        JSONString.Append("},");
                    }
                }
                JSONString.Append("]");
            }

            return Ok(new {
                data = JSONString.ToString().Length == 0 ? "[{}]" : JSONString.ToString(),
                count = repo.GetResultCount
            });
        }
        [HttpGet]
        public IActionResult SearchListDecimal(string table_name, string custom_filter, string column_name, string sort_column, string agentId, string createbyId, string walletId, string parentId, string username, string newagentId)
        {
            var repo = new RepoSearch();

            string vwName = String.IsNullOrEmpty(table_name) ? String.Empty : table_name;
            string customFilter = String.IsNullOrEmpty(custom_filter) ? String.Empty : custom_filter;
            string columnsName = String.IsNullOrEmpty(column_name) ? String.Empty : column_name;
            string sortColumn = String.IsNullOrEmpty(sort_column) ? String.Empty : sort_column;
            
            string orderBy = HttpContext.Request.Query["orderBy"].ToString() ?? sortColumn; 
            string query = HttpContext.Request.Query["query"].ToString();
            int pageIndex = int.Parse(HttpContext.Request.Query["page"].ToString());
            int limit = int.Parse(HttpContext.Request.Query["limit"].ToString());
            int isAsc = int.Parse(HttpContext.Request.Query["ascending"].ToString());
            string customQueries = HttpContext.Request.Query["customQueries"].ToString();
            string [] filterQueriesArr = customQueries.Split(',');
            if (!string.IsNullOrEmpty(agentId))
                {
                    customFilter += $" AND Parent_MemberId = '{agentId}'"; 
                }
            if (!string.IsNullOrEmpty(newagentId))
                {
                    customFilter += $" AND MemberId_Parent = '{newagentId}'"; 
                }
            if (!string.IsNullOrEmpty(createbyId))
                {
                    customFilter += $" AND MemberId_Parent = '{createbyId}'"; 
                }
            if (!string.IsNullOrEmpty(walletId))
                {
                    customFilter += $" AND SenderMemberId = '{walletId}'"; 
                }
            if (!string.IsNullOrEmpty(parentId))
                {
                    customFilter += $" AND Parent_MemberId = '{parentId}'";  
                }
            if (!string.IsNullOrEmpty(username))
                {
                    int memberid = repo.GetMemberIdbysearchusername(username);
                    if (memberid != 0)
                    {
                         customFilter += $" OR Parent_MemberId = '{memberid}'";  
                    }
                   
                }   

            // string table_view, string table_field, string table_filter, string table_sort, int page_index, int page_size, string search_value, int logging_userId
            // sortColumn parameters changed to orderBy, modified by chin 17-10-2019
            DataTable result = repo.SearchList(vwName, columnsName, customFilter, orderBy, pageIndex, limit, query, isAsc, 9);

            StringBuilder JSONString = new StringBuilder();

            if (result.Rows.Count > 0 && result != null)
            {
                JSONString.Append("[");
                for (int i = 0; i < result.Rows.Count; i++)
                {
                    JSONString.Append("{");
                    for (int j = 0; j < result.Columns.Count; j++)
                    {
                        if (j < result.Columns.Count - 1)
                        {
    
                            if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            {
                                string DateFormat = Config.Define.DateFormat.DATETIME;
        
                                string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                                
                                // Append only if resultDate is not null or empty
                                if (!string.IsNullOrEmpty(resultDate))
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\",");
                                }
                                else 
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                                }
                            }
                            else if (result.Columns[j].DataType.ToString() == "System.Decimal")
                            {
                                CultureInfo culture = new CultureInfo("en-US");
                                decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString("G", culture) + "\",");
                            }
    
                            else if (result.Columns[j].DataType.ToString() == "System.String")
                            {
                                var columnValue = result.Rows[i][j]; 

                                if (columnValue == null || string.IsNullOrEmpty(columnValue.ToString()))
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                                    //JSONString.Append("-----");
                                }
                                else
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + columnValue.ToString() + "\",");
                                    //JSONString.Append(columnValue.ToString());
                                }
                            }
                            else
                            {
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + result.Rows[i][j].ToString() + "\",");
                            }
                        }
                        else if (j == result.Columns.Count - 1)
                        {
                            if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            {
                                string DateFormat = Config.Define.DateFormat.DATETIME;
                                if (result.Columns[j].ColumnName == "Date") 
                                {
                                    DateFormat = Config.Define.DateFormat.DATETIME;
                                }
                                string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\"");
                            }
                            else if (result.Columns[j].DataType.ToString() == "System.Decimal")
                            {
                                CultureInfo culture = new CultureInfo("en-US");
                                decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString(Config.Define.DateFormat.DECIMAL2) + "\"");
                            }
                            else
                            {
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + result.Rows[i][j].ToString() + "\"");
                            }
                        }
                    }
                    if (i == result.Rows.Count - 1)
                    {
                        JSONString.Append("}");
                    }
                    else
                    {
                        JSONString.Append("},");
                    }
                }
                JSONString.Append("]");
            }

            return Ok(new {
                data = JSONString.ToString().Length == 0 ? "[{}]" : JSONString.ToString(),
                count = repo.GetResultCount
            });
        }

        [HttpGet]
        public IActionResult SearchList2(string table_name, string custom_filter, string column_name, string sort_column)
        {
            // Usage
            // base.Init();
            var repo = new RepoSearch();

            string vwName = String.IsNullOrEmpty(table_name) ? String.Empty : table_name;
            string customFilter = String.IsNullOrEmpty(custom_filter) ? String.Empty : custom_filter;
            string columnsName = String.IsNullOrEmpty(column_name) ? String.Empty : column_name;
            string sortColumn = String.IsNullOrEmpty(sort_column) ? String.Empty : sort_column;
            
            string orderBy = HttpContext.Request.Query["orderBy"].ToString() ?? sortColumn; 
            string query = HttpContext.Request.Query["query"].ToString();
            int pageIndex = int.Parse(HttpContext.Request.Query["page"].ToString());
            int limit = int.Parse(HttpContext.Request.Query["limit"].ToString());
            int isAsc = int.Parse(HttpContext.Request.Query["ascending"].ToString());
            string customQueries = HttpContext.Request.Query["customQueries"].ToString();
            string [] filterQueriesArr = customQueries.Split(',');
            // string regExp = @"[^\w\d]";

            // for(int i=0; i<filterQueriesArr.Length; i++) {
            //     filterQueriesArr[i] = Regex.Replace(filterQueriesArr[i], regExp, "");
            // }

            // string table_view, string table_field, string table_filter, string table_sort, int page_index, int page_size, string search_value, int logging_userId
            // sortColumn parameters changed to orderBy, modified by chin 17-10-2019
            DataTable result = repo.SearchList(vwName, columnsName, customFilter, orderBy, pageIndex, limit, query, isAsc, 9);

            StringBuilder JSONString = new StringBuilder();

            if (result.Rows.Count > 0 && result != null)
            {
                JSONString.Append("[");
                for (int i = 0; i < result.Rows.Count; i++)
                {
                    JSONString.Append("{");
                    for (int j = 0; j < result.Columns.Count; j++)
                    {
                        if (j < result.Columns.Count - 1)
                        {
                            // if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            // {
                            //     string DateFormat = Config.Define.DateFormat.DATETIME;
                            //     if (result.Columns[j].ColumnName == "Date") 
                            //     {
                            //         DateFormat = Config.Define.DateFormat.DATE;
                            //     }
                            //     string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                            //     JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\",");
                                
                            //     var columnValue = result.Rows[i][j]; 
                            //     if (columnValue == null || string.IsNullOrEmpty(columnValue.ToString()))
                            //     {
                            //         JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                            //     }
                            //     else
                            //     {
                            //         JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + columnValue.ToString() + "\",");
                            //     }
                            // }
                            if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            {
                                string DateFormat = Config.Define.DateFormat.DATETIME;
                                // if (result.Columns[j].ColumnName == "Date") 
                                // {
                                //     DateFormat = Config.Define.DateFormat.DATETIME;
                                // }
                                string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                                
                                // Append only if resultDate is not null or empty
                                if (!string.IsNullOrEmpty(resultDate))
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\",");
                                }
                                else 
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                                }
                            }
                            else if (result.Columns[j].DataType.ToString() == "System.Decimal")
                            {
                                CultureInfo culture = new CultureInfo("en-US");
                                decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString("G", culture) + "\",");
                            }
                            // else if(result.Columns[j].DataType.ToString() == "System.Decimal")
                            // {
                            //     CultureInfo culture = new CultureInfo("en-US");
                            //     decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                            //     JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString(Config.Define.DateFormat.DECIMAL) + "\",");
                            // }

                            // else if(result.Columns[j].DataType.ToString() == "System.String")
                            // {
                            //     if(string.IsNullOrEmpty(result.Columns[j].DataType.ToString()))
                            //     {
                            //         JSONString.Append("-----");
                            //     }
                            // }
                            else if (result.Columns[j].DataType.ToString() == "System.String")
                            {
                                var columnValue = result.Rows[i][j]; 

                                if (columnValue == null || string.IsNullOrEmpty(columnValue.ToString()))
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                                    //JSONString.Append("-----");
                                }
                                else
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + columnValue.ToString() + "\",");
                                    //JSONString.Append(columnValue.ToString());
                                }
                            }
                            else
                            {
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + result.Rows[i][j].ToString() + "\",");
                            }
                        }
                        else if (j == result.Columns.Count - 1)
                        {
                            if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            {
                                string DateFormat = Config.Define.DateFormat.DATETIME;
                                if (result.Columns[j].ColumnName == "Date") 
                                {
                                    DateFormat = Config.Define.DateFormat.DATETIME;
                                }
                                string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\"");
                            }
                            else if (result.Columns[j].DataType.ToString() == "System.Decimal")
                            {
                                CultureInfo culture = new CultureInfo("en-US");
                                decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString(Config.Define.DateFormat.DECIMAL) + "\"");
                            }
                            else
                            {
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + result.Rows[i][j].ToString() + "\"");
                            }
                        }
                    }
                    if (i == result.Rows.Count - 1)
                    {
                        JSONString.Append("}");
                    }
                    else
                    {
                        JSONString.Append("},");
                    }
                }
                JSONString.Append("]");
            }

            return Ok(new {
                data = JSONString.ToString().Length == 0 ? "[{}]" : JSONString.ToString(),
                count = repo.GetResultCount
            });
        }

        public IActionResult SearchList_SP(string table_name, string custom_filter, string column_name, string sort_column)
        {
            // Usage
            var repo = new RepoSearch();

            string vwName = String.IsNullOrEmpty(table_name) ? String.Empty : table_name;
            string customFilter = String.IsNullOrEmpty(custom_filter) ? String.Empty : custom_filter;
            string columnsName = String.IsNullOrEmpty(column_name) ? String.Empty : column_name;
            //string sortColumn = String.IsNullOrEmpty(sort_column) ? String.Empty : sort_column;
            string sortColumn = !string.IsNullOrEmpty(sort_column)? sort_column: HttpContext.Request.Query["orderBy"].ToString();

            // 🔑 get asc / desc
            int isAsc = 1;
            int.TryParse(HttpContext.Request.Query["ascending"], out isAsc);

            // ❗ VERY IMPORTANT
            // If user never clicked a column, DO NOT SORT
            if (string.IsNullOrEmpty(sortColumn))
            {
                sortColumn = columnsName.Split(',')[0]; // first column = safest default
            }

            // ✅ FINAL SQL SORT STRING
            string finalSort = sortColumn + (isAsc == 1 ? " ASC" : " DESC");


            string orderBy = HttpContext.Request.Query["orderBy"].ToString() ?? sortColumn; 
            string query = HttpContext.Request.Query["query"].ToString();
            int pageIndex = int.Parse(HttpContext.Request.Query["page"].ToString());
            int limit = int.Parse(HttpContext.Request.Query["limit"].ToString());
            //int isAsc = int.Parse(HttpContext.Request.Query["ascending"].ToString());
            string customQueries = HttpContext.Request.Query["customQueries"].ToString();
            string [] filterQueriesArr = customQueries.Split(',');
            // string regExp = @"[^\w\d]";

            // for(int i=0; i<filterQueriesArr.Length; i++) {
            //     filterQueriesArr[i] = Regex.Replace(filterQueriesArr[i], regExp, "");
            // }

            // string table_view, string table_field, string table_filter, string table_sort, int page_index, int page_size, string search_value, int logging_userId
            // sortColumn parameters changed to orderBy, modified by chin 17-10-2019
            // SET @ParamObject = '9,''2023-07-01 00:00:00'',''2023-09-30 23:59:00'',9';
            DataTable result = repo.SearchList_V2(vwName, custom_filter, columnsName, "", finalSort, pageIndex, limit, query, isAsc, 9);

            StringBuilder JSONString = new StringBuilder();

            if (result.Rows.Count > 0 && result != null)
            {
                JSONString.Append("[");
                for (int i = 0; i < result.Rows.Count; i++)
                {
                    JSONString.Append("{");
                    for (int j = 0; j < result.Columns.Count; j++)
                    {
                        if (j < result.Columns.Count - 1)
                        {
                            // if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            // {
                            //     string DateFormat = Config.Define.DateFormat.DATETIME;
                            //     if (result.Columns[j].ColumnName == "Date") 
                            //     {
                            //         DateFormat = Config.Define.DateFormat.DATE;
                            //     }
                            //     string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                            //     JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\",");
                                
                            //     var columnValue = result.Rows[i][j]; 
                            //     if (columnValue == null || string.IsNullOrEmpty(columnValue.ToString()))
                            //     {
                            //         JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                            //     }
                            //     else
                            //     {
                            //         JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + columnValue.ToString() + "\",");
                            //     }
                            // }
                            if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            {
                                string DateFormat = Config.Define.DateFormat.DATETIME;
                                // if (result.Columns[j].ColumnName == "Date") 
                                // {
                                //     DateFormat = Config.Define.DateFormat.DATETIME;
                                // }
                                string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                                
                                // Append only if resultDate is not null or empty
                                if (!string.IsNullOrEmpty(resultDate))
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\",");
                                }
                                else 
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                                }
                            }
                            else if (result.Columns[j].DataType.ToString() == "System.Decimal")
                            {
                                CultureInfo culture = new CultureInfo("en-US");
                                decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString("G", culture) + "\",");
                            }
                            // else if(result.Columns[j].DataType.ToString() == "System.Decimal")
                            // {
                            //     CultureInfo culture = new CultureInfo("en-US");
                            //     decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                            //     JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString(Config.Define.DateFormat.DECIMAL) + "\",");
                            // }

                            // else if(result.Columns[j].DataType.ToString() == "System.String")
                            // {
                            //     if(string.IsNullOrEmpty(result.Columns[j].DataType.ToString()))
                            //     {
                            //         JSONString.Append("-----");
                            //     }
                            // }
                            else if (result.Columns[j].DataType.ToString() == "System.String")
                            {
                                var columnValue = result.Rows[i][j]; 

                                if (columnValue == null || string.IsNullOrEmpty(columnValue.ToString()))
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                                    //JSONString.Append("-----");
                                }
                                else
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + columnValue.ToString() + "\",");
                                    //JSONString.Append(columnValue.ToString());
                                }
                            }
                            else
                            {
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + result.Rows[i][j].ToString() + "\",");
                            }
                        }
                        else if (j == result.Columns.Count - 1)
                        {
                            if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            {
                                string DateFormat = Config.Define.DateFormat.DATETIME;
                                if (result.Columns[j].ColumnName == "Date") 
                                {
                                    DateFormat = Config.Define.DateFormat.DATETIME;
                                }
                                string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\"");
                            }
                            else if (result.Columns[j].DataType.ToString() == "System.Decimal")
                            {
                                CultureInfo culture = new CultureInfo("en-US");
                                decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString(Config.Define.DateFormat.DECIMAL2) + "\"");
                            }
                            else
                            {
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + result.Rows[i][j].ToString() + "\"");
                            }
                        }
                    }
                    if (i == result.Rows.Count - 1)
                    {
                        JSONString.Append("}");
                    }
                    else
                    {
                        JSONString.Append("},");
                    }
                }
                JSONString.Append("]");
            }

            return Ok(new {
                data = JSONString.ToString().Length == 0 ? "[{}]" : JSONString.ToString(),
                count = repo.GetResultCount
            });
        }
        #endregion dataTable
        
    // public class SearchListSPExtraRequest
    // {
    //     public string ViewKey { get; set; }
    //     public string QueryToken { get; set; }
    //     public string SortColumn { get; set; }
    //     public string Column_name { get; set; }
    //     public int? Page { get; set; }
    //     public int? Limit { get; set; }
    //     public int? Ascending { get; set; }
    //     public Dictionary<string, object> Filters { get; set; }
    // }
    //     [HttpPost]
    //     public IActionResult SearchList_SPExtra([FromBody] SearchListSPExtraRequest request)
    //     {
    //         var repo = new RepoSearch();

    //         if (string.IsNullOrEmpty(request.QueryToken))
    //             return BadRequest("Invalid query token");

    //         // Decode Base64 filters
    //         string jsonFilters;
    //         try
    //         {
    //             jsonFilters = Encoding.UTF8.GetString(Convert.FromBase64String(request.QueryToken));
    //         }
    //         catch
    //         {
    //             return BadRequest("Invalid query token");
    //         }

    //         Dictionary<string, object> filters;
    //         try
    //         {
    //             filters = JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonFilters);
    //         }
    //         catch
    //         {
    //             return BadRequest("Cannot parse filters");
    //         }

    //         string viewKey = request.ViewKey;
    //         string sort_column = request.SortColumn;
    //         string column_name = string.IsNullOrEmpty(request.Column_name)
    //             ? "MemberId,FullName,LoginUsername,Agent_PT,DateRegister,_AccType,AccTypeDescr,ReferralCode,CreditLimit,CreditAvailable,Commission,CashBalance,CreditBalance,PointBalance,Parent_Username,Parent_FullName,PlayerCount,DownlineCount,DateLastLogin,StatusDescr,RecentActiveIP"
    //             : request.Column_name;

    //         int pageIndex = request.Page ?? 1;
    //         int limit = request.Limit ?? 10;
    //         int isAsc = request.Ascending == 1 ? 1 : 0;
    //         string query = "";

    //         // Map viewKey -> SP
    //         string spName = viewKey switch
    //         {
    //             "AgentList" => "spAGBO_AgentList",
    //             "UserWallet" => "spAGBO_UserWallet",
    //             "Transactions" => "spAGBO_Transactions",
    //             _ => throw new ArgumentException("Invalid view key")
    //         };

    //         string vwName = spName;

    //         // Build custom_filter from filters
    //         string custom_filter = "";
    //         if (filters != null && filters.Count > 0)
    //         {
    //             var list = new List<string>();
    //             foreach (var kv in filters)
    //             {
    //                 if (kv.Value is string)
    //                     list.Add($"'{kv.Value}'");
    //                 else
    //                     list.Add($"{kv.Value}");
    //             }
    //             custom_filter = string.Join(",", list);
    //         }

    //         // Sort fallback
    //         string finalSort = !string.IsNullOrEmpty(sort_column) ? sort_column : "MemberId";

    //         DataTable result = repo.SearchList_V2(vwName, custom_filter, column_name, "", finalSort, pageIndex, limit, query, isAsc, 9);
    //         StringBuilder JSONString = new StringBuilder();

    //         if (result.Rows.Count > 0 && result != null)
    //         {
    //             JSONString.Append("[");
    //             for (int i = 0; i < result.Rows.Count; i++)
    //             {
    //                 JSONString.Append("{");
    //                 for (int j = 0; j < result.Columns.Count; j++)
    //                 {
    //                     if (j < result.Columns.Count - 1)
    //                     {
    //                         if (result.Columns[j].DataType.ToString() == "System.DateTime")
    //                         {
    //                             string DateFormat = Config.Define.DateFormat.DATETIME;
    //                             string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
    //                             if (!string.IsNullOrEmpty(resultDate))
    //                             {
    //                                 JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\",");
    //                             }
    //                             else 
    //                             {
    //                                 JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
    //                             }
    //                         }
    //                         else if (result.Columns[j].DataType.ToString() == "System.Decimal")
    //                         {
    //                             CultureInfo culture = new CultureInfo("en-US");
    //                             decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
    //                             JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString("G", culture) + "\",");
    //                         }
    //                         else if (result.Columns[j].DataType.ToString() == "System.String")
    //                         {
    //                             var columnValue = result.Rows[i][j]; 

    //                             if (columnValue == null || string.IsNullOrEmpty(columnValue.ToString()))
    //                             {
    //                                 JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
    //                             }
    //                             else
    //                             {
    //                                 JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + columnValue.ToString() + "\",");
    //                             }
    //                         }
    //                         else
    //                         {
    //                             JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + result.Rows[i][j].ToString() + "\",");
    //                         }
    //                     }
    //                     else if (j == result.Columns.Count - 1)
    //                     {
    //                         if (result.Columns[j].DataType.ToString() == "System.DateTime")
    //                         {
    //                             string DateFormat = Config.Define.DateFormat.DATETIME;
    //                             if (result.Columns[j].ColumnName == "Date") 
    //                             {
    //                                 DateFormat = Config.Define.DateFormat.DATETIME;
    //                             }
    //                             string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
    //                             JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\"");
    //                         }
    //                         else if (result.Columns[j].DataType.ToString() == "System.Decimal")
    //                         {
    //                             CultureInfo culture = new CultureInfo("en-US");
    //                             decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
    //                             JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString(Config.Define.DateFormat.DECIMAL2) + "\"");
    //                         }
    //                         else
    //                         {
    //                             JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + result.Rows[i][j].ToString() + "\"");
    //                         }
    //                     }
    //                 }
    //                 if (i == result.Rows.Count - 1)
    //                 {
    //                     JSONString.Append("}");
    //                 }
    //                 else
    //                 {
    //                     JSONString.Append("},");
    //                 }
    //             }
    //             JSONString.Append("]");
    //         }

    //         return Ok(new {
    //             data = JSONString.ToString().Length == 0 ? "[{}]" : JSONString.ToString(),
    //             count = repo.GetResultCount
    //         });
    //     }

        #region dataTable
        [HttpGet]
        public IActionResult SearchList_StoredProcedure(string table_name, string ParamObject, string custom_filter, string column_name, string sort_column)
        {
            // Usage
            // base.Init();
            var repo = new RepoSearch();

            string vwName = String.IsNullOrEmpty(table_name) ? String.Empty : table_name;
            string customFilter = String.IsNullOrEmpty(custom_filter) ? String.Empty : custom_filter;
            string columnsName = String.IsNullOrEmpty(column_name) ? String.Empty : column_name;
            string sortColumn = String.IsNullOrEmpty(sort_column) ? String.Empty : sort_column;
            
            string orderBy = HttpContext.Request.Query["orderBy"].ToString() ?? sortColumn; 
            string query = HttpContext.Request.Query["query"].ToString();
            int pageIndex = int.Parse(HttpContext.Request.Query["page"].ToString());
            int limit = int.Parse(HttpContext.Request.Query["limit"].ToString());
            int isAsc = int.Parse(HttpContext.Request.Query["ascending"].ToString());
            string customQueries = HttpContext.Request.Query["customQueries"].ToString();
            string [] filterQueriesArr = customQueries.Split(',');
            // string fromDate = ExtractValue(customFilter, @"\[fromDate\]>='(.*?)'");
            // string toDate = ExtractValue(customFilter, @"\[toDate\]<='(.*?)'");
            // string username = ExtractValue(customFilter, @"\[Username\]='(.*?)'");
            // string downline = ExtractValue(customFilter, @"\[Downline\]='(.*?)'");
            // if (customFilter != null){
            //     List<string> formatParams = new List<string>();
            //     if (username != null)
            //     {
            //         formatParams.Add(username);
            //     }
            //     else
            //     {
            //         formatParams.Add("''");
            //     }
            //     if (downline != null)
            //     {
            //         formatParams.Add(downline);
            //     }
            //     else
            //     {
            //         formatParams.Add("'-1'");
            //     }
            //     if (fromDate != null)
            //     {
            //         formatParams.Add($"'{fromDate}'");
            //     }
            //     else
            //     {
            //         formatParams.Add("'2000-01-01 00:00:00'");
            //     }
            //     if (toDate != null)
            //     {
            //         formatParams.Add($"'{toDate}'");
            //     }
            //     else
            //     {
            //         formatParams.Add("'9999-12-31 23:59:00'");
            //     }
            //     string formatString = string.Join(",", formatParams);
            //     ParamObject = string.Format(formatString);
            // }
            // else{
            //     ParamObject = String.Format("'{0}','{1}','{2}','{3}'", "", "-1", "2000-01-01 00:00:00","9999-12-31 23:59:00");
            // }

            //ParamObject = String.Format("'{0}','{1}','{2}','{3}'", "", "-1", "2000-01-01 00:00:00","9999-12-31 23:59:00");
            // string regExp = @"[^\w\d]";

            // for(int i=0; i<filterQueriesArr.Length; i++) {
            //     filterQueriesArr[i] = Regex.Replace(filterQueriesArr[i], regExp, "");
            // }

            // string table_view, string table_field, string table_filter, string table_sort, int page_index, int page_size, string search_value, int logging_userId
            // sortColumn parameters changed to orderBy, modified by chin 17-10-2019
            DataTable result = repo.SearchList_V2(vwName, ParamObject, columnsName, customFilter, orderBy, pageIndex, limit, query, isAsc, 9);

            StringBuilder JSONString = new StringBuilder();

            if (result.Rows.Count > 0 && result != null)
            {
                JSONString.Append("[");
                for (int i = 0; i < result.Rows.Count; i++)
                {
                    JSONString.Append("{");
                    for (int j = 0; j < result.Columns.Count; j++)
                    {
                        if (j < result.Columns.Count - 1)
                        {
                            // if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            // {
                            //     string DateFormat = Config.Define.DateFormat.DATETIME;
                            //     if (result.Columns[j].ColumnName == "Date") 
                            //     {
                            //         DateFormat = Config.Define.DateFormat.DATE;
                            //     }
                            //     string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                            //     JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\",");
                                
                            //     var columnValue = result.Rows[i][j]; 
                            //     if (columnValue == null || string.IsNullOrEmpty(columnValue.ToString()))
                            //     {
                            //         JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                            //     }
                            //     else
                            //     {
                            //         JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + columnValue.ToString() + "\",");
                            //     }
                            // }
                            if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            {
                                string DateFormat = Config.Define.DateFormat.DATETIME;
                                if (result.Columns[j].ColumnName == "Date") 
                                {
                                    DateFormat = Config.Define.DateFormat.DATETIME;
                                }
                                string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                                
                                // Append only if resultDate is not null or empty
                                if (!string.IsNullOrEmpty(resultDate))
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\",");
                                }
                                else 
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                                }
                            }
                            else if (result.Columns[j].DataType.ToString() == "System.Decimal")
                            {
                                CultureInfo culture = new CultureInfo("en-US");
                                decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString("G", culture) + "\",");
                            }
                            // else if(result.Columns[j].DataType.ToString() == "System.Decimal")
                            // {
                            //     CultureInfo culture = new CultureInfo("en-US");
                            //     decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                            //     JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString(Config.Define.DateFormat.DECIMAL) + "\",");
                            // }

                            // else if(result.Columns[j].DataType.ToString() == "System.String")
                            // {
                            //     if(string.IsNullOrEmpty(result.Columns[j].DataType.ToString()))
                            //     {
                            //         JSONString.Append("-----");
                            //     }
                            // }
                            else if (result.Columns[j].DataType.ToString() == "System.String")
                            {
                                var columnValue = result.Rows[i][j]; 

                                if (columnValue == null || string.IsNullOrEmpty(columnValue.ToString()))
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                                    //JSONString.Append("-----");
                                }
                                else
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + columnValue.ToString() + "\",");
                                    //JSONString.Append(columnValue.ToString());
                                }
                            }
                            else
                            {
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + result.Rows[i][j].ToString() + "\",");
                            }
                        }
                        else if (j == result.Columns.Count - 1)
                        {
                            if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            {
                                string DateFormat = Config.Define.DateFormat.DATETIME;
                                if (result.Columns[j].ColumnName == "Date") 
                                {
                                    DateFormat = Config.Define.DateFormat.DATE;
                                }
                                string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\"");
                            }
                            else if(result.Columns[j].DataType.ToString() == "System.Decimal")
                            {
                                CultureInfo culture = new CultureInfo("en-US");
                                decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString(Config.Define.DateFormat.DECIMAL) + "\"");
                            }
                            else
                            {
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + result.Rows[i][j].ToString() + "\"");
                            }
                        }
                    }
                    if (i == result.Rows.Count - 1)
                    {
                        JSONString.Append("}");
                    }
                    else
                    {
                        JSONString.Append("},");
                    }
                }
                JSONString.Append("]");
            }

            return Ok(new {
              data = JSONString.ToString().Length == 0 ? "[{}]" : JSONString.ToString(),
              count = repo.GetResultCount
            });
        }
        #endregion dataTable

        #region dataTable
        [HttpGet]
        public IActionResult SearchList_StoredProcedure_MemberReport(string table_name, string param_object, string custom_filter, string column_name, string sort_column)
        {
            // Usage
            // base.Init();
            var repo = new RepoSearch();

            string vwName = String.IsNullOrEmpty(table_name) ? String.Empty : table_name;
            string customFilter = String.IsNullOrEmpty(custom_filter) ? String.Empty : custom_filter;
            string columnsName = String.IsNullOrEmpty(column_name) ? String.Empty : column_name;
            string sortColumn = String.IsNullOrEmpty(sort_column) ? String.Empty : sort_column;
            
            string orderBy = HttpContext.Request.Query["orderBy"].ToString() ?? sortColumn; 
            string query = HttpContext.Request.Query["query"].ToString();
            int pageIndex = int.Parse(HttpContext.Request.Query["page"].ToString());
            int limit = int.Parse(HttpContext.Request.Query["limit"].ToString());
            int isAsc = int.Parse(HttpContext.Request.Query["ascending"].ToString());
            string customQueries = HttpContext.Request.Query["customQueries"].ToString();
            string [] filterQueriesArr = customQueries.Split(',');
            string ParamObject = String.IsNullOrEmpty(param_object) ? String.Empty : param_object;;
            string fromDate = ExtractValue(customFilter, @"\[fromDate\]>='(.*?)'");
            string toDate = ExtractValue(customFilter, @"\[toDate\]<='(.*?)'");
            string usernames = ExtractValue(customFilter, @"\[Usernames\]='(.*?)'");
            string gameVendors = ExtractValue(customFilter, @"\[GameVendors\]='(.*?)'");
            string gameCategories = ExtractValue(customFilter, @"\[GameCategories\]='(.*?)'");
            DateTime StartDate = DateTime.Now.AddDays(-30);
            string startDate = StartDate.ToString("yyyy-MM-dd HH:mm:ss");
            DateTime EndDate = DateTime.Now;
            string endDate = EndDate.ToString("yyyy-MM-dd HH:mm:ss");
            if (customFilter != null){
                List<string> formatParams = new List<string>();
                if (usernames != null)
                {
                    formatParams.Add($"'{usernames}'");
                }
                else
                {
                    formatParams.Add("''");
                }
                if (gameVendors != null)
                {
                    formatParams.Add($"'{gameVendors}'");
                }
                else
                {
                    formatParams.Add("''");
                }
                if (gameCategories != null)
                {
                    formatParams.Add($"'{gameCategories}'");
                }
                else
                {
                    formatParams.Add("''");
                }
                if (fromDate != null)
                {
                    formatParams.Add($"'{fromDate}'");
                }
                else
                {
                    formatParams.Add($"'{startDate}'");
                }
                if (toDate != null)
                {
                    formatParams.Add($"'{toDate}'");
                }
                else
                {
                    formatParams.Add($"'{endDate}'");
                }
                string formatString = string.Join(",", formatParams);
                ParamObject = string.Format(formatString);
            }
            else{
                ParamObject = String.Format("'{0}','{1}','{2}','{3}','{4}'", "","", "", $"'{startDate}'",$"'{endDate}'");
            }

            //ParamObject = String.Format("'{0}','{1}','{2}','{3}'", "", "-1", "2000-01-01 00:00:00","9999-12-31 23:59:00");
            // string regExp = @"[^\w\d]";

            // for(int i=0; i<filterQueriesArr.Length; i++) {
            //     filterQueriesArr[i] = Regex.Replace(filterQueriesArr[i], regExp, "");
            // }

            // string table_view, string table_field, string table_filter, string table_sort, int page_index, int page_size, string search_value, int logging_userId
            // sortColumn parameters changed to orderBy, modified by chin 17-10-2019
            DataTable result = repo.SearchList_V2_MemberReport(vwName, ParamObject, columnsName, customFilter, orderBy, pageIndex, limit, query, isAsc, 9);

            StringBuilder JSONString = new StringBuilder();

            if (result.Rows.Count > 0 && result != null)
            {
                JSONString.Append("[");
                for (int i = 0; i < result.Rows.Count; i++)
                {
                    JSONString.Append("{");
                    for (int j = 0; j < result.Columns.Count; j++)
                    {
                        if (j < result.Columns.Count - 1)
                        {
                            // if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            // {
                            //     string DateFormat = Config.Define.DateFormat.DATETIME;
                            //     if (result.Columns[j].ColumnName == "Date") 
                            //     {
                            //         DateFormat = Config.Define.DateFormat.DATE;
                            //     }
                            //     string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                            //     JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\",");
                                
                            //     var columnValue = result.Rows[i][j]; 
                            //     if (columnValue == null || string.IsNullOrEmpty(columnValue.ToString()))
                            //     {
                            //         JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                            //     }
                            //     else
                            //     {
                            //         JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + columnValue.ToString() + "\",");
                            //     }
                            // }
                            if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            {
                                string DateFormat = Config.Define.DateFormat.DATETIME;
                                if (result.Columns[j].ColumnName == "Date") 
                                {
                                    DateFormat = Config.Define.DateFormat.DATETIME;
                                }
                                string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                                
                                // Append only if resultDate is not null or empty
                                if (!string.IsNullOrEmpty(resultDate))
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\",");
                                }
                                else 
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                                }
                            }
                            else if (result.Columns[j].DataType.ToString() == "System.Decimal")
                            {
                                CultureInfo culture = new CultureInfo("en-US");
                                decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString("G", culture) + "\",");
                            }
                            // else if(result.Columns[j].DataType.ToString() == "System.Decimal")
                            // {
                            //     CultureInfo culture = new CultureInfo("en-US");
                            //     decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                            //     JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString(Config.Define.DateFormat.DECIMAL) + "\",");
                            // }

                            // else if(result.Columns[j].DataType.ToString() == "System.String")
                            // {
                            //     if(string.IsNullOrEmpty(result.Columns[j].DataType.ToString()))
                            //     {
                            //         JSONString.Append("-----");
                            //     }
                            // }
                            else if (result.Columns[j].DataType.ToString() == "System.String")
                            {
                                var columnValue = result.Rows[i][j]; 

                                if (columnValue == null || string.IsNullOrEmpty(columnValue.ToString()))
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                                    //JSONString.Append("-----");
                                }
                                else
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + columnValue.ToString() + "\",");
                                    //JSONString.Append(columnValue.ToString());
                                }
                            }
                            else
                            {
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + result.Rows[i][j].ToString() + "\",");
                            }
                        }
                        else if (j == result.Columns.Count - 1)
                        {
                            if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            {
                                string DateFormat = Config.Define.DateFormat.DATETIME;
                                if (result.Columns[j].ColumnName == "Date") 
                                {
                                    DateFormat = Config.Define.DateFormat.DATE;
                                }
                                string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\"");
                            }
                            else if(result.Columns[j].DataType.ToString() == "System.Decimal")
                            {
                                CultureInfo culture = new CultureInfo("en-US");
                                decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString(Config.Define.DateFormat.DECIMAL) + "\"");
                            }
                            else
                            {
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + result.Rows[i][j].ToString() + "\"");
                            }
                        }
                    }
                    if (i == result.Rows.Count - 1)
                    {
                        JSONString.Append("}");
                    }
                    else
                    {
                        JSONString.Append("},");
                    }
                }
                JSONString.Append("]");
            }

            return Ok(new {
              data = JSONString.ToString().Length == 0 ? "[{}]" : JSONString.ToString(),
              count = repo.GetResultCount
            });
        }
        #endregion dataTable
        #region dataTable
        [HttpGet]
        public IActionResult SearchList_StoredProcedure_GameCategoryReport(string table_name, string param_object, string custom_filter, string column_name, string sort_column)
        {
            // Usage
            // base.Init();
            var repo = new RepoSearch();

            string vwName = String.IsNullOrEmpty(table_name) ? String.Empty : table_name;
            string customFilter = String.IsNullOrEmpty(custom_filter) ? String.Empty : custom_filter;
            string columnsName = String.IsNullOrEmpty(column_name) ? String.Empty : column_name;
            string sortColumn = String.IsNullOrEmpty(sort_column) ? String.Empty : sort_column;
            
            string orderBy = HttpContext.Request.Query["orderBy"].ToString() ?? sortColumn; 
            string query = HttpContext.Request.Query["query"].ToString();
            int pageIndex = int.Parse(HttpContext.Request.Query["page"].ToString());
            int limit = int.Parse(HttpContext.Request.Query["limit"].ToString());
            int isAsc = int.Parse(HttpContext.Request.Query["ascending"].ToString());
            string customQueries = HttpContext.Request.Query["customQueries"].ToString();
            string [] filterQueriesArr = customQueries.Split(',');
            string ParamObject = String.IsNullOrEmpty(param_object) ? String.Empty : param_object;;
            string fromDate = ExtractValue(customFilter, @"\[fromDate\]>='(.*?)'");
            string toDate = ExtractValue(customFilter, @"\[toDate\]<='(.*?)'");
            string gamename = ExtractValue(customFilter, @"\[GameName\]='(.*?)'");
            DateTime StartDate = DateTime.Now.AddDays(-30);
            string startDate = StartDate.ToString("yyyy-MM-dd HH:mm:ss");
            DateTime EndDate = DateTime.Now;
            string endDate = EndDate.ToString("yyyy-MM-dd HH:mm:ss");
            if (customFilter != null){
                List<string> formatParams = new List<string>();
                if (gamename != null)
                {
                    formatParams.Add($"'{gamename}'");
                }
                else
                {
                    formatParams.Add("''");
                }
                if (fromDate != null)
                {
                    formatParams.Add($"'{fromDate}'");
                }
                else
                {
                    formatParams.Add($"'{startDate}'");
                }
                if (toDate != null)
                {
                    formatParams.Add($"'{toDate}'");
                }
                else
                {
                    formatParams.Add($"'{endDate}'");
                }
                string formatString = string.Join(",", formatParams);
                ParamObject = string.Format(formatString);
            }
            else{
                ParamObject = String.Format("'{0}','{1}','{2}'", "", $"'{startDate}'",$"'{endDate}'");
            }

            //ParamObject = String.Format("'{0}','{1}','{2}','{3}'", "", "-1", "2000-01-01 00:00:00","9999-12-31 23:59:00");
            // string regExp = @"[^\w\d]";

            // for(int i=0; i<filterQueriesArr.Length; i++) {
            //     filterQueriesArr[i] = Regex.Replace(filterQueriesArr[i], regExp, "");
            // }

            // string table_view, string table_field, string table_filter, string table_sort, int page_index, int page_size, string search_value, int logging_userId
            // sortColumn parameters changed to orderBy, modified by chin 17-10-2019
            DataTable result = repo.SearchList_V2_MemberReport(vwName, ParamObject, columnsName, customFilter, orderBy, pageIndex, limit, query, isAsc, 9);

            StringBuilder JSONString = new StringBuilder();

            if (result.Rows.Count > 0 && result != null)
            {
                JSONString.Append("[");
                for (int i = 0; i < result.Rows.Count; i++)
                {
                    JSONString.Append("{");
                    for (int j = 0; j < result.Columns.Count; j++)
                    {
                        if (j < result.Columns.Count - 1)
                        {
                            // if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            // {
                            //     string DateFormat = Config.Define.DateFormat.DATETIME;
                            //     if (result.Columns[j].ColumnName == "Date") 
                            //     {
                            //         DateFormat = Config.Define.DateFormat.DATE;
                            //     }
                            //     string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                            //     JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\",");
                                
                            //     var columnValue = result.Rows[i][j]; 
                            //     if (columnValue == null || string.IsNullOrEmpty(columnValue.ToString()))
                            //     {
                            //         JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                            //     }
                            //     else
                            //     {
                            //         JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + columnValue.ToString() + "\",");
                            //     }
                            // }
                            if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            {
                                string DateFormat = Config.Define.DateFormat.DATETIME;
                                if (result.Columns[j].ColumnName == "Date") 
                                {
                                    DateFormat = Config.Define.DateFormat.DATETIME;
                                }
                                string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                                
                                // Append only if resultDate is not null or empty
                                if (!string.IsNullOrEmpty(resultDate))
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\",");
                                }
                                else 
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                                }
                            }
                            else if (result.Columns[j].DataType.ToString() == "System.Decimal")
                            {
                                CultureInfo culture = new CultureInfo("en-US");
                                decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString("G", culture) + "\",");
                            }
                            // else if(result.Columns[j].DataType.ToString() == "System.Decimal")
                            // {
                            //     CultureInfo culture = new CultureInfo("en-US");
                            //     decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                            //     JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString(Config.Define.DateFormat.DECIMAL) + "\",");
                            // }

                            // else if(result.Columns[j].DataType.ToString() == "System.String")
                            // {
                            //     if(string.IsNullOrEmpty(result.Columns[j].DataType.ToString()))
                            //     {
                            //         JSONString.Append("-----");
                            //     }
                            // }
                            else if (result.Columns[j].DataType.ToString() == "System.String")
                            {
                                var columnValue = result.Rows[i][j]; 

                                if (columnValue == null || string.IsNullOrEmpty(columnValue.ToString()))
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                                    //JSONString.Append("-----");
                                }
                                else
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + columnValue.ToString() + "\",");
                                    //JSONString.Append(columnValue.ToString());
                                }
                            }
                            else
                            {
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + result.Rows[i][j].ToString() + "\",");
                            }
                        }
                        else if (j == result.Columns.Count - 1)
                        {
                            if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            {
                                string DateFormat = Config.Define.DateFormat.DATETIME;
                                if (result.Columns[j].ColumnName == "Date") 
                                {
                                    DateFormat = Config.Define.DateFormat.DATE;
                                }
                                string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\"");
                            }
                            else if(result.Columns[j].DataType.ToString() == "System.Decimal")
                            {
                                CultureInfo culture = new CultureInfo("en-US");
                                decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString(Config.Define.DateFormat.DECIMAL) + "\"");
                            }
                            else
                            {
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + result.Rows[i][j].ToString() + "\"");
                            }
                        }
                    }
                    if (i == result.Rows.Count - 1)
                    {
                        JSONString.Append("}");
                    }
                    else
                    {
                        JSONString.Append("},");
                    }
                }
                JSONString.Append("]");
            }

            return Ok(new {
              data = JSONString.ToString().Length == 0 ? "[{}]" : JSONString.ToString(),
              count = repo.GetResultCount
            });
        }
        #endregion dataTable

        #region dataTable
        [HttpGet]
        public IActionResult SearchList_StoredProcedure_FirstDepositReport(string table_name, string param_object, string custom_filter, string column_name, string sort_column)
        {
            // Usage
            // base.Init();
            var repo = new RepoSearch();

            string vwName = String.IsNullOrEmpty(table_name) ? String.Empty : table_name;
            string customFilter = String.IsNullOrEmpty(custom_filter) ? String.Empty : custom_filter;
            string columnsName = String.IsNullOrEmpty(column_name) ? String.Empty : column_name;
            string sortColumn = String.IsNullOrEmpty(sort_column) ? String.Empty : sort_column;
            
            string orderBy = HttpContext.Request.Query["orderBy"].ToString() ?? sortColumn; 
            string query = HttpContext.Request.Query["query"].ToString();
            int pageIndex = int.Parse(HttpContext.Request.Query["page"].ToString());
            int limit = int.Parse(HttpContext.Request.Query["limit"].ToString());
            int isAsc = int.Parse(HttpContext.Request.Query["ascending"].ToString());
            string customQueries = HttpContext.Request.Query["customQueries"].ToString();
            string [] filterQueriesArr = customQueries.Split(',');
            string ParamObject = String.IsNullOrEmpty(param_object) ? String.Empty : param_object;;
            // string fromDate = ExtractValue(customFilter, @"\[fromDate\]>='(.*?)'");
            // string toDate = ExtractValue(customFilter, @"\[toDate\]<='(.*?)'");
            string username = ExtractValue(customFilter, @"\[Username\]='(.*?)'");
            string downline = ExtractValue(customFilter, @"\[Downline\]='(.*?)'");
            // DateTime StartDate = DateTime.Now.AddDays(-30);
            // string startDate = StartDate.ToString("yyyy-MM-dd HH:mm:ss");
            // DateTime EndDate = DateTime.Now;
            // string endDate = EndDate.ToString("yyyy-MM-dd HH:mm:ss");
            if (customFilter != null){
                List<string> formatParams = new List<string>();
                if (username != null)
                {
                    formatParams.Add($"'{username}'");
                }
                else
                {
                    formatParams.Add("''");
                }
                if (downline != null)
                {
                    formatParams.Add($"'{downline}'");
                }
                else
                {
                    formatParams.Add("'-1'");
                }
                // if (fromDate != null)
                // {
                //     formatParams.Add($"'{fromDate}'");
                // }
                // else
                // {
                //     formatParams.Add($"'{startDate}'");
                // }
                // if (toDate != null)
                // {
                //     formatParams.Add($"'{toDate}'");
                // }
                // else
                // {
                //     formatParams.Add($"'{endDate}'");
                // }
                string formatString = string.Join(",", formatParams);
                ParamObject = string.Format(formatString);
            }
            else{
                ParamObject = String.Format("'{0}','{1}'", "","-1");
            }

            string downlineRegex = @" AND \[Downline\]='(-?\d+)'";
            string usernameRegex = @" AND \[Username\]='(.*?)'";
            customFilter = Regex.Replace(customFilter, usernameRegex, String.Empty);
            customFilter = Regex.Replace(customFilter, downlineRegex, String.Empty);
            //ParamObject = String.Format("'{0}','{1}','{2}','{3}'", "", "-1", "2000-01-01 00:00:00","9999-12-31 23:59:00");
            // string regExp = @"[^\w\d]";

            // for(int i=0; i<filterQueriesArr.Length; i++) {
            //     filterQueriesArr[i] = Regex.Replace(filterQueriesArr[i], regExp, "");
            // }

            // string table_view, string table_field, string table_filter, string table_sort, int page_index, int page_size, string search_value, int logging_userId
            // sortColumn parameters changed to orderBy, modified by chin 17-10-2019
            DataTable result = repo.SearchList_V2_FirstDepositReport(vwName, ParamObject, columnsName, customFilter, orderBy, pageIndex, limit, query, isAsc, 9);

            StringBuilder JSONString = new StringBuilder();

            if (result.Rows.Count > 0 && result != null)
            {
                JSONString.Append("[");
                for (int i = 0; i < result.Rows.Count; i++)
                {
                    JSONString.Append("{");
                    for (int j = 0; j < result.Columns.Count; j++)
                    {
                        if (j < result.Columns.Count - 1)
                        {
                            // if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            // {
                            //     string DateFormat = Config.Define.DateFormat.DATETIME;
                            //     if (result.Columns[j].ColumnName == "Date") 
                            //     {
                            //         DateFormat = Config.Define.DateFormat.DATE;
                            //     }
                            //     string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                            //     JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\",");
                                
                            //     var columnValue = result.Rows[i][j]; 
                            //     if (columnValue == null || string.IsNullOrEmpty(columnValue.ToString()))
                            //     {
                            //         JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                            //     }
                            //     else
                            //     {
                            //         JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + columnValue.ToString() + "\",");
                            //     }
                            // }
                            if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            {
                                string DateFormat = Config.Define.DateFormat.DATETIME;
                                if (result.Columns[j].ColumnName == "Date") 
                                {
                                    DateFormat = Config.Define.DateFormat.DATETIME;
                                }
                                string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                                
                                // Append only if resultDate is not null or empty
                                if (!string.IsNullOrEmpty(resultDate))
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\",");
                                }
                                else 
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                                }
                            }
                            else if (result.Columns[j].DataType.ToString() == "System.Decimal")
                            {
                                CultureInfo culture = new CultureInfo("en-US");
                                decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString("G", culture) + "\",");
                            }
                            // else if(result.Columns[j].DataType.ToString() == "System.Decimal")
                            // {
                            //     CultureInfo culture = new CultureInfo("en-US");
                            //     decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                            //     JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString(Config.Define.DateFormat.DECIMAL) + "\",");
                            // }

                            // else if(result.Columns[j].DataType.ToString() == "System.String")
                            // {
                            //     if(string.IsNullOrEmpty(result.Columns[j].DataType.ToString()))
                            //     {
                            //         JSONString.Append("-----");
                            //     }
                            // }
                            else if (result.Columns[j].DataType.ToString() == "System.String")
                            {
                                var columnValue = result.Rows[i][j]; 

                                if (columnValue == null || string.IsNullOrEmpty(columnValue.ToString()))
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + "------" + "\",");
                                    //JSONString.Append("-----");
                                }
                                else
                                {
                                    JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + columnValue.ToString() + "\",");
                                    //JSONString.Append(columnValue.ToString());
                                }
                            }
                            else
                            {
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + result.Rows[i][j].ToString() + "\",");
                            }
                        }
                        else if (j == result.Columns.Count - 1)
                        {
                            if (result.Columns[j].DataType.ToString() == "System.DateTime")
                            {
                                string DateFormat = Config.Define.DateFormat.DATETIME;
                                if (result.Columns[j].ColumnName == "Date") 
                                {
                                    DateFormat = Config.Define.DateFormat.DATE;
                                }
                                string resultDate = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? "" : ((DateTime)result.Rows[i][j]).ToString(DateFormat); 
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultDate + "\"");
                            }
                            else if(result.Columns[j].DataType.ToString() == "System.Decimal")
                            {
                                CultureInfo culture = new CultureInfo("en-US");
                                decimal resultValue = (string.IsNullOrEmpty(result.Rows[i][j].ToString())) ? 0.0m : Decimal.Parse(result.Rows[i][j].ToString());
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + resultValue.ToString(Config.Define.DateFormat.DECIMAL) + "\"");
                            }
                            else
                            {
                                JSONString.Append("\"" + result.Columns[j].ColumnName.ToString() + "\":" + "\"" + result.Rows[i][j].ToString() + "\"");
                            }
                        }
                    }
                    if (i == result.Rows.Count - 1)
                    {
                        JSONString.Append("}");
                    }
                    else
                    {
                        JSONString.Append("},");
                    }
                }
                JSONString.Append("]");
            }

            return Ok(new {
              data = JSONString.ToString().Length == 0 ? "[{}]" : JSONString.ToString(),
              count = repo.GetResultCount
            });
        }
        #endregion dataTable

        static string ExtractValue(string input, string pattern)
        {
            Regex regex = new Regex(pattern);
            Match match = regex.Match(input);
            return match.Success ? match.Groups[1].Value : null;
        }
        
        private readonly LocService SharedLocalizer;

        public APIController(LocService localizer)
        {
            SharedLocalizer = localizer;
        }

        [HttpPost]
        public IActionResult AdjustBalance([FromBody] AdjustBalanceRequest request)
        {
            base.Init();
            var repo = new RepoAgent();
            string error = string.Empty;
            decimal amount = request.AdjustmentValue;
            int currencyId = base.PROFILE.BaseCurrency;
            //request.CurrencyId;
            string remark = request.Remark ?? "";
            request.AdjustmentValue = (request.AdjustmentType == "-") ? (-amount) : amount;
            long id = repo.UpdateAdjustmentValue(request.MemberId, request.AdjustmentValue, currencyId, remark, base.PROFILE.ID);

            if (id == Config.Define.Database.ERROR_ID)
            {
                error = @SharedLocalizer.GetLocalizedHtmlString(repo.GetErrorMessage);
                return Ok(new { success = false, message = error }); 
            }

            return Ok(new { success = true }); 
        }
        public class AdjustBalanceRequest
        {
            public long MemberId { get; set; }
            public decimal AdjustmentValue { get; set; }
            public string AdjustmentType { get; set; }
            public int CurrencyId { get; set; }
            public string Remark { get; set; }
        }
        
        [HttpGet]
        public IActionResult GetUsers()
        {
            List<User> _users = new List<User>
            {
                new User { Id = 1, Name = "John Doe", Email = "john@example.com" },
                new User { Id = 2, Name = "Jane Smith", Email = "jane@example.com" }
            };
            return Ok(_users);
        }

        [HttpGet]
        public IActionResult GetAccountChange(long memberId, DateTime? dateFrom, DateTime? dateTo, string type,string wallettype, string status)
        {
            base.Init();
            int currencyId = 0;
            //base.PROFILE.BaseCurrency;
            long userId = base.PROFILE.MemberId;
            try
            {
                if (!dateFrom.HasValue && !dateTo.HasValue)
                {
                    dateFrom = DateTime.Today;
                    dateTo = DateTime.Today.AddDays(1).AddTicks(-1);
                }

                type = type ?? "";
                status = status ?? "";
                wallettype = wallettype ?? "";
                var repo = new RepoSearch();
                var list = repo.GetAccountChange(memberId, dateFrom, dateTo, type, wallettype, status, currencyId, userId);
                var resultList = list.AsEnumerable().Select(r => new
                {
                    TransId=r["TransId"],
                    Amount = r["Amount"],
                    BalBefore = r["BalBefore"],
                    BalAfter = r["BalAfter"],
                    CurrencyId = r["CurrencyId"],
                    CurrencyName = r["CurrencyName"],
                    DateCreate = r["DateCreate"],
                    MemberId = r["MemberId"],
                    TransType = r["TransType"],
                    TransTypeName = r["TransTypeName"],
                    TransDescr = r["TransDescr"],
                    StatusDescr = r["StatusDescr"],
                    WalletDescr = r["WalletDescr"],
                    BaseRate = r["BaseRate"],
                    BaseAmount = r["BaseAmount"],
                    //Vendor = r["Vendor"],
                    //Game = r["Game"],
                    //Campaign = r["Campaign"],
                    //SenderMemberId = r["SenderMemberId"],
                    //SenderUsername = r["SenderUsername"],
                    //ReceiverMemberId = r["ReceiverMemberId"],
                    //ReceiverUsername = r["ReceiverUsername"],
                }).ToList();
                return Json(resultList);
            }
            catch (Exception ex)
            {
                // Log the exception or return it for debugging
                return StatusCode(500, new { message = ex.Message, stack = ex.StackTrace });
            }
        }

        [HttpGet]
        public IActionResult GetDepositWithdraw(long memberId, DateTime? dateFrom, DateTime? dateTo, string type, string status)
        {
            base.Init();
            int currencyId = base.PROFILE.BaseCurrency;
            long userId = base.PROFILE.MemberId;
            try
            {
                if (!dateFrom.HasValue && !dateTo.HasValue)
                {
                    dateFrom = DateTime.Today;
                    dateTo = DateTime.Today.AddDays(1).AddTicks(-1);
                }

                type = type ?? "";
                status = status ?? "";

                var repo = new RepoSearch();
                var list = repo.GetDepositWithdraw(memberId, dateFrom, dateTo, type,status, currencyId, userId);
                var resultList = list.AsEnumerable().Select(r => new
                {
                    TransId=r["TransId"],
                    Amount = r["Amount"],
                    BalBefore = r["BalBefore"],
                    BalAfter = r["BalAfter"],
                    CurrencyId = r["CurrencyId"],
                    CurrencyName = r["CurrencyName"],
                    DateCreate = r["DateCreate"],
                    MemberId = r["MemberId"],
                    TransType = r["TransType"],
                    TransTypeName = r["TransTypeName"],
                    StatusDescr = r["StatusDescr"],
                    TransCode = r["TransCode"],
                    Vendor = r["Vendor"],
                    ChannelType = r["ChannelType"],
                    WalletBank = r["WalletBank"],
                    BankAccNo = r["BankAccNo"],
                    BankAccName = r["BankAccName"],
                    DateRequest = r["DateRequest"],
                    DateConfirm = r["DateConfirm"],
                    RemoteIP = r["RemoteIP"],
                }).ToList();
                return Json(resultList);
            }
            catch (Exception ex)
            {
                // Log the exception or return it for debugging
                return StatusCode(500, new { message = ex.Message, stack = ex.StackTrace });
            }
        }

        [HttpGet]
        public IActionResult GetWithdrawAccount(long memberId, DateTime? dateFrom, DateTime? dateTo)
        {
            base.Init();
            int currencyId = base.PROFILE.BaseCurrency;
            long userId = base.PROFILE.MemberId;
            try
            {
                if (!dateFrom.HasValue && !dateTo.HasValue)
                {
                    dateFrom = DateTime.Today;
                    dateTo = DateTime.Today.AddDays(1).AddTicks(-1);
                }

                var repo = new RepoSearch();
                var list = repo.GetWithdrawAccount(memberId,dateFrom, dateTo, userId);
                var resultList = list.AsEnumerable().Select(r => new
                {
                    MemberId = r["MemberId"],
                    WBankId = r["WBankId"],
                    WBankName = r["WBankName"],
                    AccNo = r["AccNo"],
                    AccName = r["AccName"],
                    Descr = r["Descr"],
                    LastTransDate = r["LastTransDate"],
                    LastTransAmt = r["LastTransAmt"],
                    Status = r["Status"],
                    ExtTransCode = r["ExtTransCode"],
                    DateCreate = r["DateCreate"],
                    StatusDescr= r["StatusDescr"]
                }).ToList();
                return Json(resultList);
            }
            catch (Exception ex)
            {
                // Log the exception or return it for debugging
                return StatusCode(500, new { message = ex.Message, stack = ex.StackTrace });
            }
        }

        [HttpGet]
        public IActionResult GetMemberSession2(long memberId, DateTime? dateFrom, DateTime? dateTo)
        {
            base.Init();
            int currencyId = base.PROFILE.BaseCurrency;
            long userId = base.PROFILE.MemberId;
            try
            {
                if (!dateFrom.HasValue && !dateTo.HasValue)
                {
                    dateFrom = DateTime.Today;
                    dateTo = DateTime.Today.AddDays(1).AddTicks(-1);
                }

                var repo = new RepoSearch();
                var list = repo.GetMemberSession2(memberId, dateFrom, dateTo, userId);
                var resultList = list.AsEnumerable().Select(r => new
                {
                    USessionId = r["USessionId"],
                    MemberId = r["MemberId"],
                    LoginUsername = r["LoginUsername"],
                    Date = r["Date"],
                    SessionCode = r["SessionCode"],
                    ClientIdentifier = r["ClientIdentifier"],
                    RemoteIPAddr = r["RemoteIPAddr"],
                    RemoteAgent = r["RemoteAgent"],
                    RemoteLocation = r["RemoteLocation"],
                    RemoteCordinate = r["RemoteCordinate"],
                    RemoteTimezone = r["RemoteTimezone"],
                    RemoteISP = r["RemoteISP"]
                }).ToList();
                return Json(resultList);
            }
            catch (Exception ex)
            {
                // Log the exception or return it for debugging
                return StatusCode(500, new { message = ex.Message, stack = ex.StackTrace });
            }
        }

        [HttpGet]
        public IActionResult GetPromotionRecord(long memberId, DateTime? dateFrom, DateTime? dateTo)
        {
            base.Init();
            int currencyId = base.PROFILE.BaseCurrency;
            long userId = base.PROFILE.MemberId;
            try
            {
                if (!dateFrom.HasValue && !dateTo.HasValue)
                {
                    dateFrom = DateTime.Today;
                    dateTo = DateTime.Today.AddDays(1).AddTicks(-1);
                }

                var repo = new RepoSearch();
                var list = repo.GetPromotioncampaign(memberId, dateFrom, dateTo, userId);
                var resultList = list.AsEnumerable().Select(r => new
                {
                    CContributorId = r["CContributorId"],
                    CampaignId = r["CampaignId"],
                    CampaignName = r["CampaignName"],
                    ActivityName = r["ActivityName"],
                    DateJoin = r["DateJoin"],
                    DateExpiry = r["DateExpiry"],
                    TurnoverLimit = r["TurnoverLimit"],
                    GameTurnover = r["GameTurnover"],
                    TransferIn = r["TransferIn"],
                    TransferOut = r["TransferOut"],
                    BonusIn = r["BonusIn"],
                    StatusDescr = r["StatusDescr"],
                    GameStake = r["GameStake"],
                    GamePayout = r["GamePayout"],
                    GameProfit = r["GameProfit"],
                    GameTurnoDateExitver = r["DateExit"],
                }).ToList();
                return Json(resultList);
            }
            catch (Exception ex)
            {
                // Log the exception or return it for debugging
                return StatusCode(500, new { message = ex.Message, stack = ex.StackTrace });
            }
        }

        [HttpGet]
        public IActionResult GetWalletTransfer(long memberId, DateTime? dateFrom, DateTime? dateTo)
        {
            base.Init();
            int currencyId = base.PROFILE.BaseCurrency;
            long userId = base.PROFILE.MemberId;
            try
            {
                if (!dateFrom.HasValue && !dateTo.HasValue)
                {
                    dateFrom = DateTime.Today;
                    dateTo = DateTime.Today.AddDays(1).AddTicks(-1);
                }

                var repo = new RepoSearch();
                var list = repo.GetWalletTransfer(memberId, dateFrom, dateTo, userId);
                var resultList = list.AsEnumerable().Select(r => new
                {
                    TransId = r["TransId"],
                    DateCreate = r["DateCreate"],
                    CurrencyName = r["CurrencyName"],
                    Amount = r["Amount"],
                    SenderUsername = r["SenderUsername"],
                    SenderAccTypeDescr = r["SenderAccTypeDescr"],
                    SenderBalBefore = r["SenderBalBefore"],
                    SenderBalAfter = r["SenderBalAfter"],
                    ReceiverUsername = r["ReceiverUsername"],
                    ReceiverAccTypeDescr = r["ReceiverAccTypeDescr"],
                    ReceiverBalBefore = r["ReceiverBalBefore"],
                    ReceiverBalAfter = r["ReceiverBalAfter"],
                    StatusDescr = r["StatusDescr"]
                }).ToList();
                return Json(resultList);
            }
            catch (Exception ex)
            {
                // Log the exception or return it for debugging
                return StatusCode(500, new { message = ex.Message, stack = ex.StackTrace });
            }
        }

        [HttpGet]
        public IActionResult GetOTPRecord(long memberId, DateTime? dateFrom, DateTime? dateTo, string type)
        {
            base.Init();
            int currencyId = base.PROFILE.BaseCurrency;
            long userId = base.PROFILE.MemberId;
            try
            {
                if (!dateFrom.HasValue && !dateTo.HasValue)
                {
                    dateFrom = DateTime.Today;
                    dateTo = DateTime.Today.AddDays(1).AddTicks(-1);
                }

                type = type ?? "";

                var repo = new RepoSearch();
                var list = repo.GetOTPRecord(memberId, dateFrom, dateTo, type, userId);
                var resultList = list.AsEnumerable().Select(r => new
                {
                    OTPId = r["OTPId"],
                    MobileNoEmail = r["MobileNoEmail"],
                    Code = r["Code"],
                    DateIssue = r["DateIssue"],
                    DateExpiry = r["DateExpiry"],
                    DateVerify = r["DateVerify"],
                    Remark = r["Remark"],
                    ClientIdentifier = r["ClientIdentifier"],
                    IPv4Nums = r["IPv4Nums"],
                    Status = r["Status"],
                    ReqCount = r["ReqCount"],
                    RespCount = r["RespCount"],
                    Type = r["Type"]
                }).ToList();
                return Json(resultList);
            }
            catch (Exception ex)
            {
                // Log the exception or return it for debugging
                return StatusCode(500, new { message = ex.Message, stack = ex.StackTrace });
            }
        }

        public class User
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
        }
    }
}