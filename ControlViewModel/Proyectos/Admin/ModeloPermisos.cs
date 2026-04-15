using ControlDefiniciones.enums;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.Admin
{
    public class ModeloPermisos
    {
        private string _IdDestinatario;

        public string IdDestinatario
        {
            get { return _IdDestinatario; }
            set { _IdDestinatario = value; }
        }

        private string _IdObjetoTabla;

        public string IdObjetoTabla
        {
            get { return _IdObjetoTabla; }
            set { _IdObjetoTabla = value; }
        }

        private TipoDestinatarioPermiso _tipoAcceso;

        public TipoDestinatarioPermiso tipoAcceso
        {
            get { return _tipoAcceso; }
            set { _tipoAcceso = value; }
        }

        private TipoPermiso _tipoPermiso;

        public TipoPermiso tipoPermiso
        {
            get { return _tipoPermiso; }
            set { _tipoPermiso = value; }
        }

        private bool _leer;

        public bool leer
        {
            get { return _leer; }
            set { _leer = value; }
        }

        private bool _escribir;

        public bool escribir
        {
            get { return _escribir; }
            set { _escribir = value; }
        }

        private bool _eliminar;

        public bool eliminar
        {
            get { return _eliminar; }
            set { _eliminar = value; }
        }

        public ModeloPermisos() { }

        public string guardarPermisos(List<ModeloPermisos> permisos)
        {
            string result = "";
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                PermisoEtapa pe;
                PermisoModulo pm;

                foreach (ModeloPermisos permiso in permisos)
                {
                    switch (permiso.tipoPermiso)
                    {
                        case TipoPermiso.ModuloSistema:
                            pm = (from o in db.PermisoModulo where (o.IdEmpleado == permiso.IdDestinatario || o.IdRol == permiso.IdDestinatario) && o.IdModuloSistema == permiso.IdObjetoTabla select o).FirstOrDefault();

                            if (pm != null)
                            {
                                switch (permiso.tipoAcceso)
                                {
                                    case TipoDestinatarioPermiso.empleado:
                                        pm.IdEmpleado = permiso.IdDestinatario;
                                        break;
                                    case TipoDestinatarioPermiso.rol:
                                        pm.IdRol = permiso.IdDestinatario;
                                        break;
                                }

                                pm.IdModuloSistema = permiso.IdObjetoTabla;
                                pm.TipoAcceso = (short)permiso.tipoAcceso;
                                pm.Lectura = permiso.leer;
                                pm.Escritura = permiso.escribir;
                                pm.Eliminacion = permiso.eliminar;

                                if (pm.Escritura || pm.Eliminacion && pm.Lectura == false)
                                {
                                    pm.Lectura = true;
                                }

                                if (!pm.Lectura && !pm.Escritura && !pm.Eliminacion)
                                {
                                    db.PermisoModulo.Remove(pm);
                                }

                                db.SaveChanges();
                            }
                            else
                            {
                                pm = new PermisoModulo();
                                switch (permiso.tipoAcceso)
                                {
                                    case TipoDestinatarioPermiso.empleado:
                                        pm.IdEmpleado = permiso.IdDestinatario;
                                        break;
                                    case TipoDestinatarioPermiso.rol:
                                        pm.IdRol = permiso.IdDestinatario;
                                        break;
                                }

                                pm.IdModuloSistema = permiso.IdObjetoTabla;
                                pm.TipoAcceso = (short)permiso.tipoAcceso;
                                pm.Lectura = permiso.leer;
                                pm.Escritura = permiso.escribir;
                                pm.Eliminacion = permiso.eliminar;

                                if (pm.Lectura || pm.Escritura || pm.Eliminacion)
                                {
                                    if (pm.Escritura || pm.Eliminacion && pm.Lectura == false)
                                    {
                                        pm.Lectura = true;
                                    }

                                    db.PermisoModulo.Add(pm);
                                    db.SaveChanges();
                                }
                            }

                            break;

                        case TipoPermiso.EtapaProceso:
                            pe = (from o in db.PermisoEtapa where (o.IdEmpleado == permiso.IdDestinatario || o.IdRol == permiso.IdDestinatario) && o.IdEtapaProceso == permiso.IdObjetoTabla select o).FirstOrDefault();
                            if (pe != null)
                            {
                                switch (permiso.tipoAcceso)
                                {
                                    case TipoDestinatarioPermiso.empleado:
                                        pe.IdEmpleado = permiso.IdDestinatario;
                                        break;
                                    case TipoDestinatarioPermiso.rol:
                                        pe.IdRol = permiso.IdDestinatario;
                                        break;
                                }

                                pe.IdEtapaProceso = permiso.IdObjetoTabla;
                                pe.TipoAcceso = (short)permiso.tipoAcceso;
                                pe.Lectura = permiso.leer;
                                pe.Escritura = permiso.escribir;
                                pe.Eliminacion = permiso.eliminar;


                                if (pe.Escritura || pe.Eliminacion && pe.Lectura == false)
                                {
                                    pe.Lectura = true;
                                }

                                if (!pe.Lectura && !pe.Escritura && !pe.Eliminacion)
                                {
                                    db.PermisoEtapa.Remove(pe);
                                }

                                db.SaveChanges();
                            }
                            else
                            {
                                pe = new PermisoEtapa();
                                switch (permiso.tipoAcceso)
                                {
                                    case TipoDestinatarioPermiso.empleado:
                                        pe.IdEmpleado = permiso.IdDestinatario;
                                        break;
                                    case TipoDestinatarioPermiso.rol:
                                        pe.IdRol = permiso.IdDestinatario;
                                        break;
                                }

                                pe.IdEtapaProceso = permiso.IdObjetoTabla;
                                pe.TipoAcceso = (short)permiso.tipoAcceso;
                                pe.Lectura = permiso.leer;
                                pe.Escritura = permiso.escribir;
                                pe.Eliminacion = permiso.eliminar;

                                if (pe.Lectura || pe.Escritura || pe.Eliminacion)
                                {
                                    if (pe.Escritura || pe.Eliminacion && pe.Lectura == false)
                                    {
                                        pe.Lectura = true;
                                    }

                                    db.PermisoEtapa.Add(pe);
                                    db.SaveChanges();
                                }
                            }

                            break;
                    }
                    result = "ok";
                }
            }
            catch (Exception ex)
            {
                result = "error";
            }

            return result;
        }

        public bool establecerPermisosModuloRolEmpleado(string IdRol, string IdEmpleado) {
            bool result = false;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                PermisoModulo pm;
                List<PermisoModulo> permisos = (from o in db.PermisoModulo where o.IdRol == IdRol select o).ToList();
                if (permisos != null)
                {
                    foreach (PermisoModulo p in permisos)
                    {
                        pm = (from o in db.PermisoModulo where o.IdEmpleado == IdEmpleado  && o.IdModuloSistema == p.IdModuloSistema select o).FirstOrDefault();

                        if (pm != null)
                        {
                            pm.IdEmpleado = IdEmpleado;
                            pm.IdRol = IdRol;
                            pm.IdModuloSistema = p.IdModuloSistema;
                            pm.TipoAcceso = p.TipoAcceso;
                            pm.Lectura = p.Lectura;
                            pm.Escritura = p.Escritura;
                            pm.Eliminacion = p.Eliminacion;

                            db.SaveChanges();
                            result = true;
                        }
                        else
                        {
                            pm = new PermisoModulo();
                            pm.IdEmpleado = IdEmpleado;
                            pm.IdRol = IdRol;
                            pm.IdModuloSistema = p.IdModuloSistema;
                            pm.TipoAcceso = p.TipoAcceso;
                            pm.Lectura = p.Lectura;
                            pm.Escritura = p.Escritura;
                            pm.Eliminacion = p.Eliminacion;

                            db.PermisoModulo.Add(pm);
                            db.SaveChanges();
                            result = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error establecerPermisosModulo 227: "+ex.ToString());
            }

            return result;
        }

        public bool establecerPermisosEtapaRolEmpleado(string IdRol, string IdEmpleado) {

            bool result = false;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                PermisoEtapa pe;
                List<PermisoEtapa> permisos = (from o in db.PermisoEtapa where o.IdRol == IdRol select o).ToList();
                if (permisos != null)
                {
                    foreach (PermisoEtapa p in permisos)
                    {
                        pe = (from o in db.PermisoEtapa where o.IdEmpleado == IdEmpleado && o.IdEtapaProceso == p.IdEtapaProceso select o).FirstOrDefault();

                        if (pe != null)
                        {
                            pe.IdEmpleado = IdEmpleado;
                            pe.IdRol = IdRol;
                            pe.IdEtapaProceso = p.IdEtapaProceso;
                            pe.TipoAcceso = p.TipoAcceso;
                            pe.Lectura = p.Lectura;
                            pe.Escritura = p.Escritura;
                            pe.Eliminacion = p.Eliminacion;

                            db.SaveChanges();
                            result = true;
                        }
                        else
                        {
                            pe = new PermisoEtapa();
                            pe.IdEmpleado = IdEmpleado;
                            pe.IdRol = IdRol;
                            pe.IdEtapaProceso = p.IdEtapaProceso;
                            pe.TipoAcceso = p.TipoAcceso;
                            pe.Lectura = p.Lectura;
                            pe.Escritura = p.Escritura;
                            pe.Eliminacion = p.Eliminacion;

                            db.PermisoEtapa.Add(pe);
                            db.SaveChanges();
                            result = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error establecerPermisosEtapaRolEmpleado 277: " + ex.ToString());
            }

            return result;
        }

        public bool removerPermisosModuloEmpleado(string IdRol, string IdEmpleado)
        {
            bool result = false;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                List<PermisoEtapa> permisos = (from o in db.PermisoEtapa where o.IdRol == IdRol && o.IdEmpleado == IdEmpleado select o).ToList();
                if (permisos != null)
                {
                    foreach (PermisoEtapa pe in permisos)
                    {
                        db.PermisoEtapa.Remove(pe);
                    }
                    db.SaveChanges();
                    result = true;
                }

            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error removerPermisosModuloEmpleado 332: " + ex.ToString());
            }
            return result;
        }
        public bool removerPermisosEtapaEmpleado(string IdRol, string IdEmpleado) {
            bool result = false;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                List<PermisoEtapa> permisos = (from o in db.PermisoEtapa where o.IdRol == IdRol && o.IdEmpleado == IdEmpleado select o).ToList();
                if (permisos != null)
                {
                    foreach (PermisoEtapa pm in permisos)
                    {
                        db.PermisoEtapa.Remove(pm);
                    }
                    db.SaveChanges();
                    result = true;
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error removerPermisosModuloEmpleado: " + ex.ToString());
            }
            return result;
        }
        //public bool establecerPermisosSupervisor(string IdEmpleado) {
        //    bool result = false;
        //    try
        //    {
        //        ARGUZCTLEntities db = new ARGUZCTLEntities();
        //        List<ModuloSistema> modulos = db.ModuloSistema.ToList();
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }

        //    return result;
        //}
    }
    public class ListaEmpleadoRol
    {
        private string _IdObjeto;

        public string IdObjeto
        {
            get { return _IdObjeto; }
            set { _IdObjeto = value; }
        }

        private string _NombreObjeto;

        public string NombreObjeto
        {
            get { return _NombreObjeto; }
            set { _NombreObjeto = value; }
        }

        private TipoDestinatarioPermiso _tipo;

        public TipoDestinatarioPermiso tipo
        {
            get { return _tipo; }
            set { _tipo = value; }
        }

        public ListaEmpleadoRol(string idObjeto, string nombreObjeto, TipoDestinatarioPermiso tipo)
        {
            _IdObjeto = idObjeto;
            _NombreObjeto = nombreObjeto;
            _tipo = tipo;
        }

        public ListaEmpleadoRol() { }
    }

    public class TablaModuloEtapa
    {

        private string _IdObjeto;

        public string IdObjeto
        {
            get { return _IdObjeto; }
            set { _IdObjeto = value; }
        }

        private string _NombreObjeto;

        public string NombreObjeto
        {
            get { return _NombreObjeto; }
            set { _NombreObjeto = value; }
        }

        private TipoPermiso _tipo;

        /// <summary>
        /// ModuloSistema = 1, EtapaProceso = 2
        /// </summary>
        public TipoPermiso tipo
        {
            get { return _tipo; }
            set { _tipo = value; }
        }

        private bool? _Lectura;

        public bool? Lectura
        {
            get { return _Lectura; }
            set { _Lectura = value; }
        }

        private bool? _Escritura;

        public bool? Escritura
        {
            get { return _Escritura; }
            set { _Escritura = value; }
        }

        private bool? _Eliminar;

        public bool? Eliminar
        {
            get { return _Eliminar; }
            set { _Eliminar = value; }
        }

        private List<TablaModuloEtapa> _ListaObjetos;

        public List<TablaModuloEtapa> ListaObjetos
        {
            get { return _ListaObjetos; }
            set { _ListaObjetos = value; }
        }


        public TablaModuloEtapa() { }
        public TablaModuloEtapa(string IdObjeto, TipoDestinatarioPermiso tipoAcceso, TipoPermiso tipoPermiso, string IdTipoLote)
        {
            _tipo = tipoPermiso;
            obtenerObjetos(IdTipoLote);
            obtenerPermisosObjeto(IdObjeto, tipoAcceso);
        }
            
        private void obtenerObjetos(string IdTipoLote)
        {
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            switch (tipo)
            {
                case TipoPermiso.ModuloSistema:
                    _ListaObjetos = db.Database.SqlQuery<TablaModuloEtapa>("SELECT IdModuloSistema AS IdObjeto, NombreModulo AS NombreObjeto, tipo = 1  FROM ModuloSistema", new System.Data.SqlClient.SqlParameter("", "")).ToList();
                    break;
                case TipoPermiso.EtapaProceso:
                    if (!string.IsNullOrEmpty(IdTipoLote))
                        _ListaObjetos = db.Database.SqlQuery<TablaModuloEtapa>("SELECT IdEtapaProceso AS IdObjeto, Etapa AS NombreObjeto, tipo = 2 FROM EtapaProceso WHERE Elminada=0 and IdTipoLote ='" + IdTipoLote + "' order by Indice", new System.Data.SqlClient.SqlParameter("", "")).ToList();
                    else
                    _ListaObjetos = db.Database.SqlQuery<TablaModuloEtapa>("SELECT IdEtapaProceso AS IdObjeto, Etapa AS NombreObjeto, tipo = 2 FROM EtapaProceso where Elminada=0 order by Indice", new System.Data.SqlClient.SqlParameter("", "")).ToList();

                    break;
            }
            db.Dispose();
        }

        private void obtenerPermisosObjeto(string IdObjeto, TipoDestinatarioPermiso tipoAcceso)
        {
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            PermisoModulo pm;
            PermisoEtapa pe;
            short tipoAccesoDb = (short)tipoAcceso;
            foreach (TablaModuloEtapa item in _ListaObjetos)
            {
                switch (item.tipo)
                {
                    case TipoPermiso.ModuloSistema:
                        pm = (from o in db.PermisoModulo where (o.IdEmpleado == IdObjeto || o.IdRol == IdObjeto) && o.TipoAcceso == tipoAccesoDb && o.IdModuloSistema == item.IdObjeto select o).FirstOrDefault();
                        if (pm != null)
                        {
                            item.Lectura = pm.Lectura;
                            item.Escritura = pm.Escritura;
                            item.Eliminar = pm.Eliminacion;
                        }
                        break;
                    case TipoPermiso.EtapaProceso:
                        pe = (from o in db.PermisoEtapa where (o.IdEmpleado == IdObjeto || o.IdRol == IdObjeto) && o.TipoAcceso == tipoAccesoDb && o.IdEtapaProceso == item.IdObjeto select o).FirstOrDefault();
                        if (pe != null)
                        {
                            item.Lectura = pe.Lectura;
                            item.Escritura = pe.Escritura;
                            item.Eliminar = pe.Eliminacion;
                        }
                        break;
                }
            }
        }
    }
}
