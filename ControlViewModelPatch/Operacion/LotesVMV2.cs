using ControlUtil.log;
using ControlViewModel.Comunes;
using ControlViewModel.Operacion.Lotes;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModelPatch.Operacion
{
    public class LotesVMV2
    {
        private ARGUZCTLEntities db;
        public LotesVMV2()
        {
            db = new ARGUZCTLEntities();
        }

        public PaginaResultados<LoteTableRow> GetPaginaResultados(
     string IdProyecto,
     string buscar,
     StringDictionary Params,
     int page,
     int pagesize,
     string SortColumn,
     string SortDirection)
        {
            string s = "";
            string str1 = "";
            string str2 = "";
            string str3 = "";
            short num = -1;
            bool flag = false;
            DateTime now = DateTime.Now;
            if (Params != null)
            {
                if (Params.ContainsKey("IdMetaProduccion"))
                    str3 = Params["IdMetaProduccion"];
                if (Params.ContainsKey("Caja"))
                    str1 = Params["Caja"];
                if (Params.ContainsKey("CajasVacias") && Params["CajasVacias"] == "true")
                    flag = true;
                if (Params.ContainsKey("Expediente"))
                    str2 = Params["Expediente"];
                if (Params.ContainsKey("fechaCreacion"))
                {
                    s = Params["fechaCreacion"];
                    try
                    {
                        now = DateTime.Parse(s);
                    }
                    catch (Exception ex)
                    {
                        s = "";
                    }
                }
                if (Params.ContainsKey("EstadoLote"))
                {
                    switch (Params["EstadoLote"])
                    {
                        case "0":
                            num = (short)0;
                            break;
                        case "10":
                            num = (short)10;
                            break;
                        case "11":
                            num = (short)11;
                            break;
                        default:
                            num = (short)-1;
                            break;
                    }
                }
            }
            if (string.IsNullOrEmpty(SortColumn))
                SortColumn = "Nombre";
            if (string.IsNullOrEmpty(SortDirection))
                SortDirection = "ASC";
            PaginaResultados<LoteTableRow> paginaResultados = new PaginaResultados<LoteTableRow>(SortColumn, SortDirection);
            string str4 = "\r\n                            select distinct l.IdLote, l.Nombre, l.FechaCreacion, l.Estado,\r\n                            CASE(l.Estado) \r\n                            WHEN 0 then 'Listo'\r\n                            WHEN 10 then 'Captura orden de servicio'\r\n                            WHEN 11 then 'Llenado orden de servicio'\r\n                            END AS EstadoString, l.Indice, l.OrdenServicio,\r\n                            p.Nombre as Proyecto,\r\n                            s.Nombre as SitioLaboral,\r\n                            tl.Nombre as TipoLote,\r\n                            mp.Nombre as MetaProduccion, mp.IdMetaProduccion,\r\n\t\t\t\t\t\t\t0 as Cajas,\r\n\t\t\t\t\t\t\t0 as Expedientes,\r\n\t\t\t\t\t\t\t0 as Paginas\r\n                            FROM Lote l\r\n                            left join Proyecto p on p.IdProyecto = l.IdProyecto\r\n                            left join SitioLaboral s on s.IdSitioLaboral = l.IdSitioLaboral\r\n                            left join TipoLote tl on tl.IdTipoLote = l.IdTipoLote\r\n                            left join MetaProduccion mp on mp.IdMetaProduccion = l.IdMetaProduccion\r\n\t\t\t\t\t\t\tleft join Caja c on c.IdLote = l.IdLote\r\n\t\t\t\t\t\t\tleft join Expediente e on e.IdCaja = c.IdCaja\r\n                            WHERE l.IdProyecto = '" + IdProyecto + "'\r\n                            %WCAJA%\r\n\t\t\t\t\t\t\t%WEXPEDIENTE%\r\n                            %CAJASVACIAS%\r\n\t\t\t\t\t\t\tgroup by  l.IdLote, l.Nombre, l.FechaCreacion, l.Estado, l.Indice, l.OrdenServicio,\r\n\t\t\t\t\t\t\t p.Nombre,  s.Nombre, tl.Nombre , mp.Nombre, mp.IdMetaProduccion\r\n                            ";
            if (flag)
                str4 = str4.Replace("%CAJASVACIAS%", "and  c.ConteoExpedientes=0");
            if (str1 != "")
                str4 = str4.Replace("%WCAJA%", "and  c.CodigoInterno like '%" + str1 + "%'");
            if (str2 != "")
                str4 = str4.Replace("%WEXPEDIENTE%", "and  e.CodigoInterno like '%" + str2 + "%'");
            string str5 = str4.Replace("%WCAJA%", "").Replace("%WEXPEDIENTE%", "").Replace("%CAJASVACIAS%", "");
            string str6 = "select ROW_NUMBER() OVER ( ORDER BY " + SortColumn + " " + SortDirection + " ) AS RowNum, * from (" + str5 + ") as data ";
            string str7 = "set dateformat ymd; select count(IdLote) from (" + str5 + ") as data ";
            string str8 = " where (1=1)";
            if (!string.IsNullOrEmpty(buscar))
                str8 = str8 + " and (Nombre + Proyecto + SitioLaboral + TipoLote like '%" + buscar + "%')";
            if (s != "")
                str8 = str8 + " and  (CONVERT(varchar(10), FechaCreacion, 111) = '" + now.ToString("yyyy/MM/dd", (IFormatProvider)CultureInfo.InvariantCulture) + "')";
            if (num > (short)-1)
                str8 += string.Format(" and (Estado = {0})", (object)num);
            if (str3 != "")
                str8 = str8 + " and (IdMetaProduccion = " + str3 + ")";
            string str9 = str6 + str8;
            string sql1 = str7 + str8;
            string sql2 = string.Format("set dateformat ymd; SELECT  *\r\n                    FROM    ( \r\n                    {0}\r\n                            ) AS RowConstrainedResult\r\n                    WHERE   RowNum >= {1}\r\n                        AND RowNum < {2}\r\n                    ORDER BY RowNum", (object)str9, (object)((page - 1) * pagesize + 1), (object)((page - 1) * pagesize + 1 + pagesize));
            FileLog.Log("sql: " + sql2);
            paginaResultados.Resultados = this.db.Database.SqlQuery<LoteTableRow>(sql2, (object)new SqlParameter("", (object)"")).ToList<LoteTableRow>();
            paginaResultados.TamanoPagina = pagesize;
            paginaResultados.PaginaActual = page;
            paginaResultados.ConteoTotal = this.db.Database.SqlQuery<int>(sql1, (object)new SqlParameter("", (object)"")).ToList<int>()[0];
            return paginaResultados;
        }
    }
}
