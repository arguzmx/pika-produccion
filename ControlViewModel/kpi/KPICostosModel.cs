using ControlUtil.log;
using ControlViewModel.Comunes;
using ControlViewModel.kpi.charting;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.kpi
{
    public class KPICostosModel
    {

        private ARGUZCTLEntities db;
        public KPICostosModel()
        {
            db = new ARGUZCTLEntities();

        }

        public List<WidgetIndicador> KPICurrencyResume(string IdProyecto)
        {
            List<WidgetIndicador> l = new List<WidgetIndicador>();

            string sqls = $@"
						select '' as Icon,   cast( sum(c.costo) as varchar(100)) as Texto, m.Nombre as SubTexto, '' as Backgroud
							from  CostoProyecto c 
							inner join Moneda m on c.MonedaId= m.Id 
							where c.IdProyecto ='{IdProyecto}'
							group by m.Nombre
							order by sum(c.costo) desc
                ";
         

            l = db.Database.SqlQuery<WidgetIndicador>(sqls, new SqlParameter("", "")).ToList();
            string bg = "success";
            for (int i = 0; i < l.Count; i++)
            {
                l[i].Backgroud = bg;
                l[i].Icon = "fa fa-dollar";
                l[i].Texto = double.Parse(l[i].Texto).ToString("C2");

                if (bg == "success")
                {
                    bg = "info";
                }
                else
                {
                    bg = "success";
                }

            }

            return l;

        }

        public Table KPICurrencyResumeTable(string IdProyecto)
        {
            List<WidgetIndicador> l = new List<WidgetIndicador>();
            Table T = new Table();

            T.Rows.Add(new TableRow()
            {
                IsHeader = true,
                Cells = new List<TableCell>() {
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "Moneda" },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "Monto" },
                    }
            });

            string sqls = $@"
						select '' as Icon,   cast( sum(c.costo) as varchar(100)) as Texto, m.Nombre as SubTexto, '' as Backgroud
							from  CostoProyecto c 
							inner join Moneda m on c.MonedaId= m.Id 
							where c.IdProyecto ='{IdProyecto}'
							group by m.Nombre
							order by sum(c.costo) desc
                ";


            l = db.Database.SqlQuery<WidgetIndicador>(sqls, new SqlParameter("", "")).ToList();
            string bg = "success";
            for (int i = 0; i < l.Count; i++)
            {
                T.Rows.Add(new TableRow()
                {
                    IsHeader = false,
                    Cells = new List<TableCell>() {
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = l[i].SubTexto },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = double.Parse(l[i].Texto).ToString("C2") },
                    }
                });

            }

            return T;

        }
    }
}
