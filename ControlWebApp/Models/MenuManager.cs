using Angle.Helpers;
using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.Login;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Angle.Models
{
    public static class MenuManager
    {
        public static List<menu> creaMenuEmpleado(string IdEmpleado, string IdProyecto, bool IsAdmin) {

          

            if (UserCache.GetUserMenu(IdEmpleado) != null) {
                  return UserCache.GetUserMenu(IdEmpleado);
            }

            List<menu> myMenu = new List<Models.menu>();
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<ModuloSistema> modulos = db.ModuloSistema.Where(x => x.Activo == true && x.VisibleMenu == true).OrderBy(x=>x.Indice).ToList();
            List<PermisosAcceso> ps = null;
            ModeloLogin helper = new ModeloLogin();

            if (!IsAdmin)
            {
                ps = helper.GetPermisosModulosUsuario(IdEmpleado).Where(x => x.IdProyecto == IdProyecto).ToList();

            }
            else {

                ps = helper.GetPermisosModulosAdmin().ToList();
            }


            //Localiza primero todos los módulos padre
            List<ModuloSistema> padres = new List<ModuloSistema>();
            foreach (var item in ps) {
                ModuloSistema m = modulos.Where(x => x.IdModuloSistema == item.IdModuloSistema).Take(1).SingleOrDefault();
                if (m!=null && (!string.IsNullOrEmpty( m.IdModuloSistemaPadre))) {
                    ModuloSistema mp = modulos.Where(x => x.IdModuloSistema == m.IdModuloSistemaPadre).Take(1).SingleOrDefault();
                    if (mp != null) {
                        if (padres.Where(x => x.IdModuloSistema == mp.IdModuloSistema).Count() == 0) {
                            padres.Add(modulos.Where(x => x.IdModuloSistema == m.IdModuloSistemaPadre).Take(1).SingleOrDefault());
                        }
                    }
                }
            }


            foreach (var p in padres.OrderBy(x=>x.Indice).ToList()) {

                menu m = new menu() { Area = p.Area,
                    Elementos = new List<elemenoMenu>(),
                    Icon = p.Icono, ID = p.IdModuloSistema,
                    Lotes = new List<TipoLote>(),
                    Title = p.NombreModulo };

                List<ModuloSistema> hijos = modulos.Where(x => x.IdModuloSistemaPadre == p.IdModuloSistema).OrderBy(x=>x.Indice).ToList();
                foreach (var h in hijos) {
                    if (ps.Where(x => x.IdModuloSistema == h.IdModuloSistema).Count() > 0) {
                        m.Elementos.Add(new elemenoMenu()
                        {
                            Accion = h.Accion,
                            Area = h.Area,
                            Controlador = h.Controlador,
                            Icon = h.Icono,
                            ID = h.IdModuloSistema,
                            Title = h.NombreModulo
                        }); ;
                    }
                }

                myMenu.Add(m);
            }

            UserCache.SetUserMenu(IdEmpleado, myMenu);
            db.Dispose();
            return myMenu;
        }


    

        public static List<EtapaProceso> getPermisosEtapa(string IdEmpleado, ARGUZCTLEntities db)
        {

            List<EtapaProceso> etapas;
            EtapaProceso et;

            try
            {
                etapas = new List<EtapaProceso>();

                //Etapas con permiso por empleado
                List<string> IdEtapasPermitidas = (from o in db.PermisoEtapa where o.IdEmpleado == IdEmpleado && o.Lectura == true select o.IdEtapaProceso).ToList();
                foreach (string IdEt in IdEtapasPermitidas)
                {
                    et = (from o in db.EtapaProceso where o.IdEtapaProceso == IdEt && o.Elminada==false select o).FirstOrDefault();
                    if (et != null)
                    {
                        etapas.Add(et);
                    }
                }

                //Etapas con permiso por rol
                List<RolEmpleado> rolesEmpleado = (from o in db.RolEmpleado where o.IdEmpleado == IdEmpleado select o).ToList();
                if (rolesEmpleado != null)
                {
                    foreach (RolEmpleado rolE in rolesEmpleado)
                    {


                        var modRol = (from o in db.PermisoEtapa where o.IdRol == rolE.IdRol select o).ToList();
                        if (modRol != null)
                        {

                            foreach (var IdModRol in modRol)
                            {
                                if (!etapas.Exists(x => x.IdEtapaProceso == IdModRol.IdEtapaProceso))
                                {
                                    et = (from o in db.EtapaProceso where o.IdEtapaProceso == IdModRol.IdEtapaProceso && o.Elminada == false select o).FirstOrDefault();

                                    if (et != null) etapas.Add(et);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                etapas = null;
            }
            etapas = etapas.OrderBy(x => x.Indice).ToList();
            return etapas;

        }


        public static List<Proyecto> getListaProyectos(string IdEmpleado) {
            List<Proyecto> listaProyectos;

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                Empleado emp = db.Empleado.Find(IdEmpleado);
                string sql = "";
                if (emp.AdministradorSistema)
                    sql = "select * from Proyecto where Status=" + (short)StatusProyecto.Abierto;
                else
                    sql = "select * from Proyecto where IdProyecto in (select IdProyecto from RolEmpleado Where IdEmpleado = '" + IdEmpleado + "') and Status = " + (short)StatusProyecto.Abierto;
                listaProyectos = db.Database.SqlQuery<Proyecto>(sql, new System.Data.SqlClient.SqlParameter("", "")).ToList();
            }
            catch (Exception)
            {
                listaProyectos = null;
            }
            return listaProyectos;
        }

        public static List<SitioLaboral> getListaSitioLaboral(string IdProyecto) {
            List<SitioLaboral> listaSitios;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                listaSitios = db.SitioLaboral.Where(x => x.IdProyecto == IdProyecto).ToList();
            }
            catch (Exception)
            {

                listaSitios =new List<SitioLaboral>();
            }
            return listaSitios;
        }
        public static List<TipoLote> getListaTipoLote(string IdEmpleado, string IdProyecto) {
            List<TipoLote> lotes;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                lotes = new List<TipoLote>();
                LoteProyecto loteProyecto;
                TipoLote lote;

                List<EtapaProceso> etapas = new List<EtapaProceso>();
                EtapaProceso et;
                Empleado emp = db.Empleado.Find(IdEmpleado);

                if (emp.AdministradorSistema)
                {
                    var lotesProyecto = (from o in db.LoteProyecto where o.IdProyecto == IdProyecto select o.IdTipoLote).ToList();
                    if (lotesProyecto != null)
                    {
                        lotes = (from o in db.TipoLote where lotesProyecto.Any(l => o.IdTipoLote.Contains(l)) select o).ToList();
                    }
                }
                else
                {
                    //Etapas con permiso por empleado
                    List<string> IdEtapasPermitidas = (from o in db.PermisoEtapa where o.IdEmpleado == IdEmpleado && o.Lectura == true select o.IdEtapaProceso).ToList();
                    foreach (string IdEt in IdEtapasPermitidas)
                    {
                        et = (from o in db.EtapaProceso where o.IdEtapaProceso == IdEt && o.Elminada == false select o).FirstOrDefault();
                        if (et != null)
                        {
                            etapas.Add(et);
                        }
                    }

                    //Etapas con permiso por rol
                    List<RolEmpleado> rolesEmpleado = (from o in db.RolEmpleado where o.IdEmpleado == IdEmpleado select o).ToList();
                    if (rolesEmpleado != null)
                    {
                        foreach (RolEmpleado rolE in rolesEmpleado)
                        {
                            var modRol = (from o in db.PermisoEtapa where o.IdRol == rolE.IdRol select o).ToList();
                            if (modRol != null)
                            {
                                foreach (var IdModRol in modRol)
                                {
                                    if (!etapas.Exists(x => x.IdEtapaProceso == IdModRol.IdEtapaProceso))
                                    {
                                        et = (from o in db.EtapaProceso where o.IdEtapaProceso == IdModRol.IdEtapaProceso && o.Elminada == false select o).FirstOrDefault();
                                        if (et != null) etapas.Add(et);
                                    }
                                }
                            }
                        }
                    }

                    //Recupera tipos Lote en etapas con permiso

                    foreach (EtapaProceso etapa in etapas)
                    {
                        //lote = db.TipoLote.Find(etapa.IdTipoLote);
                        //if (lote != null)
                        //{
                        //    if (!lotes.Exists(x => x.IdTipoLote == lote.IdTipoLote)) lotes.Add(lote);
                        //}

                        loteProyecto = db.LoteProyecto.Where(x => x.IdTipoLote == etapa.IdTipoLote && x.IdProyecto == IdProyecto).FirstOrDefault();
                        if (loteProyecto != null)
                        {
                            lote = db.TipoLote.Find(etapa.IdTipoLote);
                            if (!lotes.Exists(x => x.IdTipoLote == loteProyecto.IdTipoLote)) lotes.Add(lote);
                        }
                    }
                }
            }
            catch (Exception)
            {
                lotes = new List<TipoLote>();
            }
            return lotes;
        }

        public static string GetImagenEmpleado(string IdEmpleado) {
            string img = "";
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                img = db.Database.SqlQuery<string>("select Foto from Empleado where IdEmpleado = '" + IdEmpleado + "'", new System.Data.SqlClient.SqlParameter("","")).FirstOrDefault();

            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error GetImagenEmpleado: " + ex.ToString());
            }
            return img;

        }

    }



    public class menu
    {
        public menu() {
            _Elementos = new List<elemenoMenu>();
            _Lotes = new List<TipoLote>();
        }

        private string _Area;

        public string Area
        {
            get { return _Area; }
            set { _Area = value; }
        }

        private string _Icon;

        public string Icon
        {
            get { return _Icon; }
            set { _Icon = value; }
        }

        private string _Title;

        public string Title
        {
            get { return _Title; }
            set { _Title = value; }
        }

        private string _ID;

        public string ID
        {
            get { return _ID; }
            set { _ID = value; }
        }


        private List<elemenoMenu> _Elementos;

        public List<elemenoMenu> Elementos
        {
            get { return _Elementos; }
            set { _Elementos = value; }
        }

        private List<TipoLote> _Lotes;

        public List<TipoLote> Lotes
        {
            get { return _Lotes; }
            set { _Lotes = value; }
        }


    }

    public class elemenoMenu
    {
        private string _Area;

        public string Area
        {
            get { return _Area; }
            set { _Area = value; }
        }

        private string _Controlador;

        public string Controlador
        {
            get { return _Controlador; }
            set { _Controlador = value; }
        }


        private string _Accion;

        public string Accion
        {
            get { return _Accion; }
            set { _Accion = value; }
        }


        private string _Icon;

        public string Icon
        {
            get { return _Icon; }
            set { _Icon = value; }
        }

        private string _Title;

        public string Title
        {
            get { return _Title; }
            set { _Title = value; }
        }

        private string _ID;

        public string ID
        {
            get { return _ID; }
            set { _ID = value; }
        }


    }

}