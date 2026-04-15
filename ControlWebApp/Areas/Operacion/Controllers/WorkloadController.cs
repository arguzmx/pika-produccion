using Angle.Models;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.Operacion.Controllers
{
    public class WorkloadController : Controller
    {
        public WorkloadController()
        {
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult FinalizaProceso(int IdHistorialProceso)
        {
            ActionResult action;
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            HistorialProceso nullable = (
                from o in aRGUZCTLEntity.HistorialProceso
                where o.IdHistorialProceso == IdHistorialProceso
                select o).SingleOrDefault<HistorialProceso>();
            if (nullable == null)
            {
                VistaEstadisticaEmpleadoAbiertos vistaEstadisticaEmpleadoAbierto = (
                    from o in aRGUZCTLEntity.VistaEstadisticaEmpleadoAbiertos
                    where o.IdHistorialProceso == IdHistorialProceso
                    select o).SingleOrDefault<VistaEstadisticaEmpleadoAbiertos>();
                action = base.View("FinalizarProceso", vistaEstadisticaEmpleadoAbierto);
            }
            else
            {
                nullable.FechaFinalizacion = new DateTime?(DateTime.Now);
                nullable.EstadoProceso = 10;
                aRGUZCTLEntity.SaveChanges();
                EstadoActualObjeto estadoActualObjeto = (
                    from o in aRGUZCTLEntity.EstadoActualObjeto
                    where o.TipoObjetoAplicable == 0 && o.IdObjetoAsociado == nullable.IdObjetoAsociado
                    select o).Take<EstadoActualObjeto>(1).SingleOrDefault<EstadoActualObjeto>();
                if (estadoActualObjeto != null)
                {
                    estadoActualObjeto.EstadoProceso = 10;
                    aRGUZCTLEntity.SaveChanges();
                }
                action = base.RedirectToAction("Index");
            }
            return action;
        }

        public ActionResult FinalizarProceso(int id)
        {
            VistaEstadisticaEmpleadoAbiertos vistaEstadisticaEmpleadoAbierto = (
                from o in (new ARGUZCTLEntities()).VistaEstadisticaEmpleadoAbiertos
                where o.IdHistorialProceso == id
                select o).SingleOrDefault<VistaEstadisticaEmpleadoAbiertos>();
            return base.View(vistaEstadisticaEmpleadoAbierto);
        }

        public ActionResult Index()
        {
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string idEmpleado = cookieDatum.IdEmpleado;
            string[] strArrays = base.Request.Cookies[CookieManager.LOTECOOKIENAME].Value.Split(new char[] { '|' });
            string str = strArrays[0];
            string str1 = strArrays[1];
            string str2 = strArrays[2];
            List<EtapaProceso> list = (!aRGUZCTLEntity.Empleado.Find(new object[] { idEmpleado }).AdministradorSistema ? MenuManager.getPermisosEtapa(idEmpleado, aRGUZCTLEntity) : ProcesoDigitalizacion.obtieneEtapas());
            list = list.FindAll((EtapaProceso x) => x.IdTipoLote == str2).ToList<EtapaProceso>();
            List<VistaEstadisticaEmpleadoAbiertos> vistaEstadisticaEmpleadoAbiertos = (
                from x in aRGUZCTLEntity.VistaEstadisticaEmpleadoAbiertos
                orderby x.FechaInicio
                select x).ToList<VistaEstadisticaEmpleadoAbiertos>();
            vistaEstadisticaEmpleadoAbiertos = (
                from x in vistaEstadisticaEmpleadoAbiertos
                where list.Any<EtapaProceso>((EtapaProceso e) => e.IdEtapaProceso == x.IdEtapaProceso)
                select x).ToList<VistaEstadisticaEmpleadoAbiertos>();
            return base.View(vistaEstadisticaEmpleadoAbiertos);
        }
    }
}