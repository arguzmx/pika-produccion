using ControlViewModel.Comunes;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.Horarios
{
    public class HorariosVM
    {
        private ARGUZCTLEntities db;
        public HorariosVM()
        {
            db = new ARGUZCTLEntities();

        }


        public HorarioLaboral GetHorarioById(int id) {
            HorarioLaboral h = db.HorarioLaboral.Find(id);
            if (h == null) {
                throw new Exception("Horario inexistente");
            }

            List<DiaHorarioLaboral> dias = db.DiaHorarioLaboral.Where(x => x.IdHorarioLaboral == id).ToList();

            h = new HorarioLaboral() { Nombre = h.Nombre, IdHorarioLaboral = h.IdHorarioLaboral };
            foreach (var d in dias) {
                h.DiaHorarioLaboral.Add(new DiaHorarioLaboral() { Dia = d.Dia, HoraFinal = d.HoraFinal, HoraInicio = d.HoraInicio, Transdia = d.Transdia });
            }

            return h;
        }

        public HorarioLaboral AddHorario(EditorHorario data) {
        

            if (data.Nombre == "") {
                throw new Exception("No fue asignado un nombre para el horario");
            }

            if (db.HorarioLaboral.Where(x => x.Nombre == data.Nombre).Take(1).SingleOrDefault()!=null) {
                throw new Exception("El nombre del horario ya existe");
            }

            HorarioLaboral h = new HorarioLaboral() { Nombre = data.Nombre };
            db.HorarioLaboral.Add(h);

            DateTime fi;
            DateTime ff;
            DiaHorarioLaboral dia;

            //0 es el dia lunes, domingo es el dia 6
            fi = ParseTime(data.fi0);
            ff = ParseTime(data.ff0);
            if ((fi != DateTime.MinValue) && (ff != DateTime.MinValue)) {
                bool trans = fi.Ticks >= ff.Ticks ? true: false;
                dia = new DiaHorarioLaboral() { Dia = 1, HoraInicio = fi, HoraFinal = ff, Transdia = trans, IdHorarioLaboral = h.IdHorarioLaboral  };
                db.DiaHorarioLaboral.Add(dia);
            }

            //martes
            fi = ParseTime(data.fi1);
            ff = ParseTime(data.ff1);
            if (fi != DateTime.MinValue && ff != DateTime.MinValue)
            {
                bool trans = fi.Ticks >= ff.Ticks ? true : false;
                dia = new DiaHorarioLaboral() { Dia = 2, HoraInicio = fi, HoraFinal = ff, Transdia = trans, IdHorarioLaboral = h.IdHorarioLaboral };
                db.DiaHorarioLaboral.Add(dia);
            }

            //mie
            fi = ParseTime(data.fi2);
            ff = ParseTime(data.ff2);
            if (fi != DateTime.MinValue && ff != DateTime.MinValue)
            {
                bool trans = fi.Ticks >= ff.Ticks ? true : false;
                dia = new DiaHorarioLaboral() { Dia = 3, HoraInicio = fi, HoraFinal = ff, Transdia = trans, IdHorarioLaboral = h.IdHorarioLaboral };
                db.DiaHorarioLaboral.Add(dia);
            }

            //jue
            fi = ParseTime(data.fi3);
            ff = ParseTime(data.ff3);
            if (fi != DateTime.MinValue && ff != DateTime.MinValue)
            {
                bool trans = fi.Ticks >= ff.Ticks ? true : false;
                dia = new DiaHorarioLaboral() { Dia = 4, HoraInicio = fi, HoraFinal = ff, Transdia = trans, IdHorarioLaboral = h.IdHorarioLaboral };
                db.DiaHorarioLaboral.Add(dia);
            }

            //vie
            fi = ParseTime(data.fi4);
            ff = ParseTime(data.ff4);
            if (fi != DateTime.MinValue && ff != DateTime.MinValue)
            {
                bool trans = fi.Ticks >= ff.Ticks ? true : false;
                dia = new DiaHorarioLaboral() { Dia = 5, HoraInicio = fi, HoraFinal = ff, Transdia = trans, IdHorarioLaboral = h.IdHorarioLaboral };
                db.DiaHorarioLaboral.Add(dia);
            }
          

            //sab
            fi = ParseTime(data.fi5);
            ff = ParseTime(data.ff5);
            if (fi != DateTime.MinValue && ff != DateTime.MinValue)
            {
                bool trans = fi.Ticks >= ff.Ticks ? true : false;
                dia = new DiaHorarioLaboral() { Dia = 6, HoraInicio = fi, HoraFinal = ff, Transdia = trans, IdHorarioLaboral = h.IdHorarioLaboral };
                db.DiaHorarioLaboral.Add(dia);
            }

            //dom
            fi = ParseTime(data.fi6);
            ff = ParseTime(data.ff6);
            if (fi != DateTime.MinValue && ff != DateTime.MinValue)
            {
                bool trans = fi.Ticks >= ff.Ticks ? true : false;
                dia = new DiaHorarioLaboral() { Dia = 0, HoraInicio = fi, HoraFinal = ff, Transdia = trans, IdHorarioLaboral = h.IdHorarioLaboral };
                db.DiaHorarioLaboral.Add(dia);
            }
       

            db.SaveChanges();

            return new HorarioLaboral() { Nombre = h.Nombre , IdHorarioLaboral = h.IdHorarioLaboral };
        }

        public bool DeleteHorario(int[] Ids) {
            bool allok = true; ;

            foreach (int i in Ids) {
                bool thisok = true;
                HorarioLaboral h = db.HorarioLaboral.Find(i);

                if (h == null)
                {
                    thisok = false;
                    allok = false;
                }

                if (db.RolEmpleado.Where(x => x.IdHorarioLaboral == i).Count() > 0)
                {
                    thisok = false;
                    allok = false;
                }

                if (thisok) {
                    db.TurnoHorarioLaboral.RemoveRange(db.TurnoHorarioLaboral.Where(x => x.IdHorarioLaboral == i).ToList());
                    db.DiaHorarioLaboral.RemoveRange(db.DiaHorarioLaboral.Where(x => x.IdHorarioLaboral == i).ToList());
                    db.HorarioLaboral.Remove(h);


                    db.SaveChanges();
                }
               
            }

            return allok;
        }


        public HorarioLaboral UpdateHorario(EditorHorario data, int Id)
        {


            if (db.HorarioLaboral.Where(x => x.Nombre == data.Nombre && x.IdHorarioLaboral != Id).Count() > 0)
            {
                throw new Exception("El nombre de horario ya se encuentra registrado");
            }

            HorarioLaboral h = db.HorarioLaboral.Find(Id);

            if (h == null) {
                throw new Exception("El horario no existe");
            }

            

            List<DiaHorarioLaboral> dias = db.DiaHorarioLaboral.Where(x => x.IdHorarioLaboral == Id).ToList();

            db.DiaHorarioLaboral.RemoveRange(dias);
            db.SaveChanges();


            h.Nombre = data.Nombre;
                

            DateTime fi;
            DateTime ff;
            DiaHorarioLaboral dia;

            //0 es el dia lunes, domingo es el dia 6
            fi = ParseTime(data.fi0);
            ff = ParseTime(data.ff0);
            if ((fi != DateTime.MinValue) && (ff != DateTime.MinValue))
            {
                bool trans = fi.Ticks >= ff.Ticks ? true : false;
                dia = new DiaHorarioLaboral() { Dia = 1, HoraInicio = fi, HoraFinal = ff, Transdia = trans, IdHorarioLaboral = h.IdHorarioLaboral };
                db.DiaHorarioLaboral.Add(dia);
            }

            //martes
            fi = ParseTime(data.fi1);
            ff = ParseTime(data.ff1);
            if (fi != DateTime.MinValue && ff != DateTime.MinValue)
            {
                bool trans = fi.Ticks >= ff.Ticks ? true : false;
                dia = new DiaHorarioLaboral() { Dia = 2, HoraInicio = fi, HoraFinal = ff, Transdia = trans, IdHorarioLaboral = h.IdHorarioLaboral };
                db.DiaHorarioLaboral.Add(dia);
            }

            //mie
            fi = ParseTime(data.fi2);
            ff = ParseTime(data.ff2);
            if (fi != DateTime.MinValue && ff != DateTime.MinValue)
            {
                bool trans = fi.Ticks >= ff.Ticks ? true : false;
                dia = new DiaHorarioLaboral() { Dia = 3, HoraInicio = fi, HoraFinal = ff, Transdia = trans, IdHorarioLaboral = h.IdHorarioLaboral };
                db.DiaHorarioLaboral.Add(dia);
            }

            //jue
            fi = ParseTime(data.fi3);
            ff = ParseTime(data.ff3);
            if (fi != DateTime.MinValue && ff != DateTime.MinValue)
            {
                bool trans = fi.Ticks >= ff.Ticks ? true : false;
                dia = new DiaHorarioLaboral() { Dia = 4, HoraInicio = fi, HoraFinal = ff, Transdia = trans, IdHorarioLaboral = h.IdHorarioLaboral };
                db.DiaHorarioLaboral.Add(dia);
            }

            //vie
            fi = ParseTime(data.fi4);
            ff = ParseTime(data.ff4);
            if (fi != DateTime.MinValue && ff != DateTime.MinValue)
            {
                bool trans = fi.Ticks >= ff.Ticks ? true : false;
                dia = new DiaHorarioLaboral() { Dia = 5, HoraInicio = fi, HoraFinal = ff, Transdia = trans, IdHorarioLaboral = h.IdHorarioLaboral };
                db.DiaHorarioLaboral.Add(dia);
            }


            //sab
            fi = ParseTime(data.fi5);
            ff = ParseTime(data.ff5);
            if (fi != DateTime.MinValue && ff != DateTime.MinValue)
            {
                bool trans = fi.Ticks >= ff.Ticks ? true : false;
                dia = new DiaHorarioLaboral() { Dia = 6, HoraInicio = fi, HoraFinal = ff, Transdia = trans, IdHorarioLaboral = h.IdHorarioLaboral };
                db.DiaHorarioLaboral.Add(dia);
            }

            //dom
            fi = ParseTime(data.fi6);
            ff = ParseTime(data.ff6);
            if (fi != DateTime.MinValue && ff != DateTime.MinValue)
            {
                bool trans = fi.Ticks >= ff.Ticks ? true : false;
                dia = new DiaHorarioLaboral() { Dia = 0, HoraInicio = fi, HoraFinal = ff, Transdia = trans, IdHorarioLaboral = h.IdHorarioLaboral };
                db.DiaHorarioLaboral.Add(dia);
            }


            db.SaveChanges();

            return new HorarioLaboral() { Nombre = h.Nombre, IdHorarioLaboral = h.IdHorarioLaboral };
        }

        private DateTime ParseTime(string time) {

            try
            {
                DateTime dt = new DateTime(2001, 1, 1, int.Parse(time.Split(':')[0]), int.Parse(time.Split(':')[1]), 0);
                return dt;
            }
            catch (Exception)
            {

                return DateTime.MinValue;
            }


        }

        public PaginaResultados<HorarioTableRow> GetHorarios(int page, int pagesize, string SortColumn, string SortDirection)
        {

            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "Nombre";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "ASC";
            }

            PaginaResultados<HorarioTableRow> p = new PaginaResultados<HorarioTableRow>(SortColumn, SortDirection);


            string consultabase = @"
                   select h.IdHorarioLaboral as Id , h.Nombre 
                   from  HorarioLaboral  h
            ";

            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({consultabase}) as data ";
            string sqlCount = $"select count(id) from ({consultabase}) as data ";

            string w = $" where (1=1) ";


            sql = sql + w;
            sqlCount = sqlCount + w;

            string sqlPage = $@"SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {(page * pagesize) + 1}
                        AND RowNum < { ((page * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";



            p.Resultados = db.Database.SqlQuery<HorarioTableRow>(sqlPage, new SqlParameter("", "")).ToList();

            foreach (var h in p.Resultados) {
                List<DiaHorarioLaboral> dias = db.DiaHorarioLaboral.Where(x => x.IdHorarioLaboral == h.Id).ToList();
                foreach (var d in dias) {
                    string tdia = "";
                    switch (d.Dia) {
                        case (int)DayOfWeek.Monday:
                            tdia = "Lunes";
                            break;
                        case (int)DayOfWeek.Tuesday:
                            tdia = "Martes";
                            break;
                        case (int)DayOfWeek.Wednesday:
                            tdia = "Miércoles";
                            break;
                        case (int)DayOfWeek.Thursday:
                            tdia = "Jueves";
                            break;
                        case (int)DayOfWeek.Friday:
                            tdia = "Viernes";
                            break;
                        case (int)DayOfWeek.Saturday:
                            tdia = "Sábado";
                            break;
                        case (int)DayOfWeek.Sunday:
                            tdia = "Domingo";
                            break;
                    }

                    h.Dias.Add(new DiaLaboralTableRow() {
                        Name = tdia,
                        Inicio = d.HoraInicio.ToString("HH:mm"),
                        Fin = d.HoraFinal.ToString("HH:mm") });
                }

            }

            p.TamanoPagina = pagesize;
            p.PaginaActual = page;
            p.ConteoTotal = db.Database.SqlQuery<int>(sqlCount, new SqlParameter("", "")).ToList()[0];
            return p;
        }


    }
}
