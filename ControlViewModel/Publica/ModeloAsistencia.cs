using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBModelSQL.DataModel;
using ControlDefiniciones.enums;
using System.IO;
using System.Data.Entity;
using ControlUtil.log;

namespace ControlViewModel.Publica
{
    public class ModeloAsistencia
    {
        public ModeloAsistencia() { }



        public async Task<ResultadoAsistencia> RegistrarAsistencia(string IdUnico, string password, double tolerancia, 
            double tiempoSalida,string IdSitioLaboral, string IdProyecto, bool Entrada)
        {
            ResultadoAsistencia result = ResultadoAsistencia.invalido;
          
            result = UsuarioValido(IdUnico, password, out string IdEmpleado);
         
            if (string.IsNullOrEmpty(IdSitioLaboral)) {
                return ResultadoAsistencia.sin_sitio;
            }

            try
            {

                ARGUZCTLEntities db = new ARGUZCTLEntities();

                if (result == ResultadoAsistencia.exito)
                {
                    List<RolEmpleado> roles = await db.RolEmpleado.Where(x => x.IdEmpleado == IdEmpleado
                    && x.IdSitioLaboral == IdSitioLaboral).ToListAsync();

                    if (roles.Count == 0)
                    {
                        return ResultadoAsistencia.sin_rol;
                    }

                    if (roles.Count > 1)
                    {
                        return ResultadoAsistencia.multiples_roles;
                    }

                    if (roles[0].IdHorarioLaboral == null)
                    {
                        return ResultadoAsistencia.sinHorario;
                    }


                    EventoAsistencia ev;
                    DateTime today = DateTime.Now;
                    int day = (int)today.DayOfWeek;
                    DiaHorarioLaboral dialaboral;
                    DateTime entrada;
                    DateTime salida;
                    int idhorario = (int)roles[0].IdHorarioLaboral;

                    List<DiaHorarioLaboral> diashorario = db.DiaHorarioLaboral.Where(x =>
                     x.IdHorarioLaboral == idhorario).OrderBy(x=>x.Dia).ToList();

                    if (diashorario.Count == 0)
                    {
                        return ResultadoAsistencia.diaNoLaboral;
                    }

                    if (Entrada)
                    {
                        dialaboral = diashorario.Where(x => x.Dia == day).FirstOrDefault();
                        if (dialaboral == null) {
                            return ResultadoAsistencia.diaNoLaboral;
                        }
                        ev = db.EventoAsistencia.Where(x => x.IdEmpleado == IdEmpleado && x.Tipo == (short)TipoAsistencia.Ingreso 
                        && x.Fecha.Year == today.Year && x.Fecha.Month == today.Month && x.Fecha.Day == today.Day).FirstOrDefault();

                        if (ev != null) {
                            return ResultadoAsistencia.registro_existente;
                        }

                        entrada = new DateTime(today.Year, today.Month, today.Day, dialaboral.HoraInicio.Hour, dialaboral.HoraInicio.Minute, dialaboral.HoraInicio.Second);
                        if (today.Ticks <= (entrada.AddMinutes(tolerancia)).Ticks)
                        {
                            //Entarda a tiempo
                            ev = new EventoAsistencia();
                            ev.IdEmpleado = IdEmpleado;
                            ev.IdSitioLaboral = IdSitioLaboral;
                            ev.IdProyecto = IdProyecto;
                            ev.Fecha = today;
                            ev.Tipo = (short)TipoAsistencia.Ingreso;
                            ev.IndiceDia = 0;
                            ev.Justificado = false;
                            ev.IdJustificanteAsistencia = null;
                            ev.Retardo = false;
                            db.EventoAsistencia.Add(ev);
                            await db.SaveChangesAsync();
                            return ResultadoAsistencia.entrada;

                        }
                        else
                        {
                            //retardo
                            ev = new EventoAsistencia();
                            ev.IdEmpleado = IdEmpleado;
                            ev.IdSitioLaboral = IdSitioLaboral;
                            ev.IdProyecto = IdProyecto;
                            ev.Fecha = today;
                            ev.Tipo = (short)TipoAsistencia.Ingreso;
                            ev.IndiceDia = 0;
                            ev.Justificado = false;
                            ev.IdJustificanteAsistencia = null;
                            ev.Retardo = true;
                            db.EventoAsistencia.Add(ev);
                            await db.SaveChangesAsync();
                            return ResultadoAsistencia.retardo;
                        }

                    }
                    else {
                        int diaprevio = day == 0? 6: (day - 1) ;
                    
                        dialaboral = diashorario.Where(x => x.Dia == diaprevio && x.Transdia==true).FirstOrDefault();
            
                        if (dialaboral != null)
                        {
                            //Salida de un transdia
                            salida = new DateTime(today.Year, today.Month, today.Day, dialaboral.HoraFinal.Hour, dialaboral.HoraFinal.Minute, dialaboral.HoraFinal.Second);
                            ev = db.EventoAsistencia.Where(x => x.IdEmpleado == IdEmpleado && x.Tipo == (short)TipoAsistencia.salida
                                && x.Fecha.Year == today.Year && x.Fecha.Month == today.Month && x.Fecha.Day == today.Day).FirstOrDefault();

                            if (ev != null)
                            {
                                return ResultadoAsistencia.registro_existente;
                            }

                            ev = new EventoAsistencia();
                            ev.IdEmpleado = IdEmpleado;
                            ev.IdSitioLaboral = IdSitioLaboral;
                            ev.IdProyecto = IdProyecto;
                            ev.Fecha = today;
                            ev.Tipo = (short)TipoAsistencia.salida;
                            ev.IndiceDia = 1;
                            ev.Justificado = false;
                            ev.IdJustificanteAsistencia = null;
                            ev.Retardo = true;
                            db.EventoAsistencia.Add(ev);
                            await db.SaveChangesAsync();
                            return ResultadoAsistencia.salida;

                        }
                        else {
                            dialaboral = diashorario.Where(x => x.Dia == day && x.Transdia == false).FirstOrDefault();
                            if (dialaboral != null)
                            {
                                ev = db.EventoAsistencia.Where(x => x.IdEmpleado == IdEmpleado && x.Tipo == (short)TipoAsistencia.salida
                                 && x.Fecha.Year == today.Year && x.Fecha.Month == today.Month && x.Fecha.Day == today.Day).FirstOrDefault();

                                if (ev != null)
                                {
                                    return ResultadoAsistencia.registro_existente;
                                }

                                ev = new EventoAsistencia();
                                ev.IdEmpleado = IdEmpleado;
                                ev.IdSitioLaboral = IdSitioLaboral;
                                ev.IdProyecto = IdProyecto;
                                ev.Fecha = today;
                                ev.Tipo = (short)TipoAsistencia.salida;
                                ev.IndiceDia = 1;
                                ev.Justificado = false;
                                ev.IdJustificanteAsistencia = null;
                                ev.Retardo = true;
                                db.EventoAsistencia.Add(ev);
                                await db.SaveChangesAsync();
                                return ResultadoAsistencia.salida;

                            }
                            else {

                                return ResultadoAsistencia.diaNoLaboral;
                            }

                           
                        }

                    }


                }
                else {
                    return ResultadoAsistencia.invalido;
                }

            }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString());
                return ResultadoAsistencia.error;
            }
         
        }


        public ReporteAsistencia DetalleReporte(DateTime FechaInicio, DateTime FechaFin, string IdProyecto, string IdSitioLaboral, int IdHorarioLaboral, int IdTurnoHorarioLaboral)
        {
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            Empleado emp;
            ReporteAsistencia reporte = new ReporteAsistencia();
            HorarioLaboral horario = new HorarioLaboral();
            List<TurnoHorarioLaboral> turnos = new List<TurnoHorarioLaboral>();
            List<DiaHorarioLaboral> dias = new List<DiaHorarioLaboral>();
            EventoAsistencia evento;
            DiaHorarioLaboral dia;
            DiaEvento de;
            List<RolEmpleado> empleadosEnTurno;

            try
            {
                reporte.reportes = new List<ReporteAsistencia>();
                reporte.FechasHeader = new List<DiaEvento>();

                FechaFin = FechaFin.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
                List<EventoAsistencia> eventos = (from o in db.EventoAsistencia where (o.IdProyecto == IdProyecto || IdProyecto == "") && (o.IdSitioLaboral == IdSitioLaboral || IdSitioLaboral == "") && o.Fecha >= FechaInicio && o.Fecha <= FechaFin select o).ToList();
                if (!string.IsNullOrEmpty(IdProyecto) && !string.IsNullOrEmpty(IdSitioLaboral))
                {
                    if (FechaFin.Date >= FechaInicio.Date)
                    {
                        if (IdHorarioLaboral > 0)
                        {
                            if (IdTurnoHorarioLaboral > 0)
                            {
                                turnos = db.TurnoHorarioLaboral.Where(x => x.IdTurnoHorarioLaboral == IdTurnoHorarioLaboral).ToList();
                            }
                            else
                            {
                                //Si no ingresa turno (sin funcion por el momento)
                                horario = db.HorarioLaboral.Where(x => x.IdHorarioLaboral == IdHorarioLaboral).FirstOrDefault();
                                //turnos.AddRange(horario.TurnoHorarioLaboral);
                            }

                            foreach (TurnoHorarioLaboral t in turnos)
                            {
                                dias.AddRange(t.DiaHorarioLaboral);
                            }
                        }

                        foreach (TurnoHorarioLaboral turno in turnos)
                        {
                            empleadosEnTurno = db.RolEmpleado.Where(x => x.IdHorarioLaboral == turno.IdHorarioLaboral && x.IdTurnoHorarioLaboral == turno.IdTurnoHorarioLaboral).Distinct().ToList();
                            if (empleadosEnTurno != null)
                            {
                                foreach (RolEmpleado re in empleadosEnTurno)
                                {
                                    emp = db.Empleado.Find(re.IdEmpleado);
                                    if (!reporte.reportes.Any(x => x.empleado.IdEmpleado == re.IdEmpleado))
                                    {
                                        reporte.reportes.Add(new ReporteAsistencia(emp));
                                    }
                                }
                                foreach (DateTime day in EachDay(FechaInicio, FechaFin))
                                {
                                    short dayOfweek = (short)day.DayOfWeek;
                                    dia = db.DiaHorarioLaboral.Where(x => x.Dia == dayOfweek && x.IdTurnoHorarioLaboral == turno.IdTurnoHorarioLaboral).FirstOrDefault();
                                    de = new DiaEvento(day);
                                    reporte.FechasHeader.Add(de);
                                    foreach (ReporteAsistencia r in reporte.reportes)
                                    {
                                        if (dia != null)
                                        {
                                            de.IdEmpleado = r.empleado.IdEmpleado;
                                            evento = eventos.Where(x => x.IdEmpleado == r.empleado.IdEmpleado && x.Fecha.Date == day.Date && x.Tipo == (short)TipoAsistencia.Ingreso).FirstOrDefault();
                                            if (evento != null)
                                            {
                                                de.Retardo = evento.Retardo;
                                                de.Falta = false;
                                                de.HoraLlegada = evento.Fecha;
                                                evento = null;
                                                evento = eventos.Where(x => x.IdEmpleado == r.empleado.IdEmpleado && x.Fecha.Date == day.Date && x.Tipo == (short)TipoAsistencia.salida).FirstOrDefault();
                                                if (evento != null) de.HoraSalida = evento.Fecha;
                                                else de.HoraSalida = dia.HoraFinal;
                                            }
                                            else de.Falta = true;
                                        }
                                        else de.NoLaborable = true;

                                        r.Fechas.Add(de);
                                        evento = null;
                                    }
                                }
                            }
                        }
                    }
                    else reporte.result = ResultadoReportes.fechasInvalidas;
                }
                else reporte.result = ResultadoReportes.datosVacios;
                reporte.reportes = reporte.reportes.OrderBy(x => x.empleado.Apellidos).ToList();
            }
            catch (Exception ex)
            {
                reporte.reportes = new List<ReporteAsistencia>();
                ControlUtil.log.FileLog.Log("Error Detalle Incidencias  \n" + ex.ToString());
            }
            return reporte;

        }

        public ReporteAsistencia BuscarReporte(DateTime FechaInicio, DateTime FechaFin, string IdProyecto, string IdSitioLaboral, int IdHorarioLaboral, int IdTurnoHorarioLaboral)
        {
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            Empleado emp;
            ReporteAsistencia reporte = new ReporteAsistencia();
            HorarioLaboral horario = new HorarioLaboral();
            List<TurnoHorarioLaboral> turnos = new List<TurnoHorarioLaboral>();
            List<DiaHorarioLaboral> dias = new List<DiaHorarioLaboral>();
            EventoAsistencia evento;
            DiaHorarioLaboral dia;
            List<RolEmpleado> empleadosEnTurno;

            try
            {

                reporte.reportes = new List<ReporteAsistencia>();

                FechaFin = FechaFin.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
                List<EventoAsistencia> eventos = (from o in db.EventoAsistencia where (o.IdProyecto == IdProyecto || IdProyecto == "") && (o.IdSitioLaboral == IdSitioLaboral || IdSitioLaboral == "") && o.Tipo == (short)TipoAsistencia.Ingreso && o.Fecha >= FechaInicio && o.Fecha <= FechaFin select o).ToList();
                if (!string.IsNullOrEmpty(IdProyecto) && !string.IsNullOrEmpty(IdSitioLaboral))
                {
                    if (FechaFin.Date >= FechaInicio.Date)
                    {
                        if (IdHorarioLaboral > 0)
                        {
                            if (IdTurnoHorarioLaboral > 0)
                            {
                                turnos = db.TurnoHorarioLaboral.Where(x => x.IdTurnoHorarioLaboral == IdTurnoHorarioLaboral).ToList();
                            }
                            else
                            {
                                //Si no ingresa turno (sin funcion por el momento)
                                horario = db.HorarioLaboral.Where(x => x.IdHorarioLaboral == IdHorarioLaboral).FirstOrDefault();
                                //turnos.AddRange(horario.TurnoHorarioLaboral);
                            }

                            foreach (TurnoHorarioLaboral t in turnos)
                            {
                                dias.AddRange(t.DiaHorarioLaboral);
                            }
                        }

                        foreach (TurnoHorarioLaboral turno in turnos)
                        {
                            empleadosEnTurno = db.RolEmpleado.Where(x => x.IdHorarioLaboral == turno.IdHorarioLaboral && x.IdTurnoHorarioLaboral == turno.IdTurnoHorarioLaboral).Distinct().ToList();
                            if (empleadosEnTurno != null)
                            {
                                foreach (RolEmpleado re in empleadosEnTurno)
                                {
                                    emp = db.Empleado.Find(re.IdEmpleado);
                                    if (!reporte.reportes.Any(x => x.empleado.IdEmpleado == re.IdEmpleado))
                                    {
                                        reporte.reportes.Add(new ReporteAsistencia(emp));
                                    }
                                }
                                foreach (DateTime day in EachDay(FechaInicio, FechaFin))
                                {
                                    short dayOfweek = (short)day.DayOfWeek;
                                    dia = db.DiaHorarioLaboral.Where(x => x.Dia == dayOfweek && x.IdTurnoHorarioLaboral == turno.IdTurnoHorarioLaboral).FirstOrDefault();
                                    if (dia != null)
                                    {
                                        foreach (ReporteAsistencia r in reporte.reportes)
                                        {
                                            evento = eventos.Where(x => x.IdEmpleado == r.empleado.IdEmpleado && x.Fecha.Date == day.Date).FirstOrDefault();
                                            if (evento != null && evento.Retardo)
                                                r.retardos += 1;
                                            else
                                                r.faltas += 1;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else reporte.result = ResultadoReportes.fechasInvalidas;
                }
                else reporte.result = ResultadoReportes.datosVacios;
                reporte.reportes = reporte.reportes.OrderBy(x => x.empleado.Apellidos).ToList();
            }
            catch (Exception ex)
            {
                reporte.reportes = new List<ReporteAsistencia>();
                ControlUtil.log.FileLog.Log("Error Buscar Incidencias  \n" + ex.ToString());
            }
            return reporte;
        }

        public IEnumerable<DateTime> EachDay(DateTime from, DateTime thru)
        {
            for (var day = from.Date; day.Date <= thru.Date; day = day.AddDays(1))
                yield return day;
        }

        public ResultadoAsistencia UsuarioValido(string IdUnico, string password, out string IdEmpleado)
        {
            Empleado emp = null;
            IdEmpleado = "";
            if (!string.IsNullOrEmpty(IdUnico) && !string.IsNullOrEmpty(password))
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                emp = db.Empleado.Where(x => x.IdUnico == IdUnico).FirstOrDefault();
                if (emp != null)
                {
                    if (password == ControlUtil.Secutity.RijndaelAlgorithm.Decrypt(emp.Contrasena))
                    {
                        RolEmpleado re = db.RolEmpleado.Where(x => x.IdEmpleado == emp.IdEmpleado).FirstOrDefault();
                        if (re != null)
                        {
                            IdEmpleado = emp.IdEmpleado;
                            return ResultadoAsistencia.exito;
                        }
                        else
                        {
                            return ResultadoAsistencia.sinHorario;
                        }
                    }
                }
            }
            return ResultadoAsistencia.invalido;
        }

        public static List<Empleado> getEmpleadosEnSitio(string IdSitioLaboral) {
            List<Empleado> empleados = new List<Empleado>();
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                SitioLaboral sitio = db.SitioLaboral.Find(IdSitioLaboral);
                string query = "select * from Empleado where IdEmpleado in (select distinct IdEmpleado from RolEmpleado where IdProyecto = '" + sitio.IdProyecto + "' and IdSitioLaboral = '" + sitio.IdSitioLaboral + "')";
                empleados = db.Database.SqlQuery<Empleado>(query, new System.Data.SqlClient.SqlParameter("", "")).ToList();
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("ErrorGetEMpleadosProecto: " + ex.ToString());
                empleados = null;
            }

            return empleados;
        }
        public static List<SitioLaboral> getSitiosLaboral(string IdUnico)
        {
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<SitioLaboral> listSitios = new List<SitioLaboral>();
            SitioLaboral sitio;
            Empleado emp = db.Empleado.Where(x => x.IdUnico == IdUnico).FirstOrDefault();
            if (emp != null)
            {
                List<RolEmpleado> listRoles = db.RolEmpleado.Where(x => x.IdEmpleado == emp.IdEmpleado).ToList();

                if (listRoles != null)
                {
                    foreach (RolEmpleado rol in listRoles)
                    {
                        if (!listSitios.Any(x=>x.IdSitioLaboral == rol.IdSitioLaboral))
                        {
                            sitio = db.SitioLaboral.Find(rol.IdSitioLaboral);
                            listSitios.Add(sitio);
                        }
                    }
                }
                else
                {
                    listSitios = null;
                }

            }
            return listSitios;
        }

        public static List<SitioLaboral> GetSitiosProyecto(string IdProyecto) {
            List<SitioLaboral> sitiosProyecto = new List<SitioLaboral>();
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                sitiosProyecto = db.SitioLaboral.Where(x => x.IdProyecto == IdProyecto).ToList();
            }
            catch (Exception)
            {

            }
            return sitiosProyecto;
        }

        public static HorarioLaboral getHorarioLaboral(string IdEmpleado, string IdSitioLaboral)
        {
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            RolEmpleado re = db.RolEmpleado.Where(x => x.IdEmpleado == IdEmpleado && x.IdSitioLaboral == IdSitioLaboral).FirstOrDefault();
            if (re != null)
            {
                HorarioLaboral horario = db.HorarioLaboral.Find(re.IdHorarioLaboral);
                if (horario != null)
                    return horario;
            }

            return null;
        }

        public static TurnoHorarioLaboral getTurnoLaboral(string IdEmpleado, string IdSitioLaboral)
        {
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            RolEmpleado re = db.RolEmpleado.Where(x => x.IdEmpleado == IdEmpleado && x.IdSitioLaboral == IdSitioLaboral).FirstOrDefault();
            if (re != null)
            {
                TurnoHorarioLaboral turno = db.TurnoHorarioLaboral.Find(re.IdTurnoHorarioLaboral);
                if (turno != null)
                    return turno;
            }
            return null;
        }

        public ResultadoReportes CrearReporteCSV(List<ReporteAsistencia> reportes)
        {
            ResultadoReportes result = ResultadoReportes.exito;
            try
            {
                String pathFile = Path.Combine(Path.GetTempPath(), "ReporteIncidenciasCSV.csv");
                if (File.Exists(pathFile)) File.Delete(pathFile);
                StreamWriter sw = File.CreateText(pathFile);
                sw.WriteLine("\"Empleado\",\"Retardos\",\"Faltas\"");
                foreach (ReporteAsistencia reporte in reportes)
                {
                    sw.WriteLine(string.Format("\"{0}\",\"{1}\",\"{2}\"",
                        reporte.empleado.Nombre + " " + reporte.empleado.Apellidos,
                        reporte.retardos,
                        reporte.faltas));
                }
                sw.Flush();
                sw.BaseStream.Seek(0, SeekOrigin.Begin);
                sw.Dispose();
            }
            catch (Exception ex)
            {
                result = ResultadoReportes.error;
                ControlUtil.log.FileLog.Log("Error CrearReporteCSV " + ex.ToString());
            }
            return result;
        }

        public ResultadoReportes CrearDetalleReporteCSV(ReporteAsistencia reporte)
        {
            ResultadoReportes result = ResultadoReportes.exito;
            try
            {
                string line = "";
                String pathFile = Path.Combine(Path.GetTempPath(), "DetalleReporteCSV.csv");
                if (File.Exists(pathFile)) File.Delete(pathFile);
                StreamWriter sw = File.CreateText(pathFile);
                line = "Empleado,";
                foreach (DiaEvento dia in reporte.FechasHeader)
                {
                    line += dia.DiaActual.Date.ToShortDateString() + ",";
                }
                sw.WriteLine(line);
                foreach (ReporteAsistencia r in reporte.reportes)
                {
                    line = r.empleado.Apellidos + " " + r.empleado.Nombre + ",";
                    foreach (DiaEvento dia in r.Fechas)
                    {
                        if (dia.IdEmpleado == r.empleado.IdEmpleado)
                        {
                            if (!dia.Falta)
                            {
                                line += dia.HoraLlegada.ToShortTimeString() + " - " + dia.HoraSalida.ToShortTimeString();
                                if (dia.Retardo)
                                    line += " RETARDO";
                                line += ",";
                            }
                            else line += "Inasistencia,";
                        }
                        else
                        {
                            if (dia.NoLaborable)
                                line += "No laborable,";
                            else
                                line += "Inasistencia,";
                        }

                    }
                    sw.WriteLine(line);
                }
                sw.Flush();
                sw.BaseStream.Seek(0, SeekOrigin.Begin);
                sw.Dispose();
            }
            catch (Exception ex)
            {
                result = ResultadoReportes.error;
                ControlUtil.log.FileLog.Log("Error CrearDetalleReporteCSV " + ex.ToString());
            }
            return result;
        }
    }

    public class ReporteAsistencia
    {

        public Empleado empleado { get; set; }
        public int retardos { get; set; }
        public int faltas { get; set; }
        public List<ReporteAsistencia> reportes { get; set; }
        public List<EventoAsistencia> eventos { get; set; }
        public List<DiaEvento> FechasHeader { get; set; }
        public List<DiaEvento> Fechas { get; set; }
        public ResultadoReportes result { get; set; }

        public ReporteAsistencia() { }
        public ReporteAsistencia(Empleado emp)
        {
            empleado = emp;
            retardos = 0;
            faltas = 0;
            Fechas = new List<DiaEvento>();
            FechasHeader = new List<DiaEvento>();
        }
    }

    public class DiaEvento
    {
        public String IdEmpleado { get; set; }
        public DateTime DiaActual { get; set; }
        public DayOfWeek dayOfWeek { get; set; }
        public DateTime HoraLlegada { get; set; }
        public DateTime HoraSalida { get; set; }
        public bool Retardo { get; set; }
        public bool Falta { get; set; }
        public bool NoLaborable { get; set; }
        public DiaEvento() { }

        public DiaEvento(DateTime diaActual)
        {
            this.DiaActual = diaActual;
            this.dayOfWeek = diaActual.DayOfWeek;
            this.Retardo = false;
            this.Falta = false;
            this.NoLaborable = false;
        }
    }
}
