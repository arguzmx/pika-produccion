using ControlUtil.log;
using ControlViewModel.Comunes;
using ControlViewModel.kpi.AnalisisModel;
using ControlViewModel.kpi.charting;
using ControlViewModel.kpi.ConfigModels;
using DBModelSQL.DataModel;
using DBModelSQL.DataModel.kpi;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.kpi
{
    public class KPIInventarios
    {

        private ARGUZCTLEntities db;
        public KPIInventarios()
        {
            db = new ARGUZCTLEntities();

        }

        public async Task<Chart<List<Point>>> resumeninventariocajas(int Id, string IdProyecto, bool refresh)
        {

            try
            {


                Chart<List<Point>> chart = new Chart<List<Point>>();

                UserDashboardKPI ukpi = db.UserDashboardKPIs.Find(Id);
                string sqls = "";


                if (refresh)
                {
                    ukpi.CachedChart = "";
                }

                if (string.IsNullOrEmpty(ukpi.CachedChart))
                {
                    //obtiene el resumen de cajas y expedientes
                    sqls = $@"
                    select mp.Nombre as Meta, count(distinct c.Idcaja) as Cajas  , count(distinct e.IDExpediente) as Expedientes
                    from MetaProduccion mp 
                    inner join lote l on mp.IdMetaProduccion = l.IdMetaProduccion
                    inner join caja c on l.IdLote = c.IdLote 
                    inner join Expediente e on c.IdCaja = e.IdCaja
                    where mp.IdProyecto ='{IdProyecto}'
                    group by mp.Nombre
                    ";

                    FileLog.Log(sqls);

                    List<ResumenInventario> resumen = db.Database.SqlQuery<ResumenInventario>(sqls, new SqlParameter("", "")).ToList();
                    

                    //Añade el encabezado de la tabla
                    Table T = new Table();
                    TableRow Header = new TableRow() { IsHeader = true };
                    Header.Cells.Add(new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "Meta producción" });
                    Header.Cells.Add(new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "Cajas" });
                    T.Rows.Add(Header);
                    int colorindex = 0;
                   
                    Serie<List<Point>> s = new Serie<List<Point>>()
                    {
                        Label = "Cajas",
                        data = new List<List<Point>>(),
                        color = ""
                    };
                    s.data.Add(new List<Point>());
                   
                    foreach (var item in resumen) {
                        TableRow row = new TableRow() { IsHeader = false };
                        row.Cells.Add(new TableCell() { Align = TableCell.ALIGN_LEFT, Content = item.Meta });
                        row.Cells.Add(new TableCell() { Align = TableCell.ALIGN_CENTER, Content = item.Cajas.ToString() });
                        T.Rows.Add(row);

                        string color = ChartColors.DefaultColors[colorindex];
                        colorindex++;
                        if (colorindex >= ChartColors.DefaultColors.Count)
                        {
                            colorindex = 0;
                        }



                        s.data[0].Add(new Point() { X =  item.Meta, Y = item.Cajas, Color = color });

                        chart.Ticks.Add(item.Meta);
                       
                    }

                    chart.Series.Add(s);
                    chart.Table = T;
                    ukpi.CachedChart = JsonSerializer<Chart<List<Point>>>.Serialize(chart);
                    await db.SaveChangesAsync();

                }
                else
                {
                    chart = JsonSerializer<Chart<List<Point>>>.DeSerialize(ukpi.CachedChart);
                }


                return chart;
            }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString());
                throw new Exception(ex.ToString());
            }
        }


    }
}
