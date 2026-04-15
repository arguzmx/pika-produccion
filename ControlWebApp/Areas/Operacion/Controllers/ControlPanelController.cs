using Angle.Helpers;
using Angle.Models;
using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.Comunes;
using ControlViewModel.Login;
using ControlViewModel.Lotes;
using ControlViewModel.Operacion.ControlPanel;
using DBModelSQL.DataModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.Operacion.Controllers
{
    public class ControlPanelController : Controller
    {
        public ControlPanelController()
        {
        }

        [Autorizador(Id = "OPERACION-PROCESO", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AsignarCaja(int IdCaja, string IdEmpleado, string IdEtapaProceso, bool Reasignar)
        {
            ActionResult httpStatusCodeResult;
            if (IdCaja == 0)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, "Debe proporcionar un código de caja");
            }
            else if (IdEmpleado != "")
            {
                ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
                if (Reasignar)
                {
                    ControlPanelVM controlPanelVM = new ControlPanelVM();
                    httpStatusCodeResult = base.Json(controlPanelVM.ReasignarTareaAbierta(IdCaja, IdEmpleado, IdEtapaProceso));
                }
                else
                {
                    Caja caja = (
                        from o in aRGUZCTLEntity.Caja
                        where o.IdCaja == IdCaja
                        select o).First<Caja>();
                    EtapaProceso etapaProceso = ProcesoDigitalizacion.obtieneEtapas().Find((EtapaProceso x) => x.IdEtapaProceso == IdEtapaProceso);
                    ((dynamic)base.ViewBag).etapa = etapaProceso;
                    EstadoAsignacion estadoAsignacion = EjecutorEtapas.AsignarCaja(IdCaja, caja.CodigoInterno, IdEmpleado, IdEtapaProceso, true);
                    EstadoAsignacion estadoAsignacion1 = estadoAsignacion;
                    if (estadoAsignacion1 == EstadoAsignacion.asignada)
                    {
                        httpStatusCodeResult = new HttpStatusCodeResult(200, "Asignación satisfactoria");
                    }
                    else
                    {
                        if (estadoAsignacion1 != EstadoAsignacion.en_uso)
                        {
                            switch (estadoAsignacion1)
                            {
                                case EstadoAsignacion.sin_empleado:
                                    {
                                        httpStatusCodeResult = new HttpStatusCodeResult(500, "Debe proporcionar un código de empleado");
                                        return httpStatusCodeResult;
                                    }
                                case EstadoAsignacion.caja_invalida:
                                    {
                                        httpStatusCodeResult = new HttpStatusCodeResult(500, "El código de caja no es válido");
                                        return httpStatusCodeResult;
                                    }
                                case EstadoAsignacion.empleado_actividad_actual:
                                    {
                                        httpStatusCodeResult = new HttpStatusCodeResult(500, "El empleado aún tiene una caja en proceso");
                                        return httpStatusCodeResult;
                                    }
                                case EstadoAsignacion.empelado_inexistente:
                                    {
                                        httpStatusCodeResult = new HttpStatusCodeResult(500, "El empleado no existe");
                                        return httpStatusCodeResult;
                                    }
                            }
                        }
                        httpStatusCodeResult = new HttpStatusCodeResult(500, "Datos incorrectos");
                    }
                }
            }
            else
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, "Debe proporcionar un código de empleado");
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-PROCESO", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AsignarEtapa(int[] IdCaja, string IdEtapaProceso)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = (!EjecutorEtapas.AsignarEtapa(IdEtapaProceso, IdCaja) ? new HttpStatusCodeResult(HttpStatusCode.BadRequest, "La etapa selecciionada no es válida") : new HttpStatusCodeResult(HttpStatusCode.OK));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-PROCESO", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult FinalizarCaja(int IdCaja, string IdEmpleado, string IdEtapaProceso)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                if (IdCaja <= 0)
                {
                    httpStatusCodeResult = new HttpStatusCodeResult(500, "Debe proporcionar un código de caja");
                }
                else if (IdEmpleado != "")
                {
                    EstadoFinalizacion estadoFinalizacion = EjecutorEtapas.FinalizarCaja((long)IdCaja, "", IdEmpleado, "", IdEtapaProceso, true);
                    EstadoFinalizacion estadoFinalizacion1 = estadoFinalizacion;
                    if (estadoFinalizacion1 == EstadoFinalizacion.finalizado)
                    {
                        httpStatusCodeResult = new HttpStatusCodeResult(200, "Finalizada");
                    }
                    else
                    {
                        switch (estadoFinalizacion1)
                        {
                            case EstadoFinalizacion.caja_invalida:
                                {
                                    httpStatusCodeResult = new HttpStatusCodeResult(500, "Debe proporcionar un código de empleado");
                                    break;
                                }
           
                            case EstadoFinalizacion.empelado_inexistente:
                                {
                                    httpStatusCodeResult = new HttpStatusCodeResult(500, "El empleado no existe");
                                    break;
                                }
                            case EstadoFinalizacion.caja_novalida_empleado:
                                {
                                    httpStatusCodeResult = new HttpStatusCodeResult(500, "La caja no pertenece al empleado");
                                    break;
                                }
                            default:
                                httpStatusCodeResult = new HttpStatusCodeResult(500, "Datos incorrectos");
                                break;
                        }
                    }
                }
                else
                {
                    httpStatusCodeResult = new HttpStatusCodeResult(500, "Debe proporcionar un ID de empleado");
                }
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-PROCESO", P = 'R', IsAjax = true)]
        [HttpGet]
        public ActionResult GetEmpleado(string term)
        {
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            Select2Model select2Model = new Select2Model();
            string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            string str = string.Concat(new string[] { "\r\n            select e.*  from Empleado e\r\n            inner join RolEmpleado re on e.IdEmpleado =  re.IdEmpleado\r\n            where re.IdProyecto='", value, "'\r\n            and PATINDEX('%", term, "%', e.Nombre + e.Apellidos + e.IdUnico)>0\r\n            " });
            List<Empleado> list = aRGUZCTLEntity.Database.SqlQuery<Empleado>(str, new object[] { new SqlParameter("", "") }).ToList<Empleado>();
            select2Model.results = (
                from x in list
                select new Select2Item()
                {
                    id = x.IdEmpleado,
                    text = string.Concat(x.Nombre, " ", x.Apellidos)
                }).ToList<Select2Item>();
            return base.Json(select2Model, JsonRequestBehavior.AllowGet);
        }

        [Autorizador(Id = "OPERACION-PROCESO", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResultsTAsks(string IdProyecto, int Status, string Buscar, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "")
        {
            ActionResult httpStatusCodeResult;
            try
            {
                FileLog.Log("GetPageResultsTAsks");
                StringDictionary stringDictionaries = new StringDictionary();
                foreach (string form in base.Request.Form)
                {
                    if (form.StartsWith("Params["))
                    {
                        stringDictionaries.Add(form.Replace("Params[", "").Replace("]", ""), base.Request.Form[form]);
                    }
                }
                ControlPanelVM controlPanelVM = new ControlPanelVM();
                PaginaResultados<TaskTableRow> paginaResultadosTareas = null;
                if (Status != 0)
                {
                    FileLog.Log("No Pendientes");
                    paginaResultadosTareas = controlPanelVM.GetPaginaResultadosTareas(IdProyecto, Buscar, stringDictionaries, page, pagesize, SortColumn, SortDirection);
                }
                else
                {
                    FileLog.Log("Pendientes");
                    paginaResultadosTareas = controlPanelVM.GetPaginaResultadosTareasPendientes(IdProyecto, Buscar, stringDictionaries, page, pagesize, SortColumn, SortDirection);
                }
                ((dynamic)base.ViewBag).Status = Status;
                paginaResultadosTareas.Columnas = Columnas.ToList<string>();
                paginaResultadosTareas.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_CpanelTaskList", paginaResultadosTareas);
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(exception.ToString() ?? "");
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-PROCESO", P = 'R')]
        public ActionResult Index()
        {
            string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            PermisosAcceso permisosAcceso = null;
            permisosAcceso = (!cookieDatum.SysAdmin ? (
                from x in UserCache.GetUser(cookieDatum.IdEmpleado).Permisos
                where (x.IdModuloSistema != "OPERACION-PROCESO" ? false : x.IdProyecto == value)
                select x).First<PermisosAcceso>() : new PermisosAcceso()
                {
                    Administrar = true,
                    Eliminacion = true,
                    Escritura = true,
                    Lectura = true,
                    IdProyecto = "*",
                    IdModuloSistema = "*"
                });
            ControlPanelVM controlPanelVM = new ControlPanelVM();
            List<ListaEtapasTarea> etapas = controlPanelVM.GetEtapas(base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
            List<ListaEtapasTarea> listaEtapasTareas = new List<ListaEtapasTarea>();
            List<ListaLotesTarea> lotes = controlPanelVM.GetLotes(base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
            foreach (ListaEtapasTarea etapa in etapas)
            {
                if ((
                    from x in listaEtapasTareas
                    where x.IdTipoLote == etapa.IdTipoLote
                    select x).Count<ListaEtapasTarea>() == 0)
                {
                    listaEtapasTareas.Add(new ListaEtapasTarea()
                    {
                        IdEtapaProceso = "",
                        Etapa = "",
                        IdTipoLote = etapa.IdTipoLote,
                        Tipo = etapa.Tipo
                    });
                }
            }
            ((dynamic)base.ViewBag).P = permisosAcceso;
            ((dynamic)base.ViewBag).IdProyecto = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            ((dynamic)base.ViewBag).PageSize = SystemCache.GetConfigValue("BASE-PAGE-SIZE");
            ((dynamic)base.ViewBag).Etapas = etapas;
            ((dynamic)base.ViewBag).EtapasPadre = listaEtapasTareas;
            ((dynamic)base.ViewBag).Lotes = lotes;
            return base.View();
        }
    }
}