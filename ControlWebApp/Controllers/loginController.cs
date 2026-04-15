using Angle.Helpers;
using Angle.Models;
using ControlDefiniciones.enums;
using ControlViewModel.Login;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.Mvc;

namespace Angle.Controllers
{
    public class loginController : Controller
    {
        public loginController()
        {
        }

        public ActionResult Index()
        {
            List<Proyecto> list = (
                from x in (new ARGUZCTLEntities()).Proyecto
                where (int)x.Status == 0
                select x).ToList<Proyecto>();
            base.ViewData["listaProyectos"] = new SelectList(list, "IdProyecto", "Nombre");
            return base.View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string idempleado, string contrasena)
        {
            ActionResult action;
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            RespuestaLogin respuestaLogin = null;
            ModeloLogin modeloLogin = new ModeloLogin();
            if (base.ModelState.IsValid)
            {
                respuestaLogin = modeloLogin.BuscaEmpleadoLogin(idempleado, contrasena);
            }
            ResultadoLogin resultado = respuestaLogin.Resultado;
            switch (resultado)
            {
                case ResultadoLogin.ninguno:
                    {
                        base.ModelState.AddModelError("", "Inserte usuario y contraseña");
                        ((dynamic)base.ViewBag).LoginError = "Inserte usuario y contraseña";
                        break;
                    }
                case ResultadoLogin.no_existe:
                    {
                        base.ModelState.AddModelError("", "Usuario o contraseña incorrectos");
                        ((dynamic)base.ViewBag).LoginError = "Usuario o contraseña incorrectos";
                        break;
                    }
                case ResultadoLogin.resultado_ok:
                    {
                        UserCache.ClearUserAll(respuestaLogin.UsuarioId);
                        if ((respuestaLogin.IsAdmin ? true : respuestaLogin.Permisos.Count != 0))
                        {
                            UserCache.SetUser(respuestaLogin.UsuarioId, respuestaLogin);
                            HttpCookie httpCookie = CookieManager.createUserCookie(new CookieData()
                            {
                                Email = modeloLogin.EmpleadoLogin.Email,
                                IdEmpleado = modeloLogin.EmpleadoLogin.IdEmpleado,
                                Nombre = string.Concat(modeloLogin.EmpleadoLogin.Nombre, " ", modeloLogin.EmpleadoLogin.Apellidos),
                                SysAdmin = respuestaLogin.IsAdmin
                            });
                            base.Response.Cookies.Add(httpCookie);
                            string value = "-";
                            if (base.Request.Cookies[CookieManager.PROYECTOCOOKIE] != null)
                            {
                                value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
                            }
                            else if (MenuManager.getListaProyectos(modeloLogin.EmpleadoLogin.IdEmpleado).ToList<Proyecto>().Count<Proyecto>() <= 0)
                            {
                                base.Response.Cookies.Add(new HttpCookie(CookieManager.PROYECTOCOOKIE, "0"));
                            }
                            else
                            {
                                base.Response.Cookies.Add(new HttpCookie(CookieManager.PROYECTOCOOKIE, MenuManager.getListaProyectos(modeloLogin.EmpleadoLogin.IdEmpleado).FirstOrDefault<Proyecto>().IdProyecto));
                                value = MenuManager.getListaProyectos(modeloLogin.EmpleadoLogin.IdEmpleado).FirstOrDefault<Proyecto>().IdProyecto;
                            }
                            if ((
                                from x in respuestaLogin.Permisos
                                where (x.IdModuloSistema != "OPERACION-DASHBOARD" ? false : x.IdProyecto == value)
                                select x).Count<PermisosAcceso>() <= 0)
                            {
                                action = base.RedirectToAction("Index", "Home", new { area = "" });
                                return action;
                            }
                            else
                            {
                                action = base.RedirectToAction("Index", "dashboard", new { area = "home" });
                                return action;
                            }
                        }
                        else
                        {
                            base.ModelState.AddModelError("", "El usuario no tiene módulos asignados");
                            ((dynamic)base.ViewBag).LoginError = "El usuario no tiene módulos asignados";
                            break;
                        }
                    }
                case ResultadoLogin.no_existe | ResultadoLogin.resultado_ok:
                    {
                        break;
                    }
                case ResultadoLogin.datos_incorrectos:
                    {
                        base.ModelState.AddModelError("", "Usuario o contraseña incorrectos");
                        ((dynamic)base.ViewBag).LoginError = "Usuario o contraseña incorrectos";
                        break;
                    }
                default:
                    {
                        if (resultado == ResultadoLogin.sin_proyecto)
                        {
                            base.ModelState.AddModelError("", "El usuario no está registrado en un proyecto");
                            ((dynamic)base.ViewBag).LoginError = "El usuario no está registrado en un proyecto";
                            break;
                        }
                        else if (resultado == ResultadoLogin.error_proyecto)
                        {
                            base.ModelState.AddModelError("", "El usuario no está registrado en este proyecto");
                            ((dynamic)base.ViewBag).LoginError = "El usuario no está registrado en un proyecto";
                            break;
                        }
                        else
                        {
                            goto case ResultadoLogin.no_existe | ResultadoLogin.resultado_ok;
                        }
                    }
            }
            base.ViewData["rfcEmpleado"] = idempleado;
            aRGUZCTLEntity.Dispose();
            action = base.View("Index");
            return action;
        }

        public ActionResult Logout()
        {
            base.Request.Cookies.Clear();
            ActionResult action = base.RedirectToAction("Index", "Login", new { area = "" });
            return action;
        }
    }
}