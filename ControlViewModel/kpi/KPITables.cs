using ControlUtil.log;
using ControlViewModel.Comunes;
using ControlViewModel.kpi.Tables;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Linq;
using System.Runtime.Caching;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.kpi
{
    public class KPITables
    {
        private MemoryCache cache;

        private ARGUZCTLEntities db;
        public KPITables(MemoryCache cache) {
            db = new ARGUZCTLEntities();
            this.cache = cache;
        }


        public TableDefinition GetTableDef(string Query,  string SortCol, string SortOrd, string Title, StringDictionary ReplaceTags, string MD5 = "")
        {
            string hash = MD5;
            string cnstr = db.Database.Connection.ConnectionString;
            TableDefinition tdef = new TableDefinition();
            if (MD5 == "")
            {
                hash = TableAnalizer.CalculateMD5Hash(Query);
            }
          
            tdef = TableAnalizer.GetDef(Query, cnstr, ReplaceTags);
            if (string.IsNullOrEmpty(SortCol))
            {
                if (tdef.Columns.Count > 0) {
                    tdef.DefaultSortColumn = tdef.Columns[0].Name;
                    tdef.DefaultSortOrder = "asc";
                }
            }
            else {
                tdef.DefaultSortColumn = SortCol;
                tdef.DefaultSortOrder = SortOrd;
            }
            tdef.Caption = Title;
            return tdef;

        }

        public DataSet GetTablePageData(TableDefinition def, string Query, PageQuery PQuery, StringDictionary ReplaceTags, string MD5 = "")
        {
            string cnstr = db.Database.Connection.ConnectionString;
            return TableAnalizer.GetDataSet(Query, cnstr, PQuery, def, ReplaceTags);
        }


        public TablePage GetPivotPageData(TableDefinition def, string Query,  StringDictionary ReplaceTags, PageQuery PQuery,   string MD5 = "")
        {
            string hash = MD5;
            if (MD5 == "")
            {
                hash = TableAnalizer.CalculateMD5Hash(Query);
            }

            

            string cnstr = db.Database.Connection.ConnectionString;
            TablePage t = new TablePage() { Md5 = hash, Query =  PQuery};


            
            t.rows = TableAnalizer.GetUnlimitedData(Query, cnstr, ReplaceTags, PQuery, def);
            t.records = t.rows.Count;
            t.page = PQuery.Page;
            t.total = 1;



            return t;
        }

        public TablePage GetTablePage(TableDefinition def, string Query, PageQuery PQuery, StringDictionary ReplaceTags, string MD5="") {
            string hash = MD5;
            string cnstr = db.Database.Connection.ConnectionString;
            List<TableColumn> cols = new List<TableColumn>();
            if (MD5 == "") {
                hash = TableAnalizer.CalculateMD5Hash(Query);
            }
            
            TablePage t = new TablePage() { Md5 = hash, Query = PQuery };
            
            
            t.records = TableAnalizer.GetCount(Query, cnstr, PQuery, def, ReplaceTags);
            t.rows = TableAnalizer.GetData(Query, cnstr, PQuery, def, ReplaceTags);
            t.page = PQuery.Page;
            t.total = ( t.records % PQuery.Rows) ==0 ? t.records / PQuery.Rows : (t.records / PQuery.Rows) +1;

            
            return t;


        }


        private void Add2CacheAbsolute(string Key, object Item, int Seconds)
        {
            var cacheItem = new CacheItem(Key, Item);
            var cacheItemPolicy = new CacheItemPolicy
            {
                AbsoluteExpiration = DateTimeOffset.UtcNow.AddSeconds(Seconds)

            };
            cache.Set(cacheItem, cacheItemPolicy);
        }

    }
}
