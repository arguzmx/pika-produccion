using ControlUtil.log;
using ControlViewModel.Comunes;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.roles
{
    public class RolesVM
    {
        private ARGUZCTLEntities db;
        public RolesVM()
        {
            db = new ARGUZCTLEntities();
        }

        #region crud roles

        public Rol AddRol(Rol rol)
        {
            if (db.Rol.Where(x => x.Nombre.ToLower() == rol.Nombre.ToLower() &&
                x.IdRol != rol.IdRol).Count() > 0)
            {
                throw new Exception("El nombre del rol ya existe");
            }

            Rol tmp = new Rol()
            {
                IdRol = Guid.NewGuid().ToString(),
                Nombre = rol.Nombre,
                Descripcion = rol.Descripcion,
                EsSupervisor = rol.EsSupervisor,
                Costo = rol.Costo,
                PeriodoPagoId = rol.PeriodoPagoId,
                MonedaId = rol.MonedaId
            };

            db.Rol.Add(tmp);
            db.SaveChanges();

            return rol;
        }

        public Rol UpdateRol(Rol rol, string id)
        {
            Rol tmp = db.Rol.Find(id);
            if (tmp == null)
                throw new Exception("Rol inexistente");

            if (db.Rol.Where(x => x.Nombre.ToLower() == rol.Nombre.ToLower() &&
                x.IdRol != rol.IdRol).Count() > 0)
                throw new Exception("El nombre del rol ya existe.");

            tmp.Nombre = rol.Nombre;
            tmp.Descripcion = rol.Descripcion;
            tmp.EsSupervisor = rol.EsSupervisor;
            tmp.Costo = rol.Costo;
            tmp.MonedaId = rol.MonedaId;
            tmp.PeriodoPagoId = rol.PeriodoPagoId;

            db.SaveChanges();
            return RolSinReferencias(tmp);

        }

        public bool DeleteRoles(string[] ids)
        {
            foreach (string id in ids)
            {
                Rol r = db.Rol.Find(id);
                if (r != null)
                {
                    db.Rol.Remove(r);
                    db.SaveChanges();
                }
            }
            return true;
        }

        public Rol GetRolById(string id)
        {
            Rol e = null;
            e = db.Rol.Find(id);
            if (e == null)
            {
                throw new Exception("El rol no existe");
            }
            //Creamos uan acopia para evitar referencias circulares 
            return RolSinReferencias(e);
        }

        private Rol RolSinReferencias(Rol r)
        {
            Rol lNew = new Rol()
            {
                IdRol = r.IdRol,
                Nombre = r.Nombre,
                Descripcion = r.Descripcion,
                EsSupervisor = r.EsSupervisor, Costo=r.Costo, MonedaId = r.MonedaId , PeriodoPagoId  = r.PeriodoPagoId
                 
            };

            return lNew;
        }

        public PaginaResultados<RolTableRow> GetPaginaResultados(string buscar, StringDictionary Params,
            int page, int pagesize, string SortColumn, string SortDirection)
        {
            short supervisor = 1;
            if (Params != null)
            {

                if (Params.ContainsKey("EsSupervisor"))
                {
                    string e = Params["EsSupervisor"];
                    switch (e)
                    {
                        case "true": supervisor = 1; break;
                        case "false": supervisor = 0; break;
                        default:
                            supervisor = 1;
                            break;
                    }
                }
            }

            //supervisor = supervisor;

            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "Nombre";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "ASC";
            }

            PaginaResultados<RolTableRow> p = new PaginaResultados<RolTableRow>(SortColumn, SortDirection);


            string bdQuery = $@"select r.IdRol, r.Nombre, r.Descripcion, r.EsSupervisor, p.Nombre as Periodo, m.Nombre as Moneda, r.Costo  
                                from Rol r
                                inner join PeriodoPago p on r.PeriodoPagoId = p.Id
                                inner join Moneda m on r.MonedaId =m.Id";

            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat ymd; select count(IdRol) from ({bdQuery}) as data ";

            string w = $" where (1=1)";
            //w += $" and (EsSupervisor = {supervisor})";

            if (!string.IsNullOrEmpty(buscar))
            {
                w += $" and (Nombre + Descripcion like '%{buscar}%')";
            }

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
            p.Resultados = db.Database.SqlQuery<RolTableRow>(sqlPage, new SqlParameter("", "")).ToList();
            p.TamanoPagina = pagesize;
            p.PaginaActual = page;
            p.ConteoTotal = db.Database.SqlQuery<int>(sqlCount, new SqlParameter("", "")).ToList()[0];

            return p;
        }

        #endregion
    }
}
