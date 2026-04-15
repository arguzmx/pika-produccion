using ControlUtil.log;
using ControlViewModel.Comunes;
using ControlViewModel.dashboard;
using ControlViewModel.kpi;
using ControlViewModel.kpi.charting;
using ControlViewModel.kpi.Tables;
using ControlViewModel.Proyectos.Costos;
using DBModelSQL.DataModel.kpi;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Linq;
using System.Runtime.Caching;
using System.Web;

namespace Angle.Helpers
{
    public static partial class DashboardCache
    {


        private const int SLidingDefault = 15;

        private const int AbsoluteDefault = 60;

        private static MemoryCache cache;

        private const string KEY_KPIUSER = "KEY_KPIUSER";

        private const string KEY_KPIMENU = "KEY_KPIMENU";

        private const string KEY_KPILIST = "KEY_KPILIST";

        private const string KEY_KPIINSTANCEVIEW = "KEY_KPIIVIEW";

        private const string KEY_KPIINSTANCETABLE = "KEY_KPIITABLE";

        private const string KEY_KPI_TABLE_DEF = "KEY_KPI_TABLE_DEF";



        public static void ClearUserKPIs(string IdEmpleado, string IdProyecto)
        {
            string id = KEY_KPIUSER + IdEmpleado + IdProyecto;
            cache.Remove(id);
        }

        public static byte[] GetPITableData(int Id, PageQuery Pq, StringDictionary ReplaceTags)
        {
            string IdEmpleado = ReplaceTags["idempleado"];
            string IdProyecto = ReplaceTags["idproyecto"];

            UserDashboardKPI ukpi = GetUserKPIs(IdEmpleado, IdProyecto).Where(k => k.Id == Id).SingleOrDefault();
            if (ukpi == null)
            {
                throw new Exception("Invalid KPI");
            }

            Indicator i = GetIndicators().Where(x => x.Id == ukpi.Indicator.Id).SingleOrDefault();
            if (i == null)
            {
                throw new Exception("Invalid KPI");
            }

            if (i.QueryParameters != null)
            {
                foreach (var p in i.QueryParameters)
                {
                    if (!ReplaceTags.ContainsKey(p.ParamName.ToLower()))
                    {
                        if (!string.IsNullOrEmpty(p.DefaultValue))
                        {
                            ReplaceTags.Add(p.ParamName, p.DefaultValue);
                        }
                    }
                }
            }

            TableDefinition td = null;
            string id = KEY_KPI_TABLE_DEF + i.Id;
            if (cache.Contains(id))
            {
                td = cache.Get(id) as TableDefinition;
            }
            else
            {
                td = GetKPITableDef(Id, ReplaceTags);
            }

            KPITables t = new KPITables(cache);
            using (var package = new ExcelPackage())
            {
                // Add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Data");
                int row = 1;
                int k = 1;
                DataSet TestDS = t.GetTablePageData(td, i.SQLQuery, Pq, ReplaceTags, "");

                foreach (var header in td.Columns)
                {
                    worksheet.Cells[row, k].Value = header.Label;
                    k++;
                }
                row++;

                for (int jj = 0; jj < TestDS.Tables[0].Rows.Count; jj++)
                {

                    k = 1;
                    for (int ii = 0; ii < TestDS.Tables[0].Columns.Count; ii++)
                    {
                        //Salta la primera columna que es el índice
                        if (ii > 0) {
                            string Type = TestDS.Tables[0].Columns[ii].DataType.ToString();
                            switch (Type)
                            {
                                case "System.DateTime":
                                    worksheet.Cells[row, k-1].Value = Convert.ToDateTime(TestDS.Tables[0].Rows[jj][TestDS.Tables[0].Columns[ii].ColumnName]).ToString("dd/MM/yyyy hh:mm:ss");
                                    break;

                                default:
                                    worksheet.Cells[row, k-1].Value = TestDS.Tables[0].Rows[jj][TestDS.Tables[0].Columns[ii].ColumnName].ToString();
                                    break;
                            }
                        }
                      
                        k++;


                    }

                    row++;
                }

                if (row > 1000) {
                    worksheet.Cells[row, 1].Value = "Sólo es posible descargar los primeros 1000 registros";
                }

                worksheet.Cells.AutoFitColumns(0);  //Autofit columns for all cells


                // set some document properties
                package.Workbook.Properties.Title = $"{ukpi.Title} {td.Caption}";
                package.Workbook.Properties.Author = "";
                package.Workbook.Properties.Comments = $"Fecha {DateTime.Now.ToShortDateString()}";

                byte[] bin = package.GetAsByteArray();

                return bin;
            }

        }



        public static TablePage GetPIPivot(int Id, StringDictionary ReplaceTags, PageQuery Pquery)
        {

          
            string IdEmpleado = ReplaceTags["idempleado"];
            string IdProyecto = ReplaceTags["idproyecto"];

            UserDashboardKPI ukpi = GetUserKPIs(IdEmpleado, IdProyecto).Where(k => k.Id == Id).SingleOrDefault();
            if (ukpi == null)
            {
                throw new Exception("Invalid KPI");
            }

            Indicator i = GetIndicators().Where(x => x.Id == ukpi.Indicator.Id).SingleOrDefault();
            if (i == null)
            {
                throw new Exception("Invalid KPI");
            }

            if (i.QueryParameters != null)
            {
                foreach (var p in i.QueryParameters)
                {
                    if (!ReplaceTags.ContainsKey(p.ParamName.ToLower()))
                    {
                        if (!string.IsNullOrEmpty(p.DefaultValue))
                        {
                            ReplaceTags.Add(p.ParamName, p.DefaultValue);
                        }
                    }
                }
            }

            TableDefinition td = null;
            string id = KEY_KPI_TABLE_DEF + i.Id;
            if (cache.Contains(id))
            {
                td = cache.Get(id) as TableDefinition;
            }
            else
            {
                td = GetKPITableDef(Id, ReplaceTags);
            }

            KPITables t = new KPITables(cache);

            return t.GetPivotPageData(td, i.SQLQuery, ReplaceTags, Pquery,  "");
        }


        public static TablePage GetPITable(int Id, PageQuery Pq, StringDictionary ReplaceTags)
        {
            string IdEmpleado = ReplaceTags["idempleado"];
            string IdProyecto = ReplaceTags["idproyecto"];

            UserDashboardKPI ukpi = GetUserKPIs(IdEmpleado, IdProyecto).Where(k => k.Id == Id).SingleOrDefault();
            if (ukpi == null)
            {
                throw new Exception("Invalid KPI");
            }

            Indicator i = GetIndicators().Where(x => x.Id == ukpi.Indicator.Id).SingleOrDefault();
            if (i == null)
            {
                throw new Exception("Invalid KPI");
            }

            if (i.QueryParameters != null)
            {
                foreach (var p in i.QueryParameters)
                {
                    if (!ReplaceTags.ContainsKey(p.ParamName.ToLower()))
                    {
                        if (!string.IsNullOrEmpty(p.DefaultValue))
                        {
                            ReplaceTags.Add(p.ParamName, p.DefaultValue);
                        }
                    }
                }
            }

            TableDefinition td = null;
            string id = KEY_KPI_TABLE_DEF + i.Id;
            if (cache.Contains(id))
            {
                td = cache.Get(id) as TableDefinition;
            }
            else
            {
                td = GetKPITableDef(Id, ReplaceTags);
            }


            KPITables t = new KPITables(cache);

            return t.GetTablePage(td, i.SQLQuery, Pq, ReplaceTags, "");

        }

        public static TableDefinition GetKPITableDef(int Id, StringDictionary ReplaceTags)
        {

            string IdEmpleado = ReplaceTags["idempleado"];
            string IdProyecto = ReplaceTags["idproyecto"];

            UserDashboardKPI ukpi = GetUserKPIs(IdEmpleado, IdProyecto).Where(k => k.Id == Id).SingleOrDefault();
            if (ukpi == null)
            {
                throw new Exception("Invalid KPI");
            }

            Indicator i = GetIndicators().Where(x => x.Id == ukpi.Indicator.Id).SingleOrDefault();
            if (i == null)
            {
                throw new Exception("Invalid KPI");
            }

            if (i.QueryParameters != null) {
                foreach (var p in i.QueryParameters) {
                    if (!ReplaceTags.ContainsKey(p.ParamName.ToLower())) {
                        if (!string.IsNullOrEmpty(p.DefaultValue)) {
                            ReplaceTags.Add(p.ParamName, p.DefaultValue);
                        }
                    }
                }
            }

            string id = KEY_KPI_TABLE_DEF + i.Id;

            if (cache.Contains(id))
            {
                return (cache.Get(id) as TableDefinition);
            }
            else
            {
                IndicatorColumnDef column = i.TableColuns.Where(x => x.IsDefaultSort == true).Take(1).SingleOrDefault();
                string SortCol = "";
                string SortOrder = "asc";
                if (column != null)
                {
                    SortCol = column.ColumnName;
                    SortOrder = column.SortDirection == null ? "asc" : column.SortDirection;
                }



                KPITables t = new KPITables(cache);



                TableDefinition td = t.GetTableDef(i.SQLQuery, SortCol, SortOrder, ukpi.Title, ReplaceTags, "");



                ///Aplica las reglas adicionales por campo
                foreach (var item in i.TableColuns)
                {

                    TableColumn tc = td.Columns.Where(x => x.Name.ToLower() == item.ColumnName.ToLower()).Take(1).SingleOrDefault();
                    if (tc != null)
                    {
                        if (!string.IsNullOrEmpty(item.Format))
                        {
                            tc.Format = item.Format;
                        }

                        tc.IsCurrency = item.IsCurrency;
                        tc.IsDate = item.IsDate;
                        tc.Key = item.IsKey;
                        tc.Search = item.IsSearchable;
                        tc.Hidden = !item.IsVisible;
                    }
                }





                Add2CacheAbsolute(id, td, 60 * 24);
                return td;
            }

        }



        public static List<UserDashboardKPI> GetUserKPIs(string IdEmpleado, string IdProyecto)
        {
            string id = KEY_KPIUSER + IdEmpleado + IdProyecto;
            if (cache.Contains(id))
            {
                return (cache.Get(id) as List<UserDashboardKPI>);
            }
            else
            {
                DashboardViewModel model = new DashboardViewModel();
                List<UserDashboardKPI> x = model.GetUserKPIs(IdEmpleado, IdProyecto);
                Add2CacheSliding(id, x, 60 * SLidingDefault);
                return x;
            }
        }

        public static List<Indicator> GetIndicators()
        {

            if (cache.Contains(KEY_KPILIST))
            {
                return (cache.Get(KEY_KPILIST) as List<Indicator>);
            }
            else
            {
                DashboardViewModel model = new DashboardViewModel();
                List<Indicator> x = model.GetIndicators();
                Add2CacheAbsolute(KEY_KPILIST, x, 60 * AbsoluteDefault);
                return x;
            }
        }


        public static List<IndicatorType> GetKPIMenu()
        {
            if (cache.Contains(KEY_KPIMENU))
            {
                return (cache.Get(KEY_KPIMENU) as List<IndicatorType>);
            }
            else
            {
                DashboardViewModel model = new DashboardViewModel();
                List<IndicatorType> x = model.GetKPITYpes();
                Add2CacheAbsolute(KEY_KPIMENU, x, 60 * AbsoluteDefault);
                return x;
            }
        }

        public static string GetKPIName(int Id, string IdUsuario, string IdProyecto)
        {
            UserDashboardKPI k = GetUserKPIs(IdUsuario, IdProyecto).Where(x => x.Id == Id).SingleOrDefault();
            return (k != null) ? k.Title : "kpi";
        }

        public static string GetKPIWidgetView(int KPIinstance)
        {
            string id = KEY_KPIINSTANCEVIEW + KPIinstance.ToString();

            if (cache.Contains(id))
            {
                return (cache.Get(id) as string);
            }

            return "";
        }

        public static void SetKPIWidgetView(int KPIinstance, string html)
        {
            string id = KEY_KPIINSTANCEVIEW + KPIinstance.ToString();
            Add2CacheSliding(id, html, 60 * SLidingDefault);
        }

        private static void Add2CacheAbsolute(string Key, object Item, int Seconds)
        {
            var cacheItem = new CacheItem(Key, Item);
            var cacheItemPolicy = new CacheItemPolicy
            {
                AbsoluteExpiration = DateTimeOffset.UtcNow.AddSeconds(Seconds)

            };
            cache.Set(cacheItem, cacheItemPolicy);
        }

        private static void Add2CacheSliding(string Key, object Item, int Seconds)
        {
            var cacheItem = new CacheItem(Key, Item);
            var cacheItemPolicy = new CacheItemPolicy
            {
                SlidingExpiration = TimeSpan.FromSeconds(Seconds),

            };
            cache.Set(cacheItem, cacheItemPolicy);
        }

    }
}