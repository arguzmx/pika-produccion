using Angle.Models;
using ControlUtil.log;
using ControlViewModel.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Angle.Helpers
{

    [AttributeUsageAttribute(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
    public class Autorizador: AuthorizeAttribute
    {
        public Autorizador() {
            Error = TipoError.ninguno;
            IsAjax = false;
        }

        
        private enum TipoError {
            ninguno =0, sin_sesion=1, sin_permiso=2, sin_perfil=3, sin_proyecto=4
        }


        public bool IsAjax { get; set; }

        public string Id { get; set; }

        public char P { get; set; }

        private TipoError Error;

        //Called when access is denied
        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {

            switch (Error) {
                case TipoError.sin_perfil:
                case TipoError.sin_sesion:
                    filterContext.Result = new RedirectToRouteResult(
                      new RouteValueDictionary(new { controller = "login", action = "Index" })
                    );
                    break;
            }


            if (IsAjax)
            {
                if (Error == TipoError.sin_proyecto)
                {
                    filterContext.Result = new HttpStatusCodeResult(401, "No tiene un proyecto seleccionado");
                }
                else {
                    filterContext.Result = new HttpStatusCodeResult(401, "Sin permiso");
                }
                
            }
            else {
                if (Error == TipoError.sin_proyecto)
                {
                    filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(
                        new { controller = "error", action = "noproject", area = "" }
                        ));
                }
                else
                {
                    filterContext.Result = new RedirectToRouteResult(
                  new RouteValueDictionary(
                      new { controller = "error", action = "unauth", area = "" }
                      ));
                }
              
            }
            


        }

        //Core authentication, called before each action
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            CookieData cookie = null;
            
            try
            {
                cookie = CookieManager.readUserCookie(httpContext.Request.Cookies[CookieManager.USRCOOKIENAME].Value, false);
                
                Error = TipoError.sin_sesion;
            }
            catch (Exception)
            {

                return false;
            }

            var b = false;
            if (cookie != null) {

                if (httpContext.Request.Cookies[CookieManager.PROYECTOCOOKIE] == null) {
                    Error = TipoError.sin_proyecto;
                }

                string IdProyecto = httpContext.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;

                if (UserCache.GetUser(cookie.IdEmpleado)==null) {
                    ModeloLogin helper = new ModeloLogin();
                    RespuestaLogin resultado = helper.BuscaEmpleadoLogin(cookie.IdEmpleado);
                    if (resultado.Resultado == ControlDefiniciones.enums.ResultadoLogin.resultado_ok)
                    {
                        UserCache.ClearUserAll(resultado.UsuarioId);
                        UserCache.SetUser(resultado.UsuarioId, resultado);
                        
                    }
                    else {
                        Error = TipoError.sin_perfil;
                        return false;
                    }
                }

                if (UserCache.GetUser(cookie.IdEmpleado).IsAdmin)
                {
                    b = true;
                }
                else {
                    switch (P)
                    {
                        case PermisosAcceso.Read:
                            b = UserCache.GetUser(cookie.IdEmpleado).Permisos
                                .Where(x => x.IdModuloSistema == this.Id && x.IdProyecto==IdProyecto && x.Lectura == true).Count() > 0
                                ? true : false;
                            break;

                        case PermisosAcceso.Write:
                            b = UserCache.GetUser(cookie.IdEmpleado).Permisos
                                .Where(x => x.IdModuloSistema == this.Id && x.IdProyecto == IdProyecto && x.Escritura == true).Count() > 0
                                ? true : false;
                            break;

                        case PermisosAcceso.Delete:
                            b = UserCache.GetUser(cookie.IdEmpleado).Permisos
                                .Where(x => x.IdModuloSistema == this.Id && x.IdProyecto == IdProyecto && x.Eliminacion == true).Count() > 0
                                ? true : false;
                            break;

                        case PermisosAcceso.Admin:
                            b = UserCache.GetUser(cookie.IdEmpleado).Permisos
                                .Where(x => x.IdModuloSistema == this.Id && x.IdProyecto == IdProyecto && x.Administrar == true).Count() > 0
                                ? true : false;
                            break;
                    }

                }

   
            }


            if (!b) {
                Error = TipoError.sin_permiso;
            }
            
         
            return b;
        }

    }
}