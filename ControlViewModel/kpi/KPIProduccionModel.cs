using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.Comunes;
using ControlViewModel.kpi.AnalisisModel;
using ControlViewModel.kpi.charting;
using ControlViewModel.kpi.ConfigModels;
using DBModelSQL.DataModel;
using DBModelSQL.DataModel.kpi;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.kpi
{
    public class KPIProduccionModel
    {

        private ARGUZCTLEntities db;
        public KPIProduccionModel()
        {
            db = new ARGUZCTLEntities();

        }

        public OperacionesUnitariasConfigModel GetOperacionesUnitariasConfigModel(string IdProyecto, int Id)
        {
            OperacionesUnitariasConfigModel m = new OperacionesUnitariasConfigModel();
            UserDashboardKPI ukpi = db.UserDashboardKPIs.Find(Id);

            if (!string.IsNullOrEmpty(ukpi.Params))
            {
                m = JsonSerializer<OperacionesUnitariasConfigModel>.DeSerialize(ukpi.Params);
            }
            else
            {
                //obtiene todas la etapas del proyecto
                string sqls = $@"
                     select ep.* from LoteProyecto lp 
                     inner join EtapaProceso ep on lp.IdTipoLote = ep.IdTipoLote and ep.Elminada=0
                     where lp.IdProyecto ='{IdProyecto}'
                    ";

                m.Start = DateTime.Now;
                m.End = DateTime.Now;

                int i = 0;
                List<EtapaProceso> etapas = db.Database.SqlQuery<EtapaProceso>(sqls, new SqlParameter("", "")).ToList();
                foreach (var item in etapas)
                {
                    m.Series.Add(new SerieUI() { Id = item.IdEtapaProceso, Label = item.Etapa, Visible = true, Color = ChartColors.DefaultColors[i] });
                    i++;
                    if (i >= ChartColors.DefaultColors.Count) i = 0;
                }

            }




            return m;

        }

        public async Task<Chart<Point>> OperacionesUnitarias(int Id, string IdProyecto, OperacionesUnitariasConfigModel configModel, bool refresh)
        {

            try
            {


                Chart<Point> chart = new Chart<Point>();

                UserDashboardKPI ukpi = db.UserDashboardKPIs.Find(Id);
                string sqls = "";
                bool updateConfig = false; ;

                if (refresh)
                {
                    ukpi.CachedChart = "";
                }

                if (string.IsNullOrEmpty(ukpi.CachedChart))
                {
                    //obtiene todas la etapas del proyecto
                    sqls = $@"
                     select ep.* from LoteProyecto lp 
                     inner join EtapaProceso ep on lp.IdTipoLote = ep.IdTipoLote and ep.Elminada=0
                     where lp.IdProyecto ='{IdProyecto}'
                    ";


                    List<EtapaProceso> etapas = db.Database.SqlQuery<EtapaProceso>(sqls, new SqlParameter("", "")).ToList();
                    List<SerieUI> SeriesOK = new List<SerieUI>();

                    if (configModel != null)
                    {
                        updateConfig = true;
                        foreach (var item in configModel.Series)
                        {
                            EtapaProceso ep = etapas.Where(x => x.IdEtapaProceso == item.Id && x.Elminada==false).SingleOrDefault();
                            if (ep != null)
                            {
                                item.Label = ep.Etapa;
                                SeriesOK.Add(item);
                            }

                        }
                        configModel.Series.Clear();
                        configModel.Series = SeriesOK;

                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(ukpi.Params))
                        {
                            configModel = JsonSerializer<OperacionesUnitariasConfigModel>.DeSerialize(ukpi.Params);
                        }
                        else
                        {
                            configModel = new OperacionesUnitariasConfigModel() { Start = DateTime.Now, End = DateTime.Now };
                        }
                    }




                    string wfecha = "1=1";
                    if (configModel != null)
                    {
                        wfecha = $"hp.FechaInicio between '{configModel.Start.ToString("yyyy/MM/dd")} 00:00:00' and '{configModel.End.ToString("yyyy/MM/dd")} 23:59:59'";
                    }



                    //Obtiene las métricas del periodo
                    sqls = $@"
                    select CAST(hp.FechaInicio AS date) as Fecha, ep.Etapa, ep.IdEtapaProceso as EtapaId, count(ep.Etapa) as Total  from HistorialProceso hp 
                    inner join EtapaProceso ep on hp.IdEtapaProceso = ep.IdEtapaProceso and ep.Elminada=0
                    where hp.IdProyecto ='{IdProyecto}'
                    and hp.FechaInicio is not null and ({wfecha})
                    group by ep.Etapa, ep.IdEtapaProceso , CAST(hp.FechaInicio AS date) 
                    ";


                    List<OperacionUnitaria> operaciones = db.Database.SqlQuery<OperacionUnitaria>(sqls, new SqlParameter("", "")).ToList();



                    DateTime tempdate = new DateTime(configModel.Start.Year, configModel.Start.Month, configModel.Start.Day, 0, 0, 0);
                    while (tempdate.Ticks < configModel.End.Ticks)
                    {
                        chart.Ticks.Add(tempdate.ToString("dd/MM/yyyy"));
                        tempdate = tempdate.AddDays(1);
                    }


                    //Añade el encabezado de la tabla
                    Table T = new Table();
                    TableRow Header = new TableRow() { IsHeader = true };
                    Header.Cells.Add(new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "" });

                    tempdate = new DateTime(configModel.Start.Year, configModel.Start.Month, configModel.Start.Day, 0, 0, 0);
                    while (tempdate.Ticks < configModel.End.Ticks)
                    {
                        Header.Cells.Add(new TableCell() { Align = TableCell.ALIGN_CENTER, Content = tempdate.ToString("dd/MM/yyyy") });
                        tempdate = tempdate.AddDays(1);
                    }
                    T.Rows.Add(Header);

                    int colorindex = 0;

                    foreach (EtapaProceso etapa in etapas)
                    {
                        bool allowadd = true;
                        SerieUI serie = null;
                        string color = "";

                        if (configModel.Series.Count() > 0)
                        {
                            serie = configModel.Series.
                                Where(x => x.Id == etapa.IdEtapaProceso).
                                SingleOrDefault();
                            if ( serie == null)
                            {
                                allowadd = false;
                            }
                        }

                        if (allowadd)
                        {
                            if (serie != null)
                            {
                                color = serie.Color;
                            }
                            else {
                                color = ChartColors.DefaultColors[colorindex];
                                colorindex++;
                                if (colorindex >= ChartColors.DefaultColors.Count)
                                {
                                    colorindex = 0;
                                }
                            }

                            TableRow row = new TableRow() { IsHeader = false };
                            row.Cells.Add(new TableCell() { Align = TableCell.ALIGN_LEFT, Content = etapa.Etapa });

                            Serie<Point> s = new Serie<Point>() { Label = etapa.Etapa, data = new List<Point>(),
                                color = color };

                           

                            List<OperacionUnitaria> ops = operaciones.Where(x => x.EtapaId == etapa.IdEtapaProceso).ToList();
                            tempdate = new DateTime(configModel.Start.Year, configModel.Start.Month, configModel.Start.Day, 0, 0, 0);

                            while (tempdate.Ticks < configModel.End.Ticks)
                            {
                                OperacionUnitaria op = ops.Where(x => x.Fecha == tempdate).Take(1).SingleOrDefault();

                                if (op != null)
                                {
                                    s.data.Add(new Point() { X = tempdate, Y = op.Total });
                                    row.Cells.Add(new TableCell() { Align = TableCell.ALIGN_CENTER, Content = op.Total.ToString() });
                                }
                                else
                                {
                                    s.data.Add(new Point() { X = tempdate, Y = null });
                                    row.Cells.Add(new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "0" });
                                }
                                tempdate = tempdate.AddDays(1);
                            }

                            T.Rows.Add(row);
                            chart.Series.Add(s);
                        }


                    }


                    chart.Table = T;
                    chart.Title = "Del " + configModel.Start.ToString("dd/MM/yyyy") + " al " + configModel.End.ToString("dd/MM/yyyy");
                    if (updateConfig)
                    {
                        ukpi.Params = JsonSerializer<OperacionesUnitariasConfigModel>.Serialize(configModel);
                    }

                    ukpi.CachedChart = JsonSerializer<Chart<Point>>.Serialize(chart);
                    await db.SaveChangesAsync();

                }
                else
                {
                    chart = JsonSerializer<Chart<Point>>.DeSerialize(ukpi.CachedChart);
                }


                return chart;
            }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString());
                throw new Exception(ex.ToString());
            }
        }


        public async Task<Chart<WidgetKnob>> GetAvanceEtapa(int Id, string IdProyecto, bool refresh)
        {
            Chart<WidgetKnob> chart = new Chart<WidgetKnob>();
            UserDashboardKPI ukpi = db.UserDashboardKPIs.Find(Id);

            if (refresh)
            {
                ukpi.CachedChart = "";
            }


            List<WidgetKnob> l = new List<WidgetKnob>();

            string sqls = $@"
select cast(mp.IdMetaProduccion as varchar(max))  as Id, mp.Nombre as Text, cast(0 as float) as [Percent], emp.Cantidad as Total, 
cast( 0 as float) as Actual, cast(emp.Tipo as varchar(100)) as Tipo, cast(count(c.IdCaja)  as float) as SubTotal
from MetaProduccion mp 
inner join ElementoMetaProdccion emp on mp.IdMetaProduccion = emp.IdMetaProduccion 
inner join Lote l on l.IdMetaProduccion = mp.IdMetaProduccion
inner join Caja c on l.IdLote = c.IdLote
where mp.IdProyecto ='{IdProyecto}'
group by cast(mp.IdMetaProduccion as varchar(max)) ,mp.Nombre ,emp.Cantidad,cast(emp.Tipo as varchar(100))
order by mp.Nombre
                ";


     
            l = db.Database.SqlQuery<WidgetKnob>(sqls, new SqlParameter("", "")).ToList();

            foreach (var item in l)
            {
                sqls = "";

                switch (int.Parse(item.Tipo))
                {
                    case (int)TipoObjetoEtapa.caja:
                        sqls = $@"
                         select cast(count(c.IdCaja)   as float)
                        from lote l
                        inner join Caja c on l.IdLote = c.IdLote
                        where l.IdMetaProduccion ={item.Id}
                        ";

                        break;

                    case (int)TipoObjetoEtapa.expediente:
                        sqls = $@"
                        select cast( count(e.IdExpediente)   as float)
                        from lote l
                        inner join Caja c on l.IdLote = c.IdLote
                        inner join Expediente e on c.IdCaja = e.IdCaja 
                        where l.IdMetaProduccion ={item.Id}
                        ";

                        break;
                }

                if (sqls != "")
                {

                    try
                    {
               
                        item.Actual = db.Database.SqlQuery<double>(sqls, new SqlParameter("", "")).ToList()[0];
                        if (item.Total > 0)
                        {
                            item.Percent = item.Actual / item.Total;
                      
                        }
                    }
                    catch (Exception ex)
                    {
                        FileLog.Log(ex.ToString());
                        item.Actual = 0;
                        item.Percent = 0;
                    }
                }

            }


            Table T = new Table();

            T.Rows.Add(new TableRow()
            {
                IsHeader = true,
                Cells = new List<TableCell>() {
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "" },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "%" },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "Actual" },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "Total" }
                    }
            });

            foreach (var item in l)
            {
                T.Rows.Add(new TableRow()
                {
                    IsHeader = false,
                    Cells = new List<TableCell>() {
                        new TableCell() { Align = TableCell.ALIGN_LEFT, Content =  item.Text },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = item.Percent.ToString("P") },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = item.Actual.ToString("N0") },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = item.Total.ToString("N0") }
                    }
                });
            }

            chart.Series.Add(new Serie<WidgetKnob>() { data = l });
            chart.Table = T;

            await Task.Delay(1);

            return chart;
        }

        #region Avance por etapa y meta

        public TrackingStepGlobalConfigModel GetTrackingStepGlobalConfigModel(string IdProyecto, int Id)
        {
            TrackingStepGlobalConfigModel m = new TrackingStepGlobalConfigModel();
            UserDashboardKPI ukpi = db.UserDashboardKPIs.Find(Id);

            if (!string.IsNullOrEmpty(ukpi.Params))
            {
                m.Seleccion = JsonSerializer<TrackingStepGlobalConfigModelSelection>.DeSerialize(ukpi.Params);
            }


            m.TipoLote = db.LoteProyecto.Include("TipoLote").Where(x => x.IdProyecto == IdProyecto).ToList().Select(x => new TipoLote() { IdTipoLote = x.IdTipoLote, Nombre = x.TipoLote.Nombre }).ToList();
            m.TipoLote.Insert(0, new TipoLote() { IdTipoLote = "0", Nombre = "Global" });


            m.Metas = db.MetaProduccion.Where(x => x.IdProyecto == IdProyecto).ToList().Select(x => new MetaProduccion() { Nombre = x.Nombre, IdMetaProduccion = x.IdMetaProduccion }).ToList();
            m.Metas.Insert(0, new MetaProduccion() { IdMetaProduccion = 0, Nombre = "Global" });


            foreach (var t in m.TipoLote)
            {
                List<EtapaProceso> ep = db.EtapaProceso.Where(x => x.IdTipoLote == t.IdTipoLote && x.Elminada ==false ).OrderBy(x => x.Indice).ToList();
                foreach (var e in ep)
                {
                    m.Etapas.Add(new EtapaProceso() { IdEtapaProceso = e.IdEtapaProceso, Etapa = e.Etapa, IdTipoLote = t.IdTipoLote });
                }
            }

            foreach (var t in m.TipoLote)
            {
                List<Lote> lotes = db.Lote.Where(x => x.IdTipoLote == t.IdTipoLote && x.IdProyecto == IdProyecto).OrderBy(x => x.Nombre).ToList();
                foreach (var l in lotes)
                {
                    m.Lotes.Add(new Lote() { IdLote = l.IdLote, Nombre = l.Nombre });
                }
            }

            m.Lotes.Insert(0, new Lote() { IdLote = 0, Nombre = "Global" });

            return m;

        }




        public async Task<Chart<Point>> GetAvanceMetaEtapa(int Id,  TrackingStepGlobalConfigModelSelection model, bool refresh)
        {
            StringDictionary Conteos = new StringDictionary();
            Chart<Point> chart = new Chart<Point>();
            UserDashboardKPI ukpi = db.UserDashboardKPIs.Find(Id);

            if (model != null)
            {
                ukpi.Params = JsonSerializer<TrackingStepGlobalConfigModelSelection>.Serialize(model);
                db.SaveChanges();
            }

            if (!string.IsNullOrEmpty(ukpi.Params))
            {

                if (refresh)
                {
                    ukpi.CachedChart = "";
                }

                if (string.IsNullOrEmpty(ukpi.CachedChart))
                {
                    TrackingStepGlobalConfigModelSelection config = JsonSerializer<TrackingStepGlobalConfigModelSelection>.DeSerialize(ukpi.Params);

                    List<EtapaProceso> EtapasProceso = db.EtapaProceso.Where(x => x.Elminada==false  && config.SelectedEtapas.Contains(x.IdEtapaProceso)).OrderBy(x => x.Indice).ToList();

                    string sqlLote = config.Selectedlote == 0 ? "" : $" (and c.IdLote={config.Selectedlote})";
                    string sqltipoLote = config.SelectedTipoLote == "0" ? "" : $" (and l.IdTipoLote='{config.SelectedTipoLote}')";
                    string sqlmeta = config.SelectedMeta == 0 ? "" : $" ( and l.IdMetaProduccion={config.SelectedMeta})";

                    string sqlbase = $@"
                        select count(distinct hp.IdObjetoAsociado) as Total
                        from HistorialProceso hp
                        inner join EtapaProceso ep on hp.IdEtapaProceso=ep.IdEtapaProceso and ep.Elminada=0
                        inner join Caja c on hp.IdObjetoAsociado = c.IdCaja
                        inner join Lote l on c.IdLote = l.IdLote
                        where hp.IdProyecto ='{ukpi.IdProyecto}' 
                        and ep.IdEtapaProceso='#IDETAPA#'
                        {sqlLote}
                        {sqlmeta}
                        {sqltipoLote} 
                        and hp.IdEtapaProceso='#CONDETAPA#'
                        and hp.FechaFinalizacion #CONDFECHA#
                        group by ep.IdEtapaProceso
                        ";


                    Table T = new Table();

                    T.Rows.Add(new TableRow()
                    {
                        IsHeader = true,
                        Cells = new List<TableCell>() {
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "" },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "Pendientes" },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "En ejecución" },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "Finalizados" }
                    }
                    });


                    Serie<Point> Pendientes = new Serie<Point>() { Label = "Pendientes", color = config.ColorPendiente };
                    Serie<Point> EnEjecucion = new Serie<Point>() { Label = "En ejecución", color = config.ColorEnProceso };
                    Serie<Point> Finalizados = new Serie<Point>() { Label = "Finalizados", color = config.ColorFinalizado };
 
                    int index = 0;

                    foreach (EtapaProceso ep in EtapasProceso)
                    {
                       
                        int Total = 0;
                        if (Conteos.ContainsKey(ep.IdTipoLote))
                        {
                            Total = int.Parse(Conteos[ep.IdTipoLote]);
                        }
                        else {
                            string sqlt = $@"
                                select count(distinct IdCaja)  from 
                                EtapaProceso ep 
                                inner join lote l on ep.IdTipoLote = l.IdTipoLote
                                inner join Caja c on l.IdLote = c.IdLote
                                where ep.IdEtapaProceso='{ep.IdEtapaProceso}'
                                and l.IdProyecto='{ukpi.IdProyecto}' and ep.Elminada=0
                                ";

                            Total = db.Database.SqlQuery<Nullable<int>>(sqlt, new SqlParameter("", "")).SingleOrDefault() ?? 0;
                            Conteos.Add(ep.IdTipoLote, Total.ToString());
                        }


                        string sqls = sqlbase.Replace("#CONDETAPA#", ep.IdEtapaProceso);

                        int CFinalizados = db.Database.SqlQuery<Nullable<int>>(sqls.Replace("#CONDFECHA#", " is not null").Replace("#IDETAPA#", ep.IdEtapaProceso), new SqlParameter("", "")).SingleOrDefault() ?? 0;
                        int CEnEjecución = db.Database.SqlQuery<Nullable<int>>(sqls.Replace("#CONDFECHA#", " is null").Replace("#IDETAPA#", ep.IdEtapaProceso), new SqlParameter("", "")).SingleOrDefault() ?? 0;
                        int CPendientes = Total - (CFinalizados + CEnEjecución);

                        Pendientes.data.Add(new Point() { X = index, Y = CPendientes });
                        EnEjecucion.data.Add(new Point() { X = index, Y = CEnEjecución });
                        Finalizados.data.Add(new Point() { X = index, Y = CFinalizados });

                        chart.Ticks.Add(ep.Etapa);


                        T.Rows.Add(new TableRow()
                        {
                            IsHeader = false,
                            Cells = new List<TableCell>() {
                        new TableCell() { Align = TableCell.ALIGN_LEFT, Content = ep.Etapa },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = CPendientes.ToString() },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = CEnEjecución.ToString() },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = CFinalizados.ToString() }
                    }
                        });


                        index++;

                    }

                    chart.Series.Add(Pendientes);
                    chart.Series.Add(EnEjecucion);
                    chart.Series.Add(Finalizados);
                    chart.Table = T;

                    ukpi.CachedChart = JsonSerializer<Chart<Point>>.Serialize(chart);

                }
                else
                {
                    chart = JsonSerializer<Chart<Point>>.DeSerialize(ukpi.CachedChart);
                }


            }
            if (refresh)
            {
                await db.SaveChangesAsync();
            }
            return chart;
        }




        #endregion region

        public Table GetAvanceMetaTable(string IdProyecto)
        {
            List<WidgetKnob> l = new List<WidgetKnob>();
            Table T = new Table();

            T.Rows.Add(new TableRow()
            {
                IsHeader = true,
                Cells = new List<TableCell>() {
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "Meta" },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "Tipo" },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "Total" },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "Actual" },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "Avance" }
                    }
            });

            string sqls = $@"
select cast(mp.IdMetaProduccion as varchar(max))  as Id, mp.Nombre as Text, cast(0 as float) as [Percent], emp.Cantidad as Total, cast( 0 as float) as Actual, cast(emp.Tipo as varchar(100)) as Tipo
from MetaProduccion mp 
inner join ElementoMetaProdccion emp on mp.IdMetaProduccion = emp.IdMetaProduccion 
where mp.IdProyecto ='{IdProyecto}' order by mp.Nombre
                ";


            l = db.Database.SqlQuery<WidgetKnob>(sqls, new SqlParameter("", "")).ToList();

            foreach (var item in l)
            {
                sqls = "";

                switch (int.Parse(item.Tipo))
                {
                    case (int)TipoObjetoEtapa.caja:
                        sqls = $@"
 select count(c.IdCaja) as Cajas
 from MetaProduccion mp  
  inner join lote l  on mp.IdMetaProduccion = l.IdMetaProduccion
 inner join Caja c on c.IdLote = l.IdLote
 where mp.IdMetaProduccion ={item.Id}
 group by mp.IdMetaProduccion
";
                        break;

                    case (int)TipoObjetoEtapa.expediente:
                        sqls = $@"
 select sum(c.ConteoExpedientes) as Expedientes
 from MetaProduccion mp  
  inner join lote l  on mp.IdMetaProduccion = l.IdMetaProduccion
 inner join Caja c on c.IdLote = l.IdLote
 where mp.IdMetaProduccion ={item.Id}
 group by mp.IdMetaProduccion
";

                        break;
                }

                if (sqls != "")
                {

                    try
                    {
                        item.Actual = db.Database.SqlQuery<int>(sqls, new SqlParameter("", "")).ToList()[0];
                    }
                    catch (Exception ex)
                    {

                        item.Actual = 0;
                    }

                    T.Rows.Add(new TableRow()
                    {
                        IsHeader = false,
                        Cells = new List<TableCell>() {
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = item.Text },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "Cajas" },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = item.Total.ToString() },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = item.Actual.ToString() },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = (item.Total>0 ) ? String.Format("{0:0.##}", (item.Actual/item.Total) * 100) + " %": "0" }
                    }
                    });

                }

            }



            return T;


        }


        public List<WidgetKnob> GetAvanceMeta(string IdProyecto)
        {
            List<WidgetKnob> l = new List<WidgetKnob>();

            string sqls = $@"
select cast(mp.IdMetaProduccion as varchar(max))  as Id, mp.Nombre as Text, cast(0 as float) as [Percent], emp.Cantidad as Total, cast( 0 as float) as Actual, cast(emp.Tipo as varchar(100)) as Tipo
from MetaProduccion mp 
inner join ElementoMetaProdccion emp on mp.IdMetaProduccion = emp.IdMetaProduccion 
where mp.IdProyecto ='{IdProyecto}' order by mp.Nombre
                ";


            l = db.Database.SqlQuery<WidgetKnob>(sqls, new SqlParameter("", "")).ToList();

            foreach (var item in l)
            {
                sqls = "";

                switch (int.Parse(item.Tipo))
                {
                    case (int)TipoObjetoEtapa.caja:
                        sqls = $@"
 select count(c.IdCaja) as Cajas
 from MetaProduccion mp  
  inner join lote l  on mp.IdMetaProduccion = l.IdMetaProduccion
 inner join Caja c on c.IdLote = l.IdLote
 where mp.IdMetaProduccion ={item.Id}
 group by mp.IdMetaProduccion
";

                        break;

                    case (int)TipoObjetoEtapa.expediente:
                        sqls = $@"
 select sum(c.ConteoExpedientes) as Expedientes
 from MetaProduccion mp  
  inner join lote l  on mp.IdMetaProduccion = l.IdMetaProduccion
 inner join Caja c on c.IdLote = l.IdLote
 where mp.IdMetaProduccion ={item.Id}
 group by mp.IdMetaProduccion
";

                        break;
                }

                if (sqls != "")
                {

                    try
                    {
                        item.Actual = db.Database.SqlQuery<int>(sqls, new SqlParameter("", "")).ToList()[0];
                    }
                    catch (Exception ex)
                    {

                        item.Actual = 0;
                    }
                }

            }



            return l;


        }


    }
}
