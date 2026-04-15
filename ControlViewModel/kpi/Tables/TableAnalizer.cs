using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Security.Cryptography;
using ControlUtil.log;
using System.Collections;
using System.Collections.Specialized;
using System.Text.RegularExpressions;
using DBModelSQL.DataModel.kpi;

namespace ControlViewModel.kpi.Tables
{
    public static class TableAnalizer
    {
        
  
        public static string CalculateMD5Hash(string input)
        {
            // step 1, calculate MD5 hash from input
            MD5 md5 = System.Security.Cryptography.MD5.Create();
            byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
            byte[] hash = md5.ComputeHash(inputBytes);

            // step 2, convert byte array to hex string
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < hash.Length; i++)
            {
                sb.Append(hash[i].ToString("X2"));
            }
            return sb.ToString();
        }

        private static string GetCondition(PageQuery p, TableDefinition Def) {
            string w = $" (1=1) ";

            if (p.IsSearch)
            {

                if (p.Params != null)
                {

                    foreach (DictionaryEntry entry in p.Params)
                    {
                     
                        TableColumn tc = Def.Columns.Where(x => x.Name.ToLower() == ((string)entry.Key).ToLower()).SingleOrDefault();
                        if (tc != null)
                        {
                            switch (tc.Type)
                            {

                                case "System.DateTime":
                                    if (w != "") { w += " AND "; };
                                    w += $" ({tc.Name} = '{ entry.Value }')";
                                    break;

                                case "System.Decimal":
                                case "System.Double":
                                    if (w != "") { w += " AND "; };
                                    w += $" ({tc.Name} = { entry.Value })";
                                    break;

                                case "System.Int16":
                                case "System.Int32":
                                case "System.Int64":
                                    if (w != "") { w += " AND "; };
                                    w += $" ({tc.Name} = { entry.Value })";
                                    break;

                                case "System.String":
                                    if (w != "") { w += " AND "; };
                                    w += $" ({tc.Name} like '%{ entry.Value }%')";
                                    break;
                            }
                        }
                    }

                   
                }

                string FilterOP = "";
                if (p.Filter != null) {

              
                    foreach (var item in p.Filter.rules) {
                        TableColumn tc = Def.Columns.Where(x => x.Name.ToLower() == item.field.ToLower()).SingleOrDefault();
                        if (tc != null)
                        {
                            string delimiter = "";
                            string operattor= "";

                            switch (tc.Type)
                            {
                                case "System.String":
                                case "System.DateTime":
                                    delimiter = "'";
                                    break;
                            }


                            switch (item.op)
                            {
                                case "nu":
                                    //NUll
                                    operattor = "";
                                    if (FilterOP != "") { FilterOP += $" {p.Filter.groupOp} "; };
                                    FilterOP += $" ({item.field} is null)";
                                    break;

                                case "nn":
                                    //NOT NULL
                                    operattor = "";
                                    if (FilterOP != "") { FilterOP += $" {p.Filter.groupOp} "; };
                                    FilterOP += $" ({item.field} is not null)";
                                    break;


                                case "cn":
                                    //COntains
                                    if (tc.Type == "System.String") {
                                        operattor = $"{item.field} like {delimiter}%{item.data}%{delimiter}";
                                    }
                                    break;


                                case "nc":
                                    //NOT CONTAINS
                                    if (tc.Type == "System.String")
                                    {
                                        operattor = $"{item.field} not like {delimiter}%{item.data}%{delimiter}";
                                    }
                                    break;

                                case "ew":
                                    //Ends with
                                    if (tc.Type == "System.String")
                                    {
                                        operattor = $"{item.field} like {delimiter}%{item.data}{delimiter}";
                                    }
                                        
                                    break;

                                case "en":
                                    //NOT END WITH
                                    if (tc.Type == "System.String") {
                                        operattor = $"{item.field} not like {delimiter}%{item.data}{delimiter}";
                                    }
                                        
                                    break;


                                case "in":
                                    //is  in no soportado
                                    break;

                                case "ni":
                                    //is not in no soportado
                                    break;

                                case "bw":
                                    // BEGIN W
                                    if (tc.Type == "System.String")
                                    {
                                        operattor = $"{item.field} like {delimiter}{item.data}%{delimiter}";
                                    }
                                    break;

                                case "bn":
                                    //NOT EGIN W
                                    if (tc.Type == "System.String")
                                    {
                                        operattor = $"{item.field} not like {delimiter}{item.data}%{delimiter}";
                                    }
                                    break;

                                case "eq":
                                    operattor = $"{item.field}={delimiter}{item.data}{delimiter}";
                                    break;

                                case "neq":
                                    operattor = $"{item.field}<>{delimiter}{item.data}{delimiter}";
                                    break;

                                case "lt":
                                    operattor = $"{item.field}<{delimiter}{item.data}{delimiter}";
                                    break;

                                case "le":
                                    operattor = $"{item.field}<={delimiter}{item.data}{delimiter}";
                                    break;

                                case "gt":
                                    operattor = $"{item.field}>{delimiter}{item.data}{delimiter}";
                                    break;

                                case "ge":
                                    operattor = $"{item.field}>={delimiter}{item.data}{delimiter}";
                                    break;

                            }


                            if (operattor != "") {
                                if (FilterOP != "") { FilterOP += $" {p.Filter.groupOp} "; };
                                FilterOP += $" ({operattor})";
                            }

                        }
                    }

                  

                }

                if (FilterOP != "") {
                    w += $" AND ({FilterOP})";
                }

            }


            return w;
        }

        

        public static int  GetCount(string query, string connstr, PageQuery p, TableDefinition Def, StringDictionary ReplaceTags)
        {

            query = GetReplaceTags(query, ReplaceTags);

            string w = GetCondition(p, Def);

            string sqlCount = $"set dateformat dmy; select count(*) from ({query}) as data  WHERE {w} ";

          
                int Totales = 0;
                using (SqlConnection cn = new SqlConnection(connstr))
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = cn;
                    cmd.CommandText = sqlCount;

                    Totales = (int)cmd.ExecuteScalar();
                    cmd.Dispose();
                    cn.Close();

                }

                return Totales;

     


        }



        public static DataSet GetDataSet(string query, string connstr,
        PageQuery p, TableDefinition Def, StringDictionary ReplaceTags)
        {

            query = GetReplaceTags(query, ReplaceTags);


            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();

            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {p.Sidx} {p.Sord} ) AS RowNum, * from ({query}) as data ";

            string w = GetCondition(p, Def);


            string sqlPage = $@"set dateformat dmy; SELECT  *
                    FROM    ( 
                    {sql} where {w}
                            ) AS RowConstrainedResult
                    WHERE RowNum >= 1
                        AND RowNum <= 1000
                    ORDER BY RowNum";


            DataSet TestDS = null;
            try
            {

                using (SqlConnection cn = new SqlConnection(connstr))
                {
                    cn.Open();

                    SqlDataAdapter adapter = new SqlDataAdapter(sqlPage, cn);
                    TestDS = new DataSet();
                    adapter.Fill(TestDS, "data");
                    cn.Close();

                }

                return TestDS;
            }
            catch (Exception ex)
            {

                throw;
            }


        }

        public static List<Dictionary<string, object>> GetUnlimitedData(string query, string connstr,
              StringDictionary ReplaceTags, PageQuery p, TableDefinition Def)
        {

            query = GetReplaceTags(query, ReplaceTags);


            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();

            string w = "1=1";
            if (p != null) {
                w = GetCondition(p, Def);
            }
            


            string sql = $"select * from ({query}) as data ";


            string sqlPage = $@"set dateformat dmy; SELECT  *
                    FROM    ( 
                    {sql} where {w}
                            ) AS RowConstrainedResult";



            DataSet TestDS = null;
            try
            {

                using (SqlConnection cn = new SqlConnection(connstr))
                {
                    cn.Open();

                    SqlDataAdapter adapter = new SqlDataAdapter(sqlPage, cn);
                    TestDS = new DataSet();
                    adapter.Fill(TestDS, "data");

                    foreach (DataRow rowx in TestDS.Tables[0].Rows)
                    {
                        Dictionary<string, object> row = new Dictionary<string, object>();
                        foreach (DataColumn column in TestDS.Tables[0].Columns)
                        {
                            object item = rowx[column];
                            row.Add(column.ColumnName, item);
                        }

                        rows.Add(row);
                    }



                    cn.Close();

                }

                return rows;
            }
            catch (Exception ex)
            {

                throw;
            }


        }


        public static List<Dictionary<string, object>> GetData(string query, string connstr, 
            PageQuery p, TableDefinition Def, StringDictionary ReplaceTags) {

            query = GetReplaceTags(query, ReplaceTags);


            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();

            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {p.Sidx} {p.Sord} ) AS RowNum, * from ({query}) as data ";
         
            string w = GetCondition(p, Def);
             

            string sqlPage = $@"set dateformat dmy; SELECT  *
                    FROM    ( 
                    {sql} where {w}
                            ) AS RowConstrainedResult
                    WHERE RowNum >= {((p.Page - 1) * p.Rows) + 1}
                        AND RowNum < { (((p.Page - 1) * p.Rows) + 1) + p.Rows }
                    ORDER BY RowNum";


            DataSet TestDS = null;
            try
            {

                using (SqlConnection cn = new SqlConnection(connstr)) {
                    cn.Open();
                
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlPage, cn);
                    TestDS = new DataSet();
                    adapter.Fill(TestDS, "data");

                    foreach (DataRow rowx in TestDS.Tables[0].Rows)
                    {
                        Dictionary<string, object> row = new Dictionary<string, object>();
                        foreach (DataColumn column in TestDS.Tables[0].Columns)
                        {
                            object item = rowx[column];
                            row.Add(column.ColumnName, item);
                        }

                        rows.Add(row);
                    }

                  

                    cn.Close();

                }

                return rows;
            }
            catch (Exception ex)
            {

                throw ;
            }


        }


        private static string GetReplaceTags(string query, StringDictionary ReplaceTags)
        {
            if (ReplaceTags != null)
            {
                foreach (DictionaryEntry entry in ReplaceTags)
                {
                    query = Regex.Replace(query, "{" + (string)entry.Key + "}", (string)entry.Value, RegexOptions.IgnoreCase); ;
                }
            }

            return query;
        }

        public  static TableDefinition GetDef(string query, string connstr, StringDictionary ReplaceTags) {
            try
            {

            
            TableDefinition td = new TableDefinition();

            List<TableColumn> cols = new List<TableColumn>();

            query = GetReplaceTags(query, ReplaceTags);
                query = query.Replace("{filter}", "");

                string TestQ = $@"
                            select top 0 * from (
                            {query}
                            ) as data 
                            ";


            using (SqlConnection cn = new SqlConnection(connstr)) {
                    cn.Open();

                    SqlDataAdapter adapter = new SqlDataAdapter(TestQ, cn);
                    DataSet TestDS = new DataSet();
                    adapter.Fill(TestDS, "Test");
                    
                    for (int i = 0; i < TestDS.Tables[0].Columns.Count;i++) {

                        TableColumn tc = new TableColumn(TestDS.Tables[0].Columns[i].ColumnName, TestDS.Tables[0].Columns[i].ColumnName);
                        if (i == 0) {
                            tc.Key = true;
                        }
                        tc.Index = TestDS.Tables[0].Columns[i].ColumnName;
                        tc.Type = TestDS.Tables[0].Columns[i].DataType.ToString();
                        switch (tc.Type)
                        {

                            case "System.DateTime":
                                tc.SortType = "date";
                                tc.Formatter = "date";
                                break;

                            case "System.Decimal":
                            case "System.Double":
                                tc.SortType = "number";
                                break;

                            case "System.Int16":
                            case "System.Int32":
                            case "System.Int64":
                                tc.SortType = "int";
                                break;

                            case "System.String":
                                tc.SortType = "text";
                                break;
                        }

                        cols.Add(tc);

                    }
                    cn.Close();
                }
         

            td.Columns = cols;
            return td;

            }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString());
                throw;
            }
        }

        

    }
}
