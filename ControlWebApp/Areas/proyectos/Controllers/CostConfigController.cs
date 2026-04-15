using Angle.Helpers;
using Angle.Models;
using ControlDefiniciones.enums;
using ControlViewModel.Comunes;
using ControlViewModel.Proyectos.Costos;
using DBModelSQL.DataModel;
using DBModelSQL.DataModel.Costos;
using DBModelSQL.DataModel.Inventario;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.proyectos.Controllers
{
    public class CostConfigController : Controller
    {
        public CostConfigController()
        {
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddCategoria(string Nombre)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = base.Json((new CostosVM()).AddCategoria(Nombre));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddCosto(CostoProyecto c)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = base.Json((new CostosVM()).AddCosto(c));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddCostoInvetario(CostoInventarioProyecto c)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = base.Json((new CostosVM()).AddCostoInvetario(c));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddCostoRol(CostoRolProyecto c)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = base.Json((new CostosVM()).AddCostoRol(c));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddTipoCosto(string Nombre, string CategoriaId)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CostosVM costosVM = new CostosVM();
                httpStatusCodeResult = base.Json(costosVM.AddTipoCosto(Nombre, CategoriaId));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DelCategoria(string Id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CostosVM costosVM = new CostosVM();
                httpStatusCodeResult = base.Json(costosVM.DelCategoria(Id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteCostosRol(string[] ids)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CostosVM costosVM = new CostosVM();
                httpStatusCodeResult = base.Json(costosVM.DeleteCostosRol(ids));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteCosts(int[] ids)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CostosVM costosVM = new CostosVM();
                httpStatusCodeResult = base.Json(costosVM.DeleteCosts(ids));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteCostsactivoInventario(int[] ids)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CostosVM costosVM = new CostosVM();
                httpStatusCodeResult = base.Json(costosVM.DeleteCostosInventario(ids));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DelTipo(int Id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CostosVM costosVM = new CostosVM();
                httpStatusCodeResult = base.Json(costosVM.DelTipo(Id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult FinalizaCostoInventario(int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CostosVM costosVM = new CostosVM();
                httpStatusCodeResult = base.Json(costosVM.FinalizaCostoInventario(id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetCostoById(int id, int tipo)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CostosVM costosVM = new CostosVM();
                httpStatusCodeResult = base.Json(costosVM.GetCostoById(id, (TipoEntradaCosto)tipo));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResults(string ProyectoId, string Buscar, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "")
        {
            ActionResult httpStatusCodeResult;
            try
            {
                StringDictionary stringDictionaries = new StringDictionary();
                foreach (string form in base.Request.Form)
                {
                    if (form.StartsWith("Params["))
                    {
                        stringDictionaries.Add(form.Replace("Params[", "").Replace("]", ""), base.Request.Form[form]);
                    }
                }
                CostosVM costosVM = new CostosVM();
                PaginaResultados<CostoTableRow> paginaResultados = costosVM.GetPaginaResultados(ProyectoId, Buscar, stringDictionaries, page, pagesize, SortColumn, SortDirection);
                paginaResultados.Columnas = Columnas.ToList<string>();
                paginaResultados.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_ProjectCostViewer", paginaResultados);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResultsInventario(string ProyectoId, string Buscar, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "")
        {
            ActionResult httpStatusCodeResult;
            try
            {
                StringDictionary stringDictionaries = new StringDictionary();
                foreach (string form in base.Request.Form)
                {
                    if (form.StartsWith("Params["))
                    {
                        stringDictionaries.Add(form.Replace("Params[", "").Replace("]", ""), base.Request.Form[form]);
                    }
                }
                CostosVM costosVM = new CostosVM();
                PaginaResultados<CostoInventarioTableRow> paginaResultadosInventario = costosVM.GetPaginaResultadosInventario(ProyectoId, Buscar, stringDictionaries, page, pagesize, SortColumn, SortDirection);
                paginaResultadosInventario.Columnas = Columnas.ToList<string>();
                paginaResultadosInventario.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_ProjectCostInvetoryViewer", paginaResultadosInventario);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResultsRol(string ProyectoId, string Buscar, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "")
        {
            ActionResult httpStatusCodeResult;
            try
            {
                StringDictionary stringDictionaries = new StringDictionary();
                foreach (string form in base.Request.Form)
                {
                    if (form.StartsWith("Params["))
                    {
                        stringDictionaries.Add(form.Replace("Params[", "").Replace("]", ""), base.Request.Form[form]);
                    }
                }
                CostosVM costosVM = new CostosVM();
                PaginaResultados<CostoRolTableRow> paginaResultadosRol = costosVM.GetPaginaResultadosRol(ProyectoId, Buscar, stringDictionaries, page, pagesize, SortColumn, SortDirection);
                paginaResultadosRol.Columnas = Columnas.ToList<string>();
                paginaResultadosRol.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_ProjectCostRolViewer", paginaResultadosRol);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetTree()
        {
            return base.Json((new CostosVM()).GetTree());
        }

        public ActionResult Index()
        {
            CostosVM costosVM = new CostosVM();
            List<Proyecto> proyectos = costosVM.GetProyectos();
            List<Moneda> monedas = costosVM.GetMonedas();
            ((dynamic)base.ViewBag).Proyectos = proyectos;
            ((dynamic)base.ViewBag).Monedas = monedas;
            ((dynamic)base.ViewBag).PageSize = SystemCache.GetConfigValue("BASE-PAGE-SIZE");
            return base.View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ModalAddCostoInventario(int Id = 0)
        {
            CostoInventarioProyecto costoInventarioProyecto;
            ActionResult httpStatusCodeResult;
            try
            {
                CostosVM costosVM = new CostosVM();
                List<ActivoInventario> activoInventarios = new List<ActivoInventario>();
                if (Id == 0)
                {
                    costoInventarioProyecto = new CostoInventarioProyecto();
                    activoInventarios = costosVM.GetInvetarioFactible(base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
                }
                else
                {
                    costoInventarioProyecto = costosVM.GetCostoInventarioById(Id);
                    activoInventarios.Add(costosVM.GetActivobyId(costoInventarioProyecto.ActivoInventarioId));
                }
                ((dynamic)base.ViewBag).Activos = activoInventarios;
                ((dynamic)base.ViewBag).Monedas = costosVM.GetMonedas();
                ((dynamic)base.ViewBag).Periodos = costosVM.GetPeriodosPago();
                httpStatusCodeResult = this.PartialView("_EditorCostoInventario", costoInventarioProyecto);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ModalCostoRol(string IdRol = "", string IdProyecto = "")
        {
            CostoRolProyecto costoRolProyecto;
            ActionResult httpStatusCodeResult;
            try
            {
                CostosVM costosVM = new CostosVM();
                List<Rol> rols = new List<Rol>();
                if (IdRol == "")
                {
                    costoRolProyecto = new CostoRolProyecto();
                    rols = costosVM.GetRoles();
                }
                else
                {
                    costoRolProyecto = costosVM.GetCostoRolById(string.Concat(IdRol, ",", IdProyecto));
                    rols.Add(costosVM.GetRolbyId(costoRolProyecto.IdRol));
                }
                ((dynamic)base.ViewBag).Roles = rols;
                ((dynamic)base.ViewBag).Monedas = costosVM.GetMonedas();
                ((dynamic)base.ViewBag).Periodos = costosVM.GetPeriodosPago();
                httpStatusCodeResult = this.PartialView("_EditorCostoRol", costoRolProyecto);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ResetCostos()
        {
            ActionResult httpStatusCodeResult;
            try
            {
                string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
                CostosVM costosVM = new CostosVM();
                httpStatusCodeResult = base.Json(costosVM.ResetCostos(value, true));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateCategoria(string Nombre, string Id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CostosVM costosVM = new CostosVM();
                httpStatusCodeResult = base.Json(costosVM.UpdateCategoria(Nombre, Id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateCosto(CostoProyecto c, int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CostosVM costosVM = new CostosVM();
                httpStatusCodeResult = base.Json(costosVM.UpdateCosto(c, id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateCostoInvetario(CostoInventarioProyecto c, int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CostosVM costosVM = new CostosVM();
                httpStatusCodeResult = base.Json(costosVM.UpdateCostoInvetario(c, id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateCostoRol(CostoRolProyecto c, string id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CostosVM costosVM = new CostosVM();
                httpStatusCodeResult = base.Json(costosVM.UpdateCostoRol(c, id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateInstanciasCostoInventario(int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CostosVM costosVM = new CostosVM();
                httpStatusCodeResult = base.Json(costosVM.UpdateInstanciasCostoInventario(id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateTipoCosto(string Nombre, int Id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CostosVM costosVM = new CostosVM();
                httpStatusCodeResult = base.Json(costosVM.UpdateTipoCosto(Nombre, Id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }
    }
}