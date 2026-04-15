using ControlDefiniciones.enums;
using ControlUtil.log;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Login
{
    public class ModeloLogin
    {
        public ModeloLogin() { }

        #region props
        private string _IdProyecto;

        public string IdProyecto
        {
            get { return _IdProyecto; }
            set { _IdProyecto = value; }
        }

        private Proyecto _ProyectoLogin;

        public Proyecto ProyectoLogin
        {
            get { return _ProyectoLogin; }
            set { _ProyectoLogin = value; }
        }

        private string _IdEmpleado;

        public string IdEmpleado
        {
            get { return _IdEmpleado; }
            set { _IdEmpleado = value; }
        }
        private Empleado _EmpleadoLogin;

        public Empleado EmpleadoLogin
        {
            get { return _EmpleadoLogin; }
            set { _EmpleadoLogin = value; }
        }

        public Empleado EmpleadoById(string Id) {
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            return db.Empleado.Where(x => x.IdEmpleado == Id).First();
        }

        public ResultadoLogin BuscaEmpleadoAPI(string IdUnico, string pass)
        {
            ResultadoLogin resultado = ResultadoLogin.ninguno;

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                _EmpleadoLogin = db.Empleado.Where(x => x.IdUnico.ToLower() == IdUnico.ToLower() || 
                x.Email.ToLower() == IdUnico.ToLower()).Take(1).SingleOrDefault();

                if (_EmpleadoLogin != null)
                {
                    if (pass == ControlUtil.Secutity.RijndaelAlgorithm.Decrypt(_EmpleadoLogin.Contrasena))
                    {
                        if (_EmpleadoLogin.AdministradorSistema)
                        {
                            resultado = ResultadoLogin.resultado_ok;
                        }
                        else
                        {
                            List<RolEmpleado> listaRe = db.RolEmpleado.Where(x => x.IdEmpleado == _EmpleadoLogin.IdEmpleado).ToList();
                            ControlUtil.log.FileLog.Log($"ID{IdProyecto}");

                            if (listaRe.Count > 0)
                            {
                                if (string.IsNullOrEmpty(IdProyecto))
                                {
                                    ControlUtil.log.FileLog.Log("Empleado en proyecto: ");
                                    resultado = ResultadoLogin.resultado_ok;

                                }
                                else {
                                    RolEmpleado re = listaRe.Find(x => x.IdProyecto == IdProyecto);
                                    if (re != null)
                                    {
                                        ControlUtil.log.FileLog.Log("Empleado en proyecto: " + re.IdRolEmpleado);
                                        resultado = ResultadoLogin.resultado_ok;
                                    }
                                    else
                                    {
                                        ControlUtil.log.FileLog.Log("noProyecto");
                                        resultado = ResultadoLogin.error_proyecto;
                                    }
                                }
                               
                            }
                            else
                            {
                                ControlUtil.log.FileLog.Log("Sin proyectos");
                                resultado = ResultadoLogin.sin_proyecto;
                            }
                        }
                    }
                    else
                    {
                        resultado = ResultadoLogin.datos_incorrectos;
                    }
                }
                else
                {
                    resultado = ResultadoLogin.datos_incorrectos;
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error BuscaEmpleado: " + ex.ToString());
                throw;
            }
            return resultado;
        }

        public List<PermisosAcceso> GetPermisosModulosAdmin()
        {
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            string sqls = $@"
                        select distinct '*' as IdProyecto,m.IdModuloSistema, cast(1 as  bit) as Administrar, cast(1 as  bit)  as Eliminacion, cast(1 as  bit)  as Escritura, cast(1 as  bit)  as Lectura  
                         from ModuloSistema m
						 where m.Activo =1 
                        ";
            return db.Database.SqlQuery<PermisosAcceso>(sqls, new SqlParameter("", "")).ToList();
        }

        public List<PermisosAcceso> GetPermisosModulosUsuario(string IdUsuario) {
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            string sqls = $@"
               select distinct m.IdModuloSistema, p.Administrar, p.Eliminacion, p.Escritura, p.Lectura , re.IdProyecto 
                         from RolEmpleado re 
                         inner join Rol r on re.IdRol = r.IdRol
                         inner join PermisoModulo p on re.IdRol = p.IdRol
                         inner join ModuloSistema m on p.IdModuloSistema = m.IdModuloSistema
                         where re.IdEmpleado='{IdUsuario}' and m.Activo =1 
						 and IdProyecto is not null
                        ";


  
            return db.Database.SqlQuery<PermisosAcceso>(sqls, new SqlParameter("", "")).ToList();
        }


        public RespuestaLogin BuscaEmpleadoLogin(string IdUnico)
        {

            RespuestaLogin respuesta = new RespuestaLogin();

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                _EmpleadoLogin = db.Empleado.Where(x => x.IdUnico == IdUnico).FirstOrDefault();
                if (_EmpleadoLogin != null)
                {
                    respuesta.UsuarioId = _EmpleadoLogin.IdEmpleado;
                    respuesta.IdUnico = _EmpleadoLogin.IdUnico;
                    respuesta.Nombre = (_EmpleadoLogin.Nombre ?? "") + " " + (_EmpleadoLogin.Apellidos ?? "");
                    respuesta.Nombre = respuesta.Nombre.TrimStart().TrimEnd();

                    if (_EmpleadoLogin.AdministradorSistema)
                    {
                        respuesta.Resultado = ResultadoLogin.resultado_ok;
                        respuesta.IsAdmin = true;
                        respuesta.Permisos = this.GetPermisosModulosAdmin();
                    }
                    else
                    {

                        respuesta.Resultado = ResultadoLogin.resultado_ok;
                        respuesta.Permisos = this.GetPermisosModulosUsuario(respuesta.UsuarioId);
                    }

                    
                }
                else
                {
                    respuesta.Resultado = ResultadoLogin.datos_incorrectos;
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error BuscaEmpleado: " + ex.ToString());
                throw;
            }
            return respuesta;
        }



        public RespuestaLogin BuscaEmpleadoLogin( string IdUnico, string pass) {

            RespuestaLogin respuesta = new RespuestaLogin();

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                _EmpleadoLogin = db.Empleado.Where(x=>x.IdUnico == IdUnico).FirstOrDefault();
                if (_EmpleadoLogin != null)
                {
                    respuesta.UsuarioId = _EmpleadoLogin.IdEmpleado;
                    respuesta.IdUnico = _EmpleadoLogin.IdUnico;
                    respuesta.Nombre = (_EmpleadoLogin.Nombre ?? "") + " " + (_EmpleadoLogin.Apellidos ?? "");
                    respuesta.Nombre = respuesta.Nombre.TrimStart().TrimEnd();

                    if (pass == ControlUtil.Secutity.RijndaelAlgorithm.Decrypt(_EmpleadoLogin.Contrasena))
                    {
                        if (_EmpleadoLogin.AdministradorSistema)
                        {
                            respuesta.Resultado = ResultadoLogin.resultado_ok;
                            respuesta.IsAdmin = true;
                            respuesta.Permisos = this.GetPermisosModulosAdmin();
                        }
                        else
                        {

                            respuesta.Resultado = ResultadoLogin.resultado_ok;
                            respuesta.Permisos = this.GetPermisosModulosUsuario(respuesta.UsuarioId);
                        }

                        
                    }
                    else
                    {
                        respuesta.Resultado = ResultadoLogin.datos_incorrectos;
                    }
                }
                else
                {
                    respuesta.Resultado = ResultadoLogin.datos_incorrectos;
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error BuscaEmpleado: " + ex.ToString());
                throw;
            }
            return respuesta;
        }

        public string BuscaEmpleado(string IdUnico, string pass)
        {
            ResultadoLogin resultado = ResultadoLogin.ninguno;
            string id = "";

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                _EmpleadoLogin = db.Empleado.Where(x => x.IdUnico == IdUnico).FirstOrDefault();
                if (_EmpleadoLogin != null)
                {
                    if (pass == ControlUtil.Secutity.RijndaelAlgorithm.Decrypt(_EmpleadoLogin.Contrasena))
                    {
                        if (_EmpleadoLogin.AdministradorSistema)
                        {
                            resultado = ResultadoLogin.resultado_ok;
                            id = _EmpleadoLogin.IdEmpleado;
                        }
                        else
                        {
                            List<RolEmpleado> listaRe = db.RolEmpleado.Where(x => x.IdEmpleado == _EmpleadoLogin.IdEmpleado).ToList();
                            if (listaRe.Count > 0)
                            {
                                resultado = ResultadoLogin.resultado_ok;
                                id = _EmpleadoLogin.IdEmpleado;
                            }
                            else
                            {
           
                                resultado = ResultadoLogin.sin_proyecto;
                            }
                        }

                    }
                    else
                    {
                        resultado = ResultadoLogin.datos_incorrectos;
                    }
                }
                else
                {
                    resultado = ResultadoLogin.datos_incorrectos;
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error BuscaEmpleado: " + ex.ToString());
                throw;
            }

            return id;
        }


        public string NombreCompletoEmpleado() {
            string resp = "";
            if (this._EmpleadoLogin != null) {
                if (!string.IsNullOrEmpty(_EmpleadoLogin.Nombre)) {
                    resp += _EmpleadoLogin.Nombre;
                }

                if (!string.IsNullOrEmpty(_EmpleadoLogin.Apellidos))
                {
                    resp += " " + _EmpleadoLogin.Apellidos;
                }

            }

            return resp.TrimStart().TrimEnd();
        }

        public string GetAvatar(string Id) {
            
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            Empleado e = db.Empleado.Where(x => x.IdEmpleado == Id).First();

            if (!string.IsNullOrEmpty(e.Foto)) {
                return e.Foto;
            }

            return "";
        }

        public string CambiarContrasena(string Id, string a, string n) {
            string resp = "";
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            Empleado e = db.Empleado.Where(x => x.IdEmpleado == Id).First();

            if (ControlUtil.Secutity.RijndaelAlgorithm.Decrypt(e.Contrasena) != a) {
                return "La contraseña actual no es correcta";
            }

            e.Contrasena = ControlUtil.Secutity.RijndaelAlgorithm.Encrypt(n);
            db.SaveChanges();


            return resp;
        }

        #endregion
    }
}
