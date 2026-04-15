using ControlDefiniciones.enums;
using ControlViewModel.Publica;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.Publica.Controllers
{
    public class ReporteAsistenciaController : Controller
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();
        // GET: Publica/ReporteAsistencia
        public async Task<ActionResult> Index(string IdProyecto = "")
        {

            ViewBag.SelectedTabAsistencia = 1;
            Proyecto p = await db.Proyecto.FindAsync(IdProyecto);
            ViewBag.SelectedTab = 6;
            ViewBag.SelectedProject = p;

            ReporteAsistencia reportes = new ReporteAsistencia();
            reportes.FechasHeader = new List<DiaEvento>();

            var listaProyecto = await db.Database.SqlQuery<Proyecto>("select * from Proyecto order by Nombre", new SqlParameter("", "")).ToListAsync();
            ViewData["listaProyecto"] = new SelectList(listaProyecto, "IdProyecto", "Nombre");

            List<SitioLaboral> listaSitioLaboral;
            if (!string.IsNullOrEmpty(IdProyecto))
                listaSitioLaboral = await db.Database.SqlQuery<SitioLaboral>("select * from SitioLaboral where IdProyecto = '" + IdProyecto + "' order by Nombre", new SqlParameter("", "")).ToListAsync();
            else
                listaSitioLaboral = await db.Database.SqlQuery<SitioLaboral>("select * from SitioLaboral order by Nombre", new SqlParameter("", "")).ToListAsync();
            ViewData["listaSitioLaboral"] = new SelectList(listaSitioLaboral, "IdSitioLaboral", "Nombre");

            ViewData["hdnIdProyecto"] = IdProyecto != "" ? IdProyecto : "";

            return View(reportes);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DetalleReporte(DateTime FechaInicio, DateTime FechaFin, string IdProyecto, string IdSitioLaboral, int IdHorarioLaboral, int IdTurnoHorarioLaboral, bool tabs)
        {
            ModeloAsistencia model = new ModeloAsistencia();
            ReporteAsistencia reporte = model.DetalleReporte(FechaInicio, FechaFin, IdProyecto, IdSitioLaboral, IdHorarioLaboral, IdTurnoHorarioLaboral);

            var listaProyecto = await db.Database.SqlQuery<Proyecto>("select * from Proyecto order by Nombre", new SqlParameter("", "")).ToListAsync();
            ViewData["listaProyecto"] = new SelectList(listaProyecto, "IdProyecto", "Nombre");
            var listaSitioLaboral = await db.Database.SqlQuery<SitioLaboral>("select * from SitioLaboral order by Nombre", new SqlParameter("", "")).ToListAsync();
            ViewData["listaSitioLaboral"] = new SelectList(listaSitioLaboral, "IdSitioLaboral", "Nombre");
            ViewData["fechaInicio"] = FechaInicio;
            ViewData["fechaFin"] = FechaFin;


            ViewBag.SelectedTabAsistencia = 1;
            Proyecto p = await db.Proyecto.FindAsync(IdProyecto);
            if (tabs)
                ViewData["hdnIdProyecto"] = p.IdProyecto;
            else
                ViewData["hdnIdProyecto"] = "";
            ViewBag.SelectedTab = 6;
            ViewBag.SelectedProject = p;
            //ViewData["Resultado"] = reporte.result;
            //ControlUtil.log
            //List<ReporteAsistencia> reportes = new List<ReporteAsistencia>();
            return View("Index", reporte);
            //return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DescargarDetalleReporte(DateTime FechaInicio, DateTime FechaFin, string IdProyecto, string IdSitioLaboral, int IdHorarioLaboral, int IdTurnoHorarioLaboral)
        {
            ModeloAsistencia model = new ModeloAsistencia();
            ReporteAsistencia reporte = model.DetalleReporte(FechaInicio, FechaFin, IdProyecto, IdSitioLaboral, IdHorarioLaboral, IdTurnoHorarioLaboral);
            var result = model.CrearDetalleReporteCSV(reporte);
            if (result == ResultadoReportes.exito)
            {
                String pathFile = Path.Combine(Path.GetTempPath(), "DetalleReporteCSV.csv");
                if (System.IO.File.Exists(pathFile)) return Content("DetalleReporteCSV.csv");
                return Content("NotDocument");

            }
            return Content("NotDocument");
        }

        [HttpGet]
        public ActionResult descargarCsvDetalleReporte(String fileName)
        {
            if (!string.IsNullOrEmpty(fileName))
            {
                String pathFile = Path.Combine(Path.GetTempPath(), fileName);
                if (System.IO.File.Exists(pathFile)) return File(pathFile, "text/csv", "DetalleReporteIncidencias.csv");
                return Content("NotDocument");
            }
            return Content("NotDocument");
        }


    }
}