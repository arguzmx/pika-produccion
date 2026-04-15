using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControlUtil.log;
using ControlViewModel.Comunes;
using DBModelSQL.DataModel;

namespace ControlViewModel.Proyectos.Horarios
{
    public class HorarioVM
    {
        private ARGUZCTLEntities db;

        public HorarioVM()
        {
            db = new ARGUZCTLEntities();
        }

        #region CRUD Horarios

        public Proyecto AddProyecto(Proyecto p)
        {
            Proyecto tmp = db.Proyecto.Where(x => x.Nombre == p.Nombre
                                            && x.Status == (short)ControlDefiniciones.enums.StatusProyecto.Abierto).FirstOrDefault();
            if (tmp == null)
            {
                p.IdProyecto = Guid.NewGuid().ToString();
                p.Status = (short)ControlDefiniciones.enums.StatusProyecto.Abierto;
                p.FechaCreacion = DateTime.Now;

                db.Proyecto.Add(p);
                db.SaveChanges();
            }
            else
            {
                throw new Exception("Ya existe un proyecto abierto con este nombre.");
            }
            return p;
        }

        public Proyecto UpdateProyecto(Proyecto p, string id)
        {
            Proyecto tmp = db.Proyecto.Find(id);
            if (tmp == null)
                throw new Exception("Proyecto inexistente");

            if (db.Proyecto.Where(x => x.Nombre.ToLower() == p.Nombre.ToLower() &&
                x.IdProyecto != p.IdProyecto).Count() > 0)
            {
                throw new Exception("El nombre del proyecto ya existe.");
            }

            tmp.Nombre = p.Nombre;
            tmp.NombreSupervisor = p.NombreSupervisor;
            tmp.Direccion = p.Direccion;
            tmp.Telefono = p.Telefono;
            tmp.Email = p.Email;
            tmp.FechaInicio = p.FechaInicio;
            tmp.FechaFinalizacion = p.FechaFinalizacion;

            db.SaveChanges();
            return ProyectoSinReferencias(tmp);

        }

        public bool DeleteProyectos(string[] ids)
        {
            foreach (string id in ids)
            {
                Proyecto p = db.Proyecto.Find(id);
                if (p != null)
                {
                    db.Proyecto.Remove(p);
                    //p.Status = (short)StatusProyecto.Cerrado;
                    db.SaveChanges();
                }
            }

            return true;
        }

        public Proyecto GetProyectoById(string id)
        {
            Proyecto e = null;
            e = db.Proyecto.Find(id);
            if (e == null)
            {
                throw new Exception("El proyecto no existe");
            }
            //Creamos uan acopia para evitar referencias circulares 
            return ProyectoSinReferencias(e);
        }

        private Proyecto ProyectoSinReferencias(Proyecto p)
        {
            Proyecto pnew = new Proyecto()
            {
                IdProyecto = p.IdProyecto,
                Nombre = p.Nombre,
                Direccion = p.Direccion,
                NombreSupervisor = p.NombreSupervisor,
                Telefono = p.Telefono,
                Email = p.Email,
                FechaInicio = p.FechaInicio,
                FechaFinalizacion = p.FechaFinalizacion,
            };

            return pnew;
        }

        public PaginaResultados<HorarioVM> GetPaginaResultados(string buscar, StringDictionary Params,
            int page, int pagesize, string SortColumn, string SortDirection)
        {
            string fi = "", ff = "", fc = "";
            //short status = (short)StatusProyecto.Abierto;

            DateTime fcd = DateTime.Now;
            DateTime fid = DateTime.Now;
            DateTime ffd = DateTime.Now;

            if (Params != null)
            {

                if (Params.ContainsKey("fechaCreacion"))
                {

                    fc = Params["fechaCreacion"];
                    try
                    {
                        fcd = DateTime.Parse(fc);
                    }
                    catch (Exception)
                    {
                        fc = "";
                    }

                }

                //if (Params.ContainsKey("FechaI"))
                //{

                //    fi = Params["FechaI"];
                //    try
                //    {
                //        fid = DateTime.Parse(fi);
                //    }
                //    catch (Exception)
                //    {
                //        fi = "";
                //    }

                //}

                //if (Params.ContainsKey("FechaF"))
                //{
                //    ff = Params["FechaF"];
                //    try
                //    {
                //        ffd = DateTime.Parse(ff);
                //    }
                //    catch (Exception)
                //    {
                //        ff = "";
                //    }
                //}

                //if (Params.ContainsKey("Status"))
                //{
                //    string e = Params["Status"];
                //    switch (e)
                //    {
                //        case "true": status = (short)StatusProyecto.Abierto; break;
                //        case "false": status = (short)StatusProyecto.Cerrado; break;
                //        default:
                //            status = 1;
                //            break;
                //    }
                //}
            }



            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "Nombre";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "ASC";
            }

            PaginaResultados<HorarioVM> p = new PaginaResultados<HorarioVM>(SortColumn, SortDirection);


            string bdQuery = $@"select * from Proyecto";
            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat ymd; select count(IdProyecto) from ({bdQuery}) as data ";

            string w = $" where (1=1) ";

            //if (!string.IsNullOrEmpty(buscar))
            //{
            //    w += $" and (Nombre + NombreSupervisor + Email like '%{buscar}%')";
            //}

            //if (fc != "")
            //{
            //    w += $" and  (CONVERT(varchar(10), FechaCreacion, 111) = '{fcd.ToString("yyyy/MM/dd 00:00:00", CultureInfo.InvariantCulture)}')";
            //}

            //if (fi != "" && ff != "")
            //{
            //    w = w + $" and ( Fecha between '{fid.ToString("yyyy/MM/dd 00:00:00", CultureInfo.InvariantCulture)}' and '{ffd.ToString("yyyy/MM/dd 23:59:59", CultureInfo.InvariantCulture)}') ";
            //}
            //else
            //{
            //    if (fi != "" && ff == "")
            //    {
            //        w = w + $" and ( Fecha >= '{fid.ToString("yyyy/MM/dd 00:00:00", CultureInfo.InvariantCulture)}' ) ";
            //    }

            //    if (fi == "" && ff != "")
            //    {
            //        w = w + $" and ( Fecha <= '{ffd.ToString("yyyy/MM/dd 00:00:00", CultureInfo.InvariantCulture)}' ) ";
            //    }
            //}

            //w += $" and (Status = {status})";

            sql += w;
            sqlCount += w;

            string sqlPage = $@"set dateformat ymd; SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {((page - 1) * pagesize) + 1}
                        AND RowNum < { (((page - 1) * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";

            //FileLog.Log("sql: " + sqlPage);
            try
            {
                p.Resultados = db.Database.SqlQuery<HorarioVM>(sqlPage, new SqlParameter("", "")).ToList();
                p.TamanoPagina = pagesize;
                p.PaginaActual = page;
                p.ConteoTotal = db.Database.SqlQuery<int>(sqlCount, new SqlParameter("", "")).ToList()[0];
            }
            catch (Exception ex)
            {
                //FileLog.Log(ex.ToString());
                throw ex;
            }
            return p;
        }




        #endregion

    }
}
