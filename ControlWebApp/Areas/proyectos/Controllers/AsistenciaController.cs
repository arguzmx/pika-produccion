using Angle.Helpers;
using Angle.Models;
using ControlDefiniciones.Constantes;
using ControlUtil.log;
using ControlViewModel.Comunes;
using ControlViewModel.Login;
using ControlViewModel.Proyectos.Asistencia;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.proyectos.Controllers
{
    public class AsistenciaController : Controller
    {
        public AsistenciaController()
        {
        }

        private PermisosAcceso GetPermisos()
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            PermisosAcceso permisosAcceso = null;
            permisosAcceso = (!cookieDatum.SysAdmin ? (
                from x in UserCache.GetUser(cookieDatum.IdEmpleado).Permisos
                where (x.IdModuloSistema != "ADMIN-ROLES" ? false : x.IdProyecto == value)
                select x).First<PermisosAcceso>() : new PermisosAcceso()
                {
                    Administrar = true,
                    Eliminacion = true,
                    Escritura = true,
                    Lectura = true,
                    IdProyecto = "*",
                    IdModuloSistema = "*"
                });
            return permisosAcceso;
        }

        [Autorizador(Id = "OPERACION-ASISTENCIA", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetReport(string IdProyecto, int IdHorario, DateTime Fi, DateTime Ff, string IdEmpleado, bool NoLaborables)
        {
            VMReporteAsistencia vMReporteAsistencium = new VMReporteAsistencia(Fi, Ff, IdProyecto, IdHorario, IdEmpleado)
            {
                NoLaborables = NoLaborables
            };
            vMReporteAsistencium.CreaReporte();
            return this.PartialView("_ReporteAsistencia", vMReporteAsistencium);
        }

        [Autorizador(Id = "OPERACION-ASISTENCIA", P = 'R', IsAjax = true)]
        [HttpGet]
        public ActionResult GetReportExport(string IdProyecto, int IdHorario, DateTime Fi, DateTime Ff, string IdEmpleado, bool NoLaborables)
        {
            VMReporteAsistencia vMReporteAsistencium = new VMReporteAsistencia(Fi, Ff, IdProyecto, IdHorario, IdEmpleado)
            {
                NoLaborables = NoLaborables
            };
            byte[] numArray = vMReporteAsistencium.CrearReporteExcel();
            string str = string.Concat(vMReporteAsistencium.NombreReporte, ".xlsx");
            return this.File(numArray, "application/octet-stream", str);
        }

        [Autorizador(Id = "OPERACION-ASISTENCIA", P = 'R')]
        public ActionResult Index()
        {
            VMAsistencia vMAsistencium = new VMAsistencia();
            string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            List<HorarioLaboral> horariosProyecto = vMAsistencium.GetHorariosProyecto(value);
            ((dynamic)base.ViewBag).IdProyecto = value;
            ((dynamic)base.ViewBag).PageSize = SystemCache.GetConfigValue("BASE-PAGE-SIZE");
            ((dynamic)base.ViewBag).P = this.GetPermisos();
            ((dynamic)base.ViewBag).Horarios = horariosProyecto;
            ((dynamic)base.ViewBag).Empleados = new List<ParIdTexto>();
            if (horariosProyecto.Count > 0)
            {
                ((dynamic)base.ViewBag).Empleados = vMAsistencium.GetEmpleadosHorarioProyecto(value, horariosProyecto[0].IdHorarioLaboral);
            }
            return base.View();
        }

        [Autorizador(Id = "OPERACION-ASISTENCIA", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Justificar(string IdProyecto, int IdHorario, string IdUsuario, string Fecha, string Motivo)
        {
            ActionResult httpStatusCodeResult;
            VMAsistencia vMAsistencium = new VMAsistencia();
            try
            {
                CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
                bool flag = vMAsistencium.Justificar(IdProyecto, IdHorario, IdUsuario, Fecha, Motivo, cookieDatum.IdEmpleado);
                httpStatusCodeResult = base.Json(flag);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }
    }
}