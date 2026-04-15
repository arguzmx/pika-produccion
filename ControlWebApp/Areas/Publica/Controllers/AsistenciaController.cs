using Angle.Helpers;
using Angle.Models;
using ControlDefiniciones.enums;
using ControlViewModel.Comunes;
using ControlViewModel.Publica;
using DBModelSQL.DataModel;
using Microsoft.CSharp.RuntimeBinder;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.Publica.Controllers
{
    public class AsistenciaController : Controller
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();

        public AsistenciaController()
        {
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> BuscarReportes(DateTime FechaInicio, DateTime FechaFin, string IdProyecto, string IdSitioLaboral, int IdHorarioLaboral, int IdTurnoHorarioLaboral, bool tabs)
        {
            ModeloAsistencia modeloAsistencium = new ModeloAsistencia();
            ReporteAsistencia reporteAsistencium = modeloAsistencium.BuscarReporte(FechaInicio, FechaFin, IdProyecto, IdSitioLaboral, IdHorarioLaboral, IdTurnoHorarioLaboral);
            Database database = this.db.Database;
            object[] sqlParameter = new object[] { new SqlParameter("", "") };
            List<Proyecto> listAsync = await database.SqlQuery<Proyecto>("select * from Proyecto order by Nombre", sqlParameter).ToListAsync();
            List<Proyecto> proyectos = listAsync;
            listAsync = null;
            base.ViewData["listaProyecto"] = new SelectList(proyectos, "IdProyecto", "Nombre");
            Database database1 = this.db.Database;
            object[] objArray = new object[] { new SqlParameter("", "") };
            List<SitioLaboral> sitioLaborals = await database1.SqlQuery<SitioLaboral>("select * from SitioLaboral order by Nombre", objArray).ToListAsync();
            List<SitioLaboral> sitioLaborals1 = sitioLaborals;
            sitioLaborals = null;
            base.ViewData["listaSitioLaboral"] = new SelectList(sitioLaborals1, "IdSitioLaboral", "Nombre");
            base.ViewData["fechaInicio"] = FechaInicio;
            base.ViewData["fechaFin"] = FechaFin;
            base.ViewData["Resultado"] = reporteAsistencium.result;
            ((dynamic)base.ViewBag).SelectedTabAsistencia = 0;
            DbSet<Proyecto> proyecto = this.db.Proyecto;
            object[] idProyecto = new object[] { IdProyecto };
            Proyecto proyecto1 = await proyecto.FindAsync(idProyecto);
            Proyecto proyecto2 = proyecto1;
            proyecto1 = null;
            ((dynamic)base.ViewBag).SelectedTab = 6;
            ((dynamic)base.ViewBag).SelectedProject = proyecto2;
            if (!tabs)
            {
                base.ViewData["hdnIdProyecto"] = "";
            }
            else
            {
                base.ViewData["hdnIdProyecto"] = proyecto2.IdProyecto;
            }
            return base.View("ReporteAsistencia", reporteAsistencium.reportes);
        }

        [HttpGet]
        public ActionResult descargarCsvReporte(string fileName)
        {
            ActionResult actionResult;
            if (string.IsNullOrEmpty(fileName))
            {
                actionResult = base.Content("NotDocument");
            }
            else
            {
                string str = Path.Combine(Path.GetTempPath(), fileName);
                if (!System.IO.File.Exists(str))
                {
                    actionResult = base.Content("NotDocument");
                }
                else
                {
                    actionResult = this.File(str, "text/csv", "ReporteIncidencias.csv");
                }
            }
            return actionResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DescargarReporte(DateTime FechaInicio, DateTime FechaFin, string IdProyecto, string IdSitioLaboral, int IdHorarioLaboral, int IdTurnoHorarioLaboral)
        {
            ActionResult actionResult;
            ModeloAsistencia modeloAsistencium = new ModeloAsistencia();
            if (modeloAsistencium.CrearReporteCSV(modeloAsistencium.BuscarReporte(FechaInicio, FechaFin, IdProyecto, IdSitioLaboral, IdHorarioLaboral, IdTurnoHorarioLaboral).reportes) != ResultadoReportes.exito)
            {
                actionResult = base.Content("NotDocument");
            }
            else
            {
                actionResult = (!System.IO.File.Exists(Path.Combine(Path.GetTempPath(), "ReporteIncidenciasCSV.csv")) ? base.Content("NotDocument") : base.Content("ReporteIncidenciasCSV.csv"));
            }
            return actionResult;
        }

        [HttpGet]
        public JsonResult getEmpleadosSitioLaboral(string IdSitioLaboral)
        {
            List<Empleado> empleadosEnSitio = ModeloAsistencia.getEmpleadosEnSitio(IdSitioLaboral);
            List<JsonObject> jsonObjects = new List<JsonObject>();
            foreach (Empleado empleado in empleadosEnSitio)
            {
                jsonObjects.Add(new JsonObject(empleado.IdUnico, string.Concat(empleado.Nombre, " ", empleado.Apellidos), 0));
            }
            return base.Json(jsonObjects, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult getSitiosProyecto(string IdProyecto)
        {
            List<SitioLaboral> sitiosProyecto = ModeloAsistencia.GetSitiosProyecto(IdProyecto);
            List<JsonObject> jsonObjects = new List<JsonObject>();
            foreach (SitioLaboral sitioLaboral in sitiosProyecto)
            {
                jsonObjects.Add(new JsonObject(sitioLaboral.IdSitioLaboral, sitioLaboral.Nombre, 0));
            }
            return base.Json(jsonObjects, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Index(int result  = 1, string Id = "")
        {
            List<Proyecto> list = (
                from x in this.db.Proyecto
                where (int)x.Status == 0
                select x).ToList<Proyecto>();
            base.ViewData["listaProyectos"] = new SelectList(list, "IdProyecto", "Nombre");
            if (!string.IsNullOrEmpty(Id))
            {
                ((dynamic)base.ViewBag).IdUnico = Id;
                base.ViewData["listSitios"] = ModeloAsistencia.getSitiosLaboral(Id);
            }
            ((dynamic)base.ViewBag).Resultado = result;
            return base.View();
        }

        public async Task<ActionResult> MenuAsistenciaProyectos(string IdProyecto)
        {
            DbSet<Proyecto> proyecto = this.db.Proyecto;
            object[] idProyecto = new object[] { IdProyecto };
            Proyecto proyecto1 = await proyecto.FindAsync(idProyecto);
            Proyecto proyecto2 = proyecto1;
            proyecto1 = null;
            ((dynamic)base.ViewBag).SelectedTab = 6;
            ((dynamic)base.ViewBag).SelectedTabAsistencia = 0;
            ((dynamic)base.ViewBag).SelectedProject = proyecto2;
            return base.PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> RegistroAsistencia(string IdUnico, string password, string IdSitioLaboral, string IdProyecto, string Tipo)
        {
            ModeloAsistencia modeloAsistencium = new ModeloAsistencia();
            ResultadoAsistencia resultadoAsistencium = ResultadoAsistencia.invalido;
            double num = 0;
            double num1 = 0;
            double.TryParse(SystemCache.GetConfigValue("TOLERANCIA"), out num);
            double.TryParse(SystemCache.GetConfigValue("TIEMPO-SALIDA"), out num1);
            bool flag = (Tipo == "entrada" ? true : false);
            ResultadoAsistencia resultadoAsistencium1 = await modeloAsistencium.RegistrarAsistencia(IdUnico, password, num, num1, IdSitioLaboral, IdProyecto, flag);
            resultadoAsistencium = resultadoAsistencium1;
            return base.Json(resultadoAsistencium);
        }

        public async Task<ActionResult> ReporteAsistencia(string IdProyecto = "")
        {
            object obj;
            List<SitioLaboral> sitioLaborals;
            ((dynamic)base.ViewBag).SelectedTabAsistencia = 0;
            DbSet<Proyecto> proyecto = this.db.Proyecto;
            object[] idProyecto = new object[] { IdProyecto };
            Proyecto proyecto1 = await proyecto.FindAsync(idProyecto);
            Proyecto proyecto2 = proyecto1;
            proyecto1 = null;
            ((dynamic)base.ViewBag).SelectedTab = 6;
            ((dynamic)base.ViewBag).SelectedProject = proyecto2;
            ViewDataDictionary viewData = base.ViewData;
            obj = (IdProyecto != "" ? IdProyecto : "");
            viewData["hdnIdProyecto"] = obj;
            List<ReporteAsistencia> reporteAsistencias = new List<ReporteAsistencia>();
            Database database = this.db.Database;
            object[] sqlParameter = new object[] { new SqlParameter("", "") };
            List<Proyecto> listAsync = await database.SqlQuery<Proyecto>("select * from Proyecto order by Nombre", sqlParameter).ToListAsync();
            List<Proyecto> proyectos = listAsync;
            listAsync = null;
            base.ViewData["listaProyecto"] = new SelectList(proyectos, "IdProyecto", "Nombre");
            if (string.IsNullOrEmpty(IdProyecto))
            {
                Database database1 = this.db.Database;
                object[] objArray = new object[] { new SqlParameter("", "") };
                List<SitioLaboral> listAsync1 = await database1.SqlQuery<SitioLaboral>("select * from SitioLaboral order by Nombre", objArray).ToListAsync();
                sitioLaborals = listAsync1;
                listAsync1 = null;
            }
            else
            {
                Database database2 = this.db.Database;
                string str = string.Concat("select * from SitioLaboral where IdProyecto = '", IdProyecto, "' order by Nombre");
                object[] sqlParameter1 = new object[] { new SqlParameter("", "") };
                List<SitioLaboral> sitioLaborals1 = await database2.SqlQuery<SitioLaboral>(str, sqlParameter1).ToListAsync();
                sitioLaborals = sitioLaborals1;
                sitioLaborals1 = null;
            }
            base.ViewData["listaSitioLaboral"] = new SelectList(sitioLaborals, "IdSitioLaboral", "Nombre");
            if (string.IsNullOrEmpty(IdProyecto))
            {
                proyecto2 = CookieManager.readProyectoCookie(base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
                base.ViewData["proyectoNombre"] = proyecto2;
            }
            return base.View(reporteAsistencias);
        }
    }
}