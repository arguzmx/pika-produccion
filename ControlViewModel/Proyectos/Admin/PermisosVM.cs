using ControlUtil.log;
using ControlViewModel.Comunes;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.Admin
{
    public class PermisosVM
    {
        ARGUZCTLEntities db = new ARGUZCTLEntities();

        public ModeloVisorPermisos GetConfiguracionPermisos() {
            ModeloVisorPermisos m = new ModeloVisorPermisos();
            m.Modulos = this.GetModulosSistema().Select(x => new ParIdTexto() { Id = x.IdModuloSistema + "|" +  ( string.IsNullOrEmpty(x.IdModuloSistemaPadre) ? "": x.IdModuloSistemaPadre) , Texto = x.NombreModulo }).ToList();
            m.Permisos = new List<PermisoModulo>();
            m.Roles = this.GetRoles().Select(x => new ParIdTexto() { Id = x.IdRol, Texto = x.Nombre}).ToList();
            return m;
        }

        public ModeloVisorPermisos GetConfiguracionPermisosByrol(string IdRol)
        {
            ModeloVisorPermisos m = new ModeloVisorPermisos();
            m.Modulos = this.GetModulosSistema().Select(x => new ParIdTexto() { Id = x.IdModuloSistema + "|" + (string.IsNullOrEmpty(x.IdModuloSistemaPadre) ? "" : x.IdModuloSistemaPadre), Texto = x.NombreModulo }).ToList();
            m.Permisos = this.GetPermisoMouloRolByRol(IdRol);
            m.Roles = this.GetRoles().Where(x=>x.IdRol==IdRol).ToList().Select(x => new ParIdTexto() { Id = x.IdRol, Texto = x.Nombre }).ToList();
            return m;
        }

        public ModeloVisorPermisos GetConfiguracionPermisosByModulo(string IdModulo)
        {
            ModeloVisorPermisos m = new ModeloVisorPermisos();
            m.Modulos = this.GetModulosSistema().Where(x=>x.IdModuloSistema==IdModulo).Select(x => new ParIdTexto() { Id = x.IdModuloSistema + "|" + (string.IsNullOrEmpty(x.IdModuloSistemaPadre) ? "" : x.IdModuloSistemaPadre), Texto = x.NombreModulo }).ToList();
            m.Permisos = this.GetPermisoMouloRolByModulo(IdModulo);
            m.Roles = this.GetRoles().Select(x => new ParIdTexto() { Id = x.IdRol, Texto = x.Nombre }).ToList();
            return m;
        }

        public bool ClearNonAdminPerm()
        {
            string sqls = $"delete  from PermisoModulo ";
            db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));
            return true;
        }

        public bool UpdatePermByRole(ModelUpdatePermRol data) {
            string sqls = $"delete from PermisoModulo where IdRol='{data.RolId}' ";
            db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));

            List<string> modulos = data.Permisos.Select(x => x.IdModulo).Distinct().ToList();
 
            foreach (string m in modulos) {
 

                List<PermisoRol> ps = data.Permisos.Where(x => x.IdModulo == m).ToList();
 
                bool a = false;
                bool r = false;
                bool d = false;
                bool w = false;

                foreach (var item in ps)
                {
                   

                    switch (item.IdPermiso) {
                        case "R":
                            r = true;
                            break;

                        case "W":
                            w = true;
                            break;

                        case "D":
                            d = true;
                            break;

                        case "A":
                            a = true;
                            break;

                    }
                 
                }

                //alade solo si ay un permiso activp
                if (r || w || d || a)
                {
                    if (a) {
                        r = true; w = true; d = true;
                    }

                    db.PermisoModulo.Add(
                   new PermisoModulo()
                   {
                       Administrar = a,
                       Eliminacion = d,
                       Escritura = w,
                       IdModuloSistema = m,
                       IdRol = data.RolId,
                       Lectura = r
                   }
                   );
                }

            }
            db.SaveChanges();
           

            return true;
        }

        public bool UpdatePermByModule(ModelUpdatePermRol data)
        {
            string sqls = $"delete from PermisoModulo where IdModuloSistema='{data.RolId}'";
            db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));

            List<string> roles = data.Permisos.Select(x => x.IdModulo).Distinct().ToList();

            foreach (string m in roles)
            {


                List<PermisoRol> ps = data.Permisos.Where(x => x.IdModulo == m).ToList();

                bool a = false;
                bool r = false;
                bool d = false;
                bool w = false;

                foreach (var item in ps)
                {


                    switch (item.IdPermiso)
                    {
                        case "R":
                            r = true;
                            break;

                        case "W":
                            w = true;
                            break;

                        case "D":
                            d = true;
                            break;

                        case "A":
                            a = true;
                            break;

                    }

                }

                //alade solo si ay un permiso activp
                if (r || w || d || a)
                {
                    if (a)
                    {
                        r = true; w = true; d = true;
                    }

                    db.PermisoModulo.Add(
                   new PermisoModulo()
                   {
                       Administrar = a,
                       Eliminacion = d,
                       Escritura = w,
                       IdModuloSistema = data.RolId,
                       IdRol = m,
                       Lectura = r
                   }
                   );
                }

            }
            db.SaveChanges();


            return true;
        }

        public List<ModuloSistema> GetModulosSistema() {
            return db.ModuloSistema.Where(x => x.Activo == true).ToList();
        }

        public List<Rol> GetRoles()
        {
            return db.Rol.ToList();
        }

        public List<PermisoModulo> GetPermisoMouloRol()
        {
            return db.PermisoModulo.ToList();
        }

        public List<PermisoModulo> GetPermisoMouloRolByRol(string IdRol)
        {
            return db.PermisoModulo.Where(x=>x.IdRol==IdRol).ToList();
        }

        public List<PermisoModulo> GetPermisoMouloRolByModulo(string IdModudlo)
        {
            return db.PermisoModulo.Where(x => x.IdModuloSistema==IdModudlo).ToList();
        }

    }
}
