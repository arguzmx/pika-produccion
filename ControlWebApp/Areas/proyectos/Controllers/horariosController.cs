using Angle.Helpers;
using Angle.Models;
using ControlUtil.log;
using ControlViewModel.Comunes;
using ControlViewModel.Login;
using ControlViewModel.Proyectos.Horarios;
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.proyectos.Controllers
{
    public class horariosController : Controller
    {
        public horariosController()
        {
        }

        [Autorizador(Id = "ADMIN-HORARIOS", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddHorario(EditorHorario data)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                FileLog.Log("adding h");
                httpStatusCodeResult = base.Json((new HorariosVM()).AddHorario(data));
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(exception.ToString());
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-HORARIOS", P = 'D', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteHorario(int[] Ids)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                HorariosVM horariosVM = new HorariosVM();
                httpStatusCodeResult = base.Json(horariosVM.DeleteHorario(Ids));
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(exception.ToString());
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-HORARIOS", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetHorarioById(int Id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                FileLog.Log("adding h");
                httpStatusCodeResult = base.Json((new HorariosVM()).GetHorarioById(Id));
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(exception.ToString());
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-HORARIOS", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResults(int page, int pagesize, string SortColumn, string SortDirection, string[] Columnas)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                HorariosVM horariosVM = new HorariosVM();
                SortColumn = SortColumn ?? "Nombre";
                SortDirection = SortDirection ?? "Asc";
                PaginaResultados<HorarioTableRow> horarios = horariosVM.GetHorarios(page - 1, pagesize, SortColumn, SortDirection);
                horarios.Columnas = Columnas.ToList<string>();
                horarios.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_HorariosViewer", horarios);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        private PermisosAcceso GetPermisos()
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            PermisosAcceso permisosAcceso = null;
            permisosAcceso = (!cookieDatum.SysAdmin ? (
                from x in UserCache.GetUser(cookieDatum.IdEmpleado).Permisos
                where (x.IdModuloSistema != "ADMIN-HORARIOS" ? false : x.IdProyecto == value)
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

        [Autorizador(Id = "ADMIN-HORARIOS", P = 'R')]
        public ActionResult Index()
        {
            ((dynamic)base.ViewBag).PageSize = SystemCache.GetConfigValue("BASE-PAGE-SIZE");
            ((dynamic)base.ViewBag).P = this.GetPermisos();
            return base.View();
        }

        [Autorizador(Id = "ADMIN-HORARIOS", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateHorario(EditorHorario data)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                FileLog.Log("adding h");
                HorariosVM horariosVM = new HorariosVM();
                httpStatusCodeResult = base.Json(horariosVM.UpdateHorario(data, data.IdHorarioLaboral));
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(exception.ToString());
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }
    }
}