using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.Comunes;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.Asistencia
{
    public class VMAsistencia
    {
        private ARGUZCTLEntities db;
        public VMAsistencia()
        {
            db = new ARGUZCTLEntities();

        }

        public bool Justificar(string IdProyecto, int IdHorario, string IdUsuario, string Fecha, string Motivo, string IdCreador) {

            DateTime d = new DateTime(int.Parse(Fecha.Split('-')[2]), int.Parse(Fecha.Split('-')[1]), int.Parse(Fecha.Split('-')[0]), 0, 0, 0);

            if (string.IsNullOrEmpty(Motivo.TrimStart().TrimEnd())) {
                throw new Exception("Debe especificar un motivo");
            }

            RolEmpleado re = db.RolEmpleado.Where(x => x.IdProyecto == IdProyecto && x.IdEmpleado == IdUsuario
            && x.IdHorarioLaboral == IdHorario).FirstOrDefault();


            if (re != null) {
                JustificanteAsistencia j;

                j = db.JustificanteAsistencia.Where(x => x.IdEmpleadoJustificado == IdUsuario && x.FechaInicio == d
                  && x.IdSitioLaboral == re.IdSitioLaboral && x.IdProyecto == IdProyecto).FirstOrDefault();

                if (j != null) {
                    throw new Exception("Ya existe un justificante para la fecha");
                }

                j = new JustificanteAsistencia()
                {
                    IdProyecto = IdProyecto,
                    IdSitioLaboral = re.IdSitioLaboral,
                    Motivo = Motivo,
                    FechaCreacion = DateTime.Now,
                    FechaInicio = d,
                    FechaFin = d,
                    IdEmpleadoJustificado = IdUsuario,
                    IdEmpleadoCreador = IdCreador
                };
                db.JustificanteAsistencia.Add(j);

                EventoAsistencia evs = db.EventoAsistencia.Where(x => x.IdProyecto == IdProyecto
                && x.IdSitioLaboral == re.IdSitioLaboral && x.Fecha.Year == d.Year && x.Fecha.Month == d.Month
                && x.Fecha.Day == d.Day && x.IdEmpleado == IdUsuario && x.Tipo == (short)TipoAsistencia.Ingreso).FirstOrDefault();

                if (evs == null)
                {
                    evs = new EventoAsistencia()
                    {
                        IdEmpleado = IdUsuario,
                        IdSitioLaboral = re.IdSitioLaboral,
                        IdProyecto = IdProyecto,
                        Fecha = d,
                        Tipo = (short)TipoAsistencia.Ingreso,
                        Retardo = false,
                        IndiceDia = 1,
                        Justificado = true,
                        IdJustificanteAsistencia = j.IdJustificanteAsistencia
                    };
                    db.EventoAsistencia.Add(evs);
                }
                else {
                    evs.Justificado = true;
                    evs.IdJustificanteAsistencia = j.IdJustificanteAsistencia;
                }

                db.SaveChanges();

                return true;
            }


            throw new Exception("No existe rol para el empleado");
        }

        public List<HorarioLaboral> GetHorariosProyecto(string Id) {
            List<HorarioLaboral> l = new List<HorarioLaboral>();
            foreach (var item in db.HorariosProyecto.Where(x => x.IdProyecto == Id).ToList()) {
                l.Add(db.HorarioLaboral.Find(item.IdHorarioLaboral));

            }
            return l;
        }


        public List<ParIdTexto> GetEmpleadosHorarioProyecto(string IdProyecto, int IdHorario)
        {
            List<ParIdTexto> l = new List<ParIdTexto>();
            string sqls = $@"
                    select e.Nombre + ' ' + e.Apellidos as Texto, e.IdEmpleado as Id  from 
                    RolEmpleado re
                    inner join Empleado e on re.IdEmpleado = e.IdEmpleado
                    where re.IdProyecto='{IdProyecto}' and IdHorarioLaboral ={IdHorario}
                    order by  e.Nombre + ' ' + e.Apellidos
                    ";

            FileLog.Log(sqls);

            l = db.Database.SqlQuery<ParIdTexto>(sqls, new SqlParameter("", "")).ToList();
            return l;
        }
    }
}
