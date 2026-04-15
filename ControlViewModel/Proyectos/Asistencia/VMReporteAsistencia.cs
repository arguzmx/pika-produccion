using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.Comunes;
using DBModelSQL.DataModel;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.Asistencia
{
    public enum EstadoAsistencia {
        NoLaborable=0, Completa=1, Falta=2, Retardo=3, Incompleta=4 , Justificada=10
    }

    public class VMReporteAsistencia
    {
        public VMReporteAsistencia(DateTime Fi, DateTime Ff,string IdProyecto, int IdHorario, string IdEmpleado) {
            Inicio = Fi;
            Fin = Ff;
            if (Inicio.Ticks > Fin.Ticks) {
                DateTime temp = Fin;
                Fin = Inicio;
                Inicio = temp;
            }
            this.IdHorario = IdHorario;
            this.IdProyecto = IdProyecto;
            this.IdEmpleado = IdEmpleado;
            Registros = new List<RegistroAsistencia>();
        }

        public readonly string IdEmpleado;
        public readonly string IdProyecto;
        public readonly  DateTime Inicio;
        public readonly DateTime Fin;
        public readonly int IdHorario;

        public bool NoLaborables { get; set; }

        public string NombreReporte { get; set; }

        public HorarioLaboral Horario { get; set; }

        public List<DiaHorarioLaboral> Dias { get; set; }
        public List<RegistroAsistencia> Registros { get; set; }

        public List<ParIdTexto> Empleados { get; set; }

        public void CreaReporte()
        {
            ARGUZCTLEntities db = new ARGUZCTLEntities();

            Horario = db.HorarioLaboral.Find(IdHorario);
           this.Dias = db.DiaHorarioLaboral.Where(x =>
               x.IdHorarioLaboral == IdHorario).OrderBy(x => x.Dia).ToList();

            string filtroempleado = "";
            if (IdEmpleado != "0") {
                filtroempleado = $" and e.IdEmpleado='{IdEmpleado}'";
            }
           
            string sqls = $@"
                    select e.Nombre + ' ' + e.Apellidos as Texto, e.IdEmpleado as Id  from 
                    RolEmpleado re
                    inner join Empleado e on re.IdEmpleado = e.IdEmpleado
                    where re.IdProyecto='{IdProyecto}' and IdHorarioLaboral ={IdHorario} {filtroempleado}
                    order by  e.Nombre + ' ' + e.Apellidos
                    ";


            Empleados = db.Database.SqlQuery<ParIdTexto>(sqls, new SqlParameter("", "")).ToList();

            sqls = $@"
	            select  e.IdEmpleado as Id,  cast( CAST(ea.Fecha AS date) as datetime) as Fecha, ea.Tipo, ea.Retardo, cast(
	            case when ja.IdJustificanteAsistencia is null  then   0 else 1 end  as bit) as Justificada from 
	            RolEmpleado re
	            inner join Empleado e on re.IdEmpleado = e.IdEmpleado
	            inner join EventoAsistencia ea on e.IdEmpleado = ea.IdEmpleado and ea.IdProyecto='{IdProyecto}' 
	            left join JustificanteAsistencia ja on ea.IdJustificanteAsistencia = ja.IdJustificanteAsistencia 
	            where re.IdProyecto='{IdProyecto}' and IdHorarioLaboral ={IdHorario}
	            order by  e.Nombre + ' ' + e.Apellidos
            ";

            
            List<RegistroTemporal> asistencia = db.Database.SqlQuery<RegistroTemporal>(sqls, new SqlParameter("", "")).ToList();

            foreach (var emp in Empleados) {

                RegistroAsistencia registroasistencia = new RegistroAsistencia()
                {
                    IdEmpleado = emp.Id,
                    Nombre = emp.Texto
                };
               
                List<RegistroTemporal> empa = asistencia.Where(x => x.Id == emp.Id).ToList();

                foreach (var r in empa.Where(x=>x.Tipo== (short)TipoAsistencia.Ingreso).ToList())
                {
                    short dia = (short)r.Fecha.DayOfWeek;

                    DiaHorarioLaboral dial = this.Dias.Where(x => x.Dia == dia).FirstOrDefault();
                    FechaAsistencia fa = null;
                    if (dial != null)
                    {
                        RegistroTemporal salida;
                        if (dial.Transdia)
                        {
                            salida = empa.Where(x => x.Fecha == r.Fecha.AddDays(1) && x.Tipo == (short)TipoAsistencia.salida).FirstOrDefault();
                        }
                        else
                        {
                            salida = empa.Where(x => x.Fecha == r.Fecha && x.Tipo == (short)TipoAsistencia.salida).FirstOrDefault();
                        }


                        if (salida != null)
                        {
                            //Tiene una salida válida
                            if (!r.Retardo)
                            {
                                if (r.Justificada)
                                {
                                    fa = new FechaAsistencia() { Fecha = r.Fecha, Status = EstadoAsistencia.Justificada };
                                }
                                else
                                {
                                    fa = new FechaAsistencia() { Fecha = r.Fecha, Status = EstadoAsistencia.Retardo };
                                }
                            }
                            else {
                                fa = new FechaAsistencia() { Fecha = r.Fecha, Status = EstadoAsistencia.Completa };
                            }
                        }
                        else {
                            //NO tiene una salida
                            if (r.Justificada)
                            {
                                fa = new FechaAsistencia() { Fecha = r.Fecha, Status = EstadoAsistencia.Justificada };
                            }
                            else
                            {
                                fa = new FechaAsistencia() { Fecha = r.Fecha, Status = EstadoAsistencia.Falta };
                            }
                        }

                    }

                    if (fa != null)
                    {
                        if (registroasistencia.Fechas.Where(x => x.Fecha == fa.Fecha).Count() == 0) {
                            registroasistencia.Fechas.Add(fa);
                        }
                        
                    }
                }


                this.Registros.Add(registroasistencia);

            }


            db.Dispose();
        }


        public byte[] CrearReporteExcel()
        {

            CreaReporte();

            ARGUZCTLEntities db = new ARGUZCTLEntities();
            Proyecto p = db.Proyecto.Find(IdProyecto);
            HorarioLaboral h = db.HorarioLaboral.Find(IdHorario);

            NombreReporte = "Asistencia " + p.Nombre + $" {h.Nombre} del {this.Inicio.ToShortDateString()} al {this.Fin.ToShortDateString()}";

            DateTime actual = this.Inicio;
            List<MesHeader> Meses = new List<MesHeader>();
            int DiasTotales = 0;

            while (actual.Ticks <= this.Fin.Ticks)
            {
                bool add = true;

                if (this.Dias.Where(x => x.Dia == (short)actual.DayOfWeek).Count() == 0)
                {
                    //El dia es no laborale
                    if (!this.NoLaborables)
                    {
                        add = false;
                    }
                }
                else
                {
                    DiasTotales++;
                }

                if (add)
                {
                    MesHeader mh = Meses.Where(x => x.MesId == actual.Month && x.AnoId == actual.Year).FirstOrDefault();
                    if (mh == null)
                    {
                        mh = new MesHeader() { AnoId = actual.Year, MesId = actual.Month, Count = 1, MesText = "" };
                        switch (actual.Month)
                        {
                            case 1:
                                mh.MesText = "Enero"; break;

                            case 2:
                                mh.MesText = "Febrero"; break;

                            case 3:
                                mh.MesText = "Marzo"; break;

                            case 4:
                                mh.MesText = "Abril"; break;

                            case 5:
                                mh.MesText = "Mayo"; break;

                            case 6:
                                mh.MesText = "Junio"; break;

                            case 7:
                                mh.MesText = "Julio"; break;

                            case 8:
                                mh.MesText = "Agosto"; break;

                            case 9:
                                mh.MesText = "Septiembre"; break;

                            case 10:
                                mh.MesText = "Octubre"; break;

                            case 11:
                                mh.MesText = "Noviembre"; break;

                            case 12:
                                mh.MesText = "Diciembre"; break;
                        }
                        Meses.Add(mh);
                    }
                    else
                    {

                        mh.Count++;
                    }

                }

                actual = actual.AddDays(1);
            }

            actual = this.Inicio;

            using (var package = new ExcelPackage())
            {
                // Add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Asistencia");
                int row = 1;
                int k = 1;


                //Renglon inicial
                worksheet.Cells[row, 1].Value = "Días totales";
                worksheet.Cells[row, 2].Value = DiasTotales.ToString();
                k = 3;
                foreach(var item in Meses)
                {
                    worksheet.Cells[row, k].Value = item.MesText + " " + item.AnoId;
                    k = k + item.Count;
                }
                row++;

                //Reglonde fechas
                k = 3;
                actual = this.Inicio;
                worksheet.Cells[row, 1].Value = "Empleado";
                worksheet.Cells[row, 2].Value = "Faltas";
                while(actual.Ticks <= this.Fin.Ticks){
                    bool add = true;

                    if (this.Dias.Where(x => x.Dia == (short)actual.DayOfWeek).Count() == 0)
                    {
                        //El dia es no laborale
                        if (!this.NoLaborables)
                        {
                            add = false;
                        }
                    }

                    if (add) {
                        worksheet.Cells[row, k].Value = actual.ToString("dd");
                        k++;
                    }

                    actual = actual.AddDays(1);
                }


             
                foreach (var emp in this.Empleados) {
                    row++;
                    k = 3;
                    actual = this.Inicio;
                    RegistroAsistencia ra = this.Registros.Where(x => x.IdEmpleado == emp.Id).First();
                    int faltas = DiasTotales;
                    faltas = faltas - (ra.Fechas.Where(x => x.Status == EstadoAsistencia.Completa).Count());
                    faltas = faltas - (ra.Fechas.Where(x => x.Status == EstadoAsistencia.Justificada).Count());
                    faltas = faltas - (ra.Fechas.Where(x => x.Status == EstadoAsistencia.Retardo).Count());


                    worksheet.Cells[row, 1].Value = emp.Texto;
                    worksheet.Cells[row, 2].Value = faltas.ToString();
                    while (actual.Ticks <= this.Fin.Ticks) {
                        if (this.Dias.Where(x => x.Dia == (short)actual.DayOfWeek).Count() > 0)
                        {
                            FechaAsistencia fa = ra.Fechas.Where(x => x.Fecha.Year == actual.Year && x.Fecha.Month == actual.Month
                                             && x.Fecha.Day == actual.Day).FirstOrDefault();
                            string ico = "?";
                            if (fa != null)
                            {

                                switch (fa.Status)
                                {
                                    case EstadoAsistencia.Completa:
                                        ico = "Completa";
                                        break;

                                    case EstadoAsistencia.Incompleta:
                                        ico = "Incompleta";
                                        break;

                                    case EstadoAsistencia.Justificada:
                                        ico = "Justificada";
                                        break;

                                    case EstadoAsistencia.Retardo:
                                        ico = "Retardo";
                                        break;
                                }

                            }
                            else
                            {
                                ico = "Falta";
                            }
                            worksheet.Cells[row, k].Value = ico;
                            k++;
                        }
                        else {
                            if (this.NoLaborables) {
                                worksheet.Cells[row, k].Value = "-";
                                k++;
                            }
                        }

                        actual = actual.AddDays(1);
                    }
                }

                worksheet.Cells.AutoFitColumns(0);  //Autofit columns for all cells
                package.Workbook.Properties.Title = $"Asistencia {this.Inicio.ToShortDateString()} - {this.Fin.ToShortDateString()}";
                package.Workbook.Properties.Author = "";
                package.Workbook.Properties.Comments = $"Fecha {DateTime.Now.ToShortDateString()}";

                byte[] bin = package.GetAsByteArray();

                return bin;
            }
        }


    }



    public class RegistroAsistencia {

        public RegistroAsistencia() {
            Fechas = new List<FechaAsistencia>();
        }

        public string Nombre { get; set; }
        public string IdEmpleado { get; set; }

        public List<FechaAsistencia> Fechas { get; set; }

    }

    public class FechaAsistencia {
        public DateTime Fecha { get; set; }
        public EstadoAsistencia Status { get; set; }
    }


    public class RegistroTemporal {
        public string Id { get; set; }
        public DateTime Fecha { get; set; }

        public short Tipo { get; set; }
        public bool Justificada { get; set; }

        public bool Retardo { get; set; }

    }

}
