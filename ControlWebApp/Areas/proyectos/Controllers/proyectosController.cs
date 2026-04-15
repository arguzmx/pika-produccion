using Angle.Helpers;
using Angle.Models;
using ControlUtil.log;
using ControlViewModel.Comunes;
using ControlViewModel.Login;
using ControlViewModel.Proyectos;
using ControlViewModel.Proyectos.proyectos;
using DBModelSQL.DataModel;
using DBModelSQL.DataModel.Costos;
using DBModelSQL.DataModel.Inventario;
using Microsoft.CSharp.RuntimeBinder;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.proyectos.Controllers
{
    public class proyectosController : Controller
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();

        [Autorizador(Id = "ADMIN-PROYECTOS-NOMINA", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetNominaById(string IdProyecto, string Id)
        {
            CostoRolProyecto costoRolById = (new ModeloProyectos()).GetCostoRolById(IdProyecto, Id);
            dynamic viewBag = base.ViewBag;
            DbSet<Moneda> monedas = this.db.Monedas;
            viewBag.Monedas = (
                from x in monedas
                orderby x.Nombre
                select x).ToList<Moneda>();
            dynamic list = base.ViewBag;
            DbSet<PeriodoPago> periodosPago = this.db.PeriodosPago;
            list.Periodos = (
                from x in periodosPago
                orderby x.Nombre
                select x).ToList<PeriodoPago>();
            return this.PartialView("_NominaProyectoEditor", costoRolById);
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-PROD", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetMetaById(string IdProyecto, int Id)
        {
            ModeloMetaProduccion metaProduccionById = (new ModeloProyectos()).GetMetaProduccionById(IdProyecto, Id);
            return this.PartialView("_MetaProduccionProyecto", metaProduccionById);
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-COSTOSDASH", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetHeadCount(string IdProyecto)
        {
            ModeloProyectos modeloProyecto = new ModeloProyectos();
            return base.Json(modeloProyecto.HeadCountProyecto(IdProyecto));
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-EMPLEAODS", P = 'R', IsAjax = true)]
        [HttpGet]
        public ActionResult GetEmpleado(string term)
        {
            Select2Model select2Model = new Select2Model()
            {
                results = (
                    from x in (
                        from x in this.db.Empleado
                        where ((x.Nombre + x.Apellidos) + x.IdUnico).Contains(term)
                        select x).ToList<Empleado>()
                    select new Select2Item()
                    {
                        id = x.IdEmpleado,
                        text = string.Concat(x.Nombre, " ", x.Apellidos)
                    }).ToList<Select2Item>()
            };
            return base.Json(select2Model, JsonRequestBehavior.AllowGet);
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-COSTOSDASH", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetCostoTotalProyecto(string IdProyecto, string MonedaId)
        {
            decimal costoTotalProyecto = (new ModeloProyectos()).GetCostoTotalProyecto(IdProyecto, MonedaId);
            return base.Json(costoTotalProyecto.ToString("C2"));
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-COSTOSDASH", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetCostoInventario(string IdProyecto, string MonedaId)
        {
            ActionResult actionResult;
            decimal num = (new ModeloProyectos()).CostoInventarioProyecto(IdProyecto, MonedaId);
            actionResult = (num == decimal.MinusOne ? base.Json("Error configuración") : base.Json(num.ToString("C2")));
            return actionResult;
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-COSTOSDASH", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetCostoActual(string IdProyecto, string MonedaId)
        {
            ActionResult actionResult;
            decimal num = (new ModeloProyectos()).CostoNominaProyecto(IdProyecto, false, MonedaId);
            actionResult = (num == decimal.MinusOne ? base.Json("Error configuración") : base.Json(num.ToString("C2")));
            return actionResult;
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-EMPLEAODS", P = 'R', IsAjax = true)]
        [HttpPost]
        public ActionResult EmpleadoProyecto(string IdProyecto, int IdRol = 0)
        {
            ModeloEmpProyecto config = this.GetConfig(IdProyecto, IdRol);
            return this.PartialView("_EmpleadoProyecto", config);
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-INVENTARIO", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditInvetario(string ProyectoId, int Id)
        {
            ModeloProyectos modeloProyecto = new ModeloProyectos();
            List<CategoriaInventario> categoriasInventario = modeloProyecto.GetCategoriasInventario();
            List<ActivoInventario> activoInventarios = new List<ActivoInventario>();
            CostoInvetarioTableRow costoInvetarioTableRow = modeloProyecto.ObtieneInvetarioById(ProyectoId, Id);
            if (Id != 0)
            {
                activoInventarios = new List<ActivoInventario>()
                {
                    modeloProyecto.GetActivoInvetarioById(Id)
                };
            }
            else if (categoriasInventario.Count > 0)
            {
                activoInventarios = modeloProyecto.ObtieneActivosCategoriaInventario(categoriasInventario[0].Id, ProyectoId);
            }
            dynamic viewBag = base.ViewBag;
            DbSet<Moneda> monedas = this.db.Monedas;
            viewBag.Monedas = (
                from x in monedas
                orderby x.Nombre
                select x).ToList<Moneda>();
            dynamic list = base.ViewBag;
            DbSet<PeriodoPago> periodosPago = this.db.PeriodosPago;
            list.Periodos = (
                from x in periodosPago
                orderby x.Nombre
                select x).ToList<PeriodoPago>();
            ((dynamic)base.ViewBag).Categorias = categoriasInventario;
            ((dynamic)base.ViewBag).Activos = activoInventarios;
            return this.PartialView("_InvetarioPRoyectoEditor", costoInvetarioTableRow);
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-COSTOS", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditCosto(string ProyectoId, int Id)
        {
            ModeloProyectos modeloProyecto = new ModeloProyectos();
            CostoProyectoTableRow costoProyectoTableRow = new CostoProyectoTableRow()
            {
                Id = Id
            };
            costoProyectoTableRow = (Id != 0 ? modeloProyecto.ObtieneCostoById(Id) : new CostoProyectoTableRow()
            {
                Id = Id
            });
            dynamic viewBag = base.ViewBag;
            DbSet<Moneda> monedas = this.db.Monedas;
            viewBag.Monedas = (
                from x in monedas
                orderby x.Nombre
                select x).ToList<Moneda>();
            dynamic list = base.ViewBag;
            DbSet<PeriodoPago> periodosPago = this.db.PeriodosPago;
            list.Periodos = (
                from x in periodosPago
                orderby x.Nombre
                select x).ToList<PeriodoPago>();
            return this.PartialView("_CostoProyectoEditor", costoProyectoTableRow);
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-PROD", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DelTipoLote(string IdProyecto, string id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                ModeloProyectos modeloProyecto = new ModeloProyectos();
                httpStatusCodeResult = base.Json(modeloProyecto.DelTipoLote(IdProyecto, id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }


        [Autorizador(Id = "ADMIN-PROYECTOS-PROD", P = 'D', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DelMetaProduccion(string IdProyecto, int Id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                ModeloProyectos modeloProyecto = new ModeloProyectos();
                httpStatusCodeResult = base.Json(modeloProyecto.DelMetaProduccion(IdProyecto, Id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-EMPLEAODS", P = 'D', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteEmpleados(int[] ids)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                ModeloProyectos modeloProyecto = new ModeloProyectos();
                httpStatusCodeResult = base.Json(modeloProyecto.DelEmpleados(base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value, ids));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-EMPLEAODS", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassEmpleados(string[] ids, string pass)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                ModeloProyectos modeloProyecto = new ModeloProyectos();
                httpStatusCodeResult = base.Json(modeloProyecto.ChangePassEmpleados(pass, ids));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }


        private ModeloEmpProyecto GetConfig(string IdProyecto, int IdRol = 0)
        {
            ModeloEmpProyecto modeloEmpProyecto = new ModeloEmpProyecto()
            {
                IdProyecto = IdProyecto
            };
            string str = "";
            Proyecto proyecto = this.db.Proyecto.Find(new object[] { IdProyecto });
            RolEmpleado rolEmpleado = null;
            modeloEmpProyecto.Roles = (
                from x in (
                    from x in this.db.Rol
                    orderby x.Nombre
                    select x).ToList<Rol>()
                select new Rol()
                {
                    IdRol = x.IdRol,
                    Nombre = x.Nombre
                }).ToList<Rol>();
            modeloEmpProyecto.Sitios = (
                from x in (
                    from x in this.db.SitioLaboral
                    where x.IdProyecto == IdProyecto
                    orderby x.Nombre
                    select x).ToList<SitioLaboral>()
                select new SitioLaboral()
                {
                    IdSitioLaboral = x.IdSitioLaboral,
                    Nombre = x.Nombre
                }).ToList<SitioLaboral>();
            if (!proyecto.FechaFinalizacion.HasValue)
            {
                modeloEmpProyecto.FechaInicio = DateTime.Now.AddDays(30);
            }
            else
            {
                modeloEmpProyecto.FechaFinalizacion = proyecto.FechaFinalizacion.Value;
            }
            modeloEmpProyecto.FechaInicio = DateTime.Now;
            str = string.Concat("\r\n            select h.* from HorarioLaboral h \r\n            inner join HorarioProyectoes hp on h.IdHorarioLaboral = hp.IdHorarioLaboral\r\n            where hp.IdProyecto = '", IdProyecto, "'\r\n            ");
            modeloEmpProyecto.Horarios = this.db.Database.SqlQuery<HorarioLaboral>(str, new object[] { new SqlParameter("", "") }).ToList<HorarioLaboral>();
            if (IdRol != 0)
            {
                rolEmpleado = this.db.RolEmpleado.Find(new object[] { IdRol });
                if (rolEmpleado == null)
                {
                    throw new Exception("Empleado no encontrado");
                }
                Empleado empleado = this.db.Empleado.Find(new object[] { rolEmpleado.IdEmpleado });
                modeloEmpProyecto.IdRolEmpleado = rolEmpleado.IdRolEmpleado;
                modeloEmpProyecto.FechasProyecto = rolEmpleado.FechasProyecto;
                modeloEmpProyecto.NombreEmpleado = string.Concat(empleado.Nombre, " ", empleado.Apellidos);
                modeloEmpProyecto.FechaInicio = (rolEmpleado.FechaInicio.HasValue ? rolEmpleado.FechaInicio.Value : DateTime.Now);
                modeloEmpProyecto.FechaFinalizacion = (rolEmpleado.FechaFinalizacion.HasValue ? rolEmpleado.FechaFinalizacion.Value : DateTime.Now);
                modeloEmpProyecto.RolEmpleado = new RolEmpleado()
                {
                    IdEmpleado = rolEmpleado.IdEmpleado,
                    IdRol = rolEmpleado.IdRol,
                    IdHorarioLaboral = rolEmpleado.IdHorarioLaboral,
                    IdSitioLaboral = rolEmpleado.IdSitioLaboral
                };
            }
            return modeloEmpProyecto;
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-COSTOSDASH", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CostoVariosProyecto(string IdProyecto, string MonedaId)
        {
            ActionResult actionResult;
            decimal num = (new ModeloProyectos()).CostoVariosProyecto(IdProyecto, MonedaId);
            actionResult = (num == decimal.MinusOne ? base.Json("Error configuración") : base.Json(num.ToString("C2")));
            return actionResult;
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-EMPLEAODS", P = 'R')]
        [HttpPost]
        public ActionResult BuscarEmpleado(string IdProyecto)
        {
            ModeloEmpProyecto config = this.GetConfig(IdProyecto, 0);
            return this.PartialView("_BuscarEmpleado", config);
        }


        [Autorizador(Id = "ADMIN-PROYECTOS-COSTOS", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddUpdateCosto(CostoProyectoTableRow model)
        {
            ModeloProyectos modeloProyecto = new ModeloProyectos();
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            modeloProyecto.AddUpdateCosto(model, cookieDatum.IdEmpleado);
            return base.Json(true);
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-PROD", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddTipoLote(string IdProyecto, string IdTipoLote)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                ModeloProyectos modeloProyecto = new ModeloProyectos();
                httpStatusCodeResult = base.Json(modeloProyecto.AddTipoLote(IdProyecto, IdTipoLote));
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(exception.ToString());
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-EMPLEAODS", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddEmpleados(ModelAddEmpleados model)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                ModeloProyectos modeloProyecto = new ModeloProyectos();
                httpStatusCodeResult = base.Json(modeloProyecto.AddEmpleados(model));
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(exception.ToString());
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-PROD", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddMetaProduccion(ModeloMetaProduccion model)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                ModeloProyectos modeloProyecto = new ModeloProyectos();
                httpStatusCodeResult = base.Json(modeloProyecto.AddMetaProduccion(model));
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(exception.ToString());
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        // GET: proyectos/proyectos
        [Autorizador(Id = "ADMIN-PROYECTOS", P = 'R')]
        public ActionResult Index()
        {
            //var proyectos = ModeloProyectos.obtieneProyectos(true);
            ViewBag.PageSize = System.Configuration.ConfigurationManager.AppSettings["base-page-size"];
            //return View(proyectos);
            ((dynamic)base.ViewBag).P = this.GetPermisos();
            return View();
        }


        /// <summary>
        /// Vista de configuracion del proyetco
        /// </summary>
        /// <param name="IdProyecto"></param>
        /// <returns></returns>
        public ActionResult Config(string IdProyecto)
        {
            Proyecto proyecto = (from o in db.Proyecto where o.IdProyecto == IdProyecto select o).First();
            List<HorarioLaboral> horarios = db.HorarioLaboral.ToList().Select(x => new HorarioLaboral() { IdHorarioLaboral = x.IdHorarioLaboral, Nombre = x.Nombre }).ToList();
            List<HorarioProyecto> horariosp = db.HorariosProyecto.Where(x => x.IdProyecto == IdProyecto).ToList();

            ViewBag.proyecto = proyecto;
            ViewBag.horarios = horarios;
            ViewBag.horariosp = horariosp;
            ViewBag.PageSize = System.Configuration.ConfigurationManager.AppSettings["base-page-size"];
            return View();
        }

        #region Horarios

        [Autorizador(Id = "ADMIN-PROYECTOS-SITIOHORARIO", P = 'W')]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddHorario(int IdHorario)
        {
            try
            {
                ModeloProyectos m = new ModeloProyectos();
                return Json(m.AddHorario(Request.Cookies[CookieManager.PROYECTOCOOKIE].Value, IdHorario));
            }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString());
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

    
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteHorarios(int id)
        {
            try
            {
                ModeloProyectos m = new ModeloProyectos();
                return Json(m.DelHorario(Request.Cookies[CookieManager.PROYECTOCOOKIE].Value, id));

            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResultsHorarios(string Buscar, string[] Columnas,
             int page, int pagesize, string SortColumn = "", string SortDirection = "")
        {
            try
            {
                StringDictionary Params = new StringDictionary();
                foreach (string key in Request.Form)
                {
                    if (key.StartsWith("Params["))
                    {
                        Params.Add(key.Replace("Params[", "").Replace("]", ""), Request.Form[key]);
                    };
                }

                ModeloProyectos m = new ModeloProyectos();

                PaginaResultados<HorarioLaboral> lista = m.GetPaginaResultadosHorario(Request.Cookies[CookieManager.PROYECTOCOOKIE].Value, Buscar, Params, page, pagesize, SortColumn, SortDirection);

                lista.Columnas = Columnas.ToList();
                lista.PaginaActual = page;
                return PartialView("_SitioLaboralHorarioLista", lista);

            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        #endregion


        #region Sitios

        [Autorizador(Id = "ADMIN-PROYECTOS-SITIOHORARIO", P = 'W')]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddSitio(SitioLaboral p)
        {
            try
            {
                ModeloProyectos m = new ModeloProyectos();
                return Json(m.AddSitio(p));
            }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString());
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-SITIOHORARIO", P = 'W')]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateSitio(SitioLaboral c, string id)
        {
            try
            {
                ModeloProyectos m = new ModeloProyectos();
                return Json(m.UpdateSeitio(c, id));
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-SITIOHORARIO", P = 'D')]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteSitios(string[] ids)
        {
            try
            {
                ModeloProyectos m = new ModeloProyectos();
                return Json(m.DeleteSitios(ids));

            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-SITIOHORARIO", P = 'R')]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetSitioById(string id)
        {
            try
            {
                ModeloProyectos m = new ModeloProyectos();
                return Json(m.GetSitioByID(id));

            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }


    


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResultsSitios(string Buscar, string[] Columnas,
             int page, int pagesize, string SortColumn = "", string SortDirection = "")
        {
            try
            {
                StringDictionary Params = new StringDictionary();
                foreach (string key in Request.Form)
                {
                    if (key.StartsWith("Params["))
                    {
                        Params.Add(key.Replace("Params[", "").Replace("]", ""), Request.Form[key]);
                    };
                }

                ModeloProyectos m = new ModeloProyectos();

                PaginaResultados<SitioTableRow> lista = m.GetPaginaResultadosSitios(Request.Cookies[CookieManager.PROYECTOCOOKIE].Value, Buscar, Params, page, pagesize, SortColumn, SortDirection);

                lista.Columnas = Columnas.ToList();
                lista.PaginaActual = page;
                return PartialView("_SitioLaboralLista", lista);

            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        #endregion


        // GET: proyectos/proyectos/Details/5
        public ActionResult Details(string id, short index)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Proyecto proyecto = (from o in db.Proyecto where o.IdProyecto == id select o).First();
            if (proyecto == null)
            {
                return HttpNotFound();
            }


            ViewBag.SelectedTab = index;
            ViewBag.SelectedProject = proyecto;

            return View(proyecto);
        }
        public ActionResult Create()
        {
            Proyecto proyecto = new Proyecto();
            proyecto.IdProyecto = Guid.NewGuid().ToString();
            proyecto.FechaCreacion = DateTime.Now;
            return View(proyecto);
        }

        // POST: proyectos/proyectos/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdProyecto,Nombre,FechaCreacion, NombreSupervisor, Telefono, Email, Direccion")] Proyecto proyecto)
        {
            if (ModelState.IsValid && !string.IsNullOrEmpty(proyecto.Nombre))
            {
                db.Proyecto.Add(proyecto);
                db.SaveChanges();

                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError("Nombre", "Ingrese el campo nombre.");
            }

            return View(proyecto);
        }

        // GET: proyectos/proyectos/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Proyecto proyecto = db.Proyecto.Find(id);
            if (proyecto == null)
            {
                return HttpNotFound();
            }
            return View(proyecto);
        }

        // POST: proyectos/proyectos/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Proyecto proyecto)
        {
            if (ModelState.IsValid && !string.IsNullOrEmpty(proyecto.Nombre))
            {

                if (string.IsNullOrEmpty(proyecto.Direccion)) {
                    proyecto.Direccion = "";
                }

                if (string.IsNullOrEmpty(proyecto.Email))
                {
                    proyecto.Email = "";
                }

                if (string.IsNullOrEmpty(proyecto.Telefono))
                {
                    proyecto.Telefono = "";
                }

                if (string.IsNullOrEmpty(proyecto.NombreSupervisor))
                {
                    proyecto.NombreSupervisor = "";
                }

                db.Entry(proyecto).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError("Nombre", "Ingrese el campo nombre.");
            }
            return View(proyecto);
        }

        // GET: proyectos/proyectos/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Proyecto proyecto = db.Proyecto.Find(id);
            if (proyecto == null)
            {
                return HttpNotFound();
            }
            return View(proyecto);
        }

        // POST: proyectos/proyectos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            Proyecto proyecto = db.Proyecto.Find(id);
            db.Proyecto.Remove(proyecto);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }


        #region Detalles del proyecto

        public PartialViewResult MenuProyectos()
        {

            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CerrarProyecto(string IdProyecto) {
            ModeloProyectos mp = new ModeloProyectos();
            bool cerrado = ModeloProyectos.cerrarProyecto(IdProyecto);
            if (cerrado)
            {
                var proyectos = ModeloProyectos.obtieneProyectos(true);
                return RedirectToAction("Index", proyectos);
            }
            else
            {
                return RedirectToAction("Details", new { id = IdProyecto, index = 6 });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AbrirProyecto(string IdProyecto)
        {
            ModeloProyectos mp = new ModeloProyectos();
            bool cerrado = ModeloProyectos.abrirProyecto(IdProyecto);
            if (cerrado)
            {
                var proyectos = ModeloProyectos.obtieneProyectos(true);
                return RedirectToAction("Index", proyectos);
            }
            else
            {
                return RedirectToAction("Details", new { id = IdProyecto, index = 6 });
            }
        }


        #region Entregas

        public async Task<ActionResult> EntregasProyecto(string IdProyecto)
        {

            Proyecto p = (from o in db.Proyecto where o.IdProyecto == IdProyecto select o).First();
            ViewBag.SelectedTab = 3;
            ViewBag.SelectedProject = p;
            List<MetaProduccion> listMetas;

            listMetas = await db.MetaProduccion.Where(x => x.IdProyecto == IdProyecto).OrderBy(x => x.Nombre).ToListAsync();

            return View(listMetas);
        }

        public ActionResult CreateEntrega(string IdProyecto)
        {

            MetaProduccion m = new MetaProduccion();
            m.IdProyecto = IdProyecto;

            return View(m);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateEntrega([Bind(Include = "IdProyecto, Nombre, InicioMeta, FechaMeta")] MetaProduccion meta, short tipo = 0, int cantidad = 0)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (meta != null && cantidad > 0 && tipo > 0)
                    {
                        db.MetaProduccion.Add(meta);

                        ElementoMetaProdccion elemento = new ElementoMetaProdccion();
                        elemento.IdMetaProduccion = meta.IdMetaProduccion;
                        elemento.Cantidad = cantidad;
                        elemento.Tipo = tipo;

                        db.ElementoMetaProdccion.Add(elemento);
                        await db.SaveChangesAsync();

                        return RedirectToAction("EntregasProyecto", new { IdProyecto = meta.IdProyecto });
                    }
                    else
                    {
                        ModelState.AddModelError("", "Es necesario ingresar todos los datos");
                        return View(meta);
                    }
                }
                else
                {
                    return View(meta);
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Ha ocurrido un error, intente de nuevo");
                return View(meta);
            }
        }

        public async Task<ActionResult> EditEntrega(int id = 0)
        {

            if (!(id > 0))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MetaProduccion meta = await db.MetaProduccion.FindAsync(id);
            ElementoMetaProdccion elemento = await (from o in db.ElementoMetaProdccion where o.IdMetaProduccion == meta.IdMetaProduccion select o).FirstOrDefaultAsync();

            ViewData["tipo"] = elemento.Tipo;
            ViewData["cantidad"] = elemento.Cantidad;

            return View(meta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditEntrega([Bind(Include = "IdMetaProduccion,IdProyecto, Nombre, InicioMeta, FechaMeta")] MetaProduccion meta, short tipo = 0, int cantidad = 0)
        {
            ViewData["tipo"] = tipo;
            ViewData["cantidad"] = cantidad;
            if (ModelState.IsValid)
            {
                if (meta != null && tipo > 0 && cantidad > 0)
                {
                    db.Entry(meta).State = EntityState.Modified;
                    ElementoMetaProdccion elemento = await db.ElementoMetaProdccion.Where(x => x.IdMetaProduccion == meta.IdMetaProduccion).FirstOrDefaultAsync();
                    elemento.Cantidad = cantidad;
                    elemento.Tipo = tipo;

                    try
                    {
                        await db.SaveChangesAsync();
                        return RedirectToAction("EntregasProyecto", new { IdProyecto = meta.IdProyecto });
                    }
                    catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
                    {
                        foreach (var validationErrors in dbEx.EntityValidationErrors)
                        {
                            foreach (var validationError in validationErrors.ValidationErrors)
                            {
                            }
                        }
                        ModelState.AddModelError("", "Ha ocurrido un error, intente de nuevo");
                        return View(meta);
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Es necesario ingresar todos los datos");
                    return View(meta);
                }

            }
            else
            {
                return View(meta);
            }
        }

        public async Task<ActionResult> DeleteEntrega(int id)
        {

            if (!(id > 0))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MetaProduccion meta = await db.MetaProduccion.FindAsync(id);
            ElementoMetaProdccion elemento = await (from o in db.ElementoMetaProdccion where o.IdMetaProduccion == meta.IdMetaProduccion select o).FirstOrDefaultAsync();

            ViewData["tipo"] = elemento.Tipo;
            ViewData["cantidad"] = elemento.Cantidad;

            return View(meta);
        }

        [HttpPost, ActionName("DeleteEntrega")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteEntregaConfirmed(int id)
        {
            MetaProduccion meta = await db.MetaProduccion.FindAsync(id);
            string IdProyecto = meta.IdProyecto;
            ElementoMetaProdccion elemento = await db.ElementoMetaProdccion.Where(x => x.IdMetaProduccion == meta.IdMetaProduccion).FirstOrDefaultAsync();

            db.MetaProduccion.Remove(meta);
            await db.SaveChangesAsync();


            return RedirectToAction("EntregasProyecto", new { IdProyecto = IdProyecto });
        }


        #endregion

        #region Horarios

        public async Task<ActionResult> HorariosProyecto(string IdProyecto) {

            Proyecto p = (from o in db.Proyecto where o.IdProyecto == IdProyecto select o).First();
            ViewBag.SelectedTab = 4;
            ViewBag.SelectedProject = p;
            List<HorarioLaboral> listHorarios;
            List<TurnoHorarioLaboral> listTurnos = new List<TurnoHorarioLaboral>();

            listHorarios = await db.HorarioLaboral.Where(x => x.IdProyecto == IdProyecto).ToListAsync();

            foreach (HorarioLaboral horario in listHorarios)
            {
                listTurnos.AddRange(await db.TurnoHorarioLaboral.Where(x=>x.IdHorarioLaboral == horario.IdHorarioLaboral).ToListAsync());
            }
            
            
            return View(listTurnos);

        }

        [HttpGet]
        public async  Task<ActionResult> CreateHorario(string IdProyecto) {

            HorarioLaboral h = new HorarioLaboral();
            h.IdProyecto = IdProyecto;
            Proyecto p = await db.Proyecto.FindAsync(IdProyecto);
            ViewBag.SelectedProject = p;

            var listSitios = await db.Database.SqlQuery<SitioLaboral>("SELECT * FROM SITIOLABORAL WHERE IdProyecto = '" + IdProyecto + "'", new SqlParameter("", "")).ToListAsync();


            ViewData["selectSitios"] = new SelectList(listSitios, "IdSitioLaboral", "Nombre");
            return View(h);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateHorario(Horario horario, string IdProyecto)
        {
            HorarioLaboral horarioBD;
            horarioBD = await db.HorarioLaboral.FindAsync(horario.IdHorarioLaboral);

            Proyecto p = await db.Proyecto.FindAsync(IdProyecto);
            ViewBag.SelectedProject = p;

            if (horarioBD == null)
            {
                horarioBD = new HorarioLaboral();
                horarioBD.IdProyecto = IdProyecto;
            }

            var listSitios = await db.Database.SqlQuery<SitioLaboral>("SELECT * FROM SITIOLABORAL WHERE IdProyecto = '" + horarioBD.IdProyecto + "'", new SqlParameter("", "")).ToListAsync();
            ViewData["selectSitios"] = new SelectList(listSitios, "IdSitioLaboral", "Nombre");

            if (ModelState.IsValid)
            {
                DiaHorarioLaboral dia;
                try
                {
                    horarioBD.IdSitioLaboral = horario.IdSitioLaboral;
                    horarioBD.Nombre = horario.Nombre;
                    db.HorarioLaboral.Add(horarioBD);
                    db.SaveChanges();

                    TurnoHorarioLaboral t = new TurnoHorarioLaboral();
                    t.Nombre = "Único";
                    t.IdHorarioLaboral = horarioBD.IdHorarioLaboral;
                    db.TurnoHorarioLaboral.Add(t);
                    db.SaveChanges();

                    horario.IdHorarioLaboral = horarioBD.IdHorarioLaboral;
                    horario.IdTurnoHorarioLaboral = t.IdTurnoHorarioLaboral;


                    if (horario.chbLun)
                    {
                        dia = new DiaHorarioLaboral();
                        dia.Dia = (short)DayOfWeek.Monday;
                        dia.HoraInicio = horario.EntradaLun;
                        dia.HoraFinal = horario.SalidaLun;

                        if (horario.SalidaLun < horario.EntradaLun) dia.Transdia = true;
                        else dia.Transdia = false;

                        dia.IdHorarioLaboral = horario.IdHorarioLaboral;
                        dia.IdTurnoHorarioLaboral = horario.IdTurnoHorarioLaboral;

                        db.DiaHorarioLaboral.Add(dia);
                    }

                    if (horario.chbMar)
                    {
                        dia = new DiaHorarioLaboral();
                        dia.Dia = (short)DayOfWeek.Tuesday;
                        dia.HoraInicio = horario.EntradaMar;
                        dia.HoraFinal = horario.SalidaMar;

                        if (horario.SalidaMar < horario.EntradaMar) dia.Transdia = true;
                        else dia.Transdia = false;

                        dia.IdHorarioLaboral = horario.IdHorarioLaboral;
                        dia.IdTurnoHorarioLaboral = horario.IdTurnoHorarioLaboral;

                        db.DiaHorarioLaboral.Add(dia);
                    }

                    if (horario.chbMie)
                    {
                        dia = new DiaHorarioLaboral();
                        dia.Dia = (short)DayOfWeek.Wednesday;
                        dia.HoraInicio = horario.EntradaMie;
                        dia.HoraFinal = horario.SalidaMie;

                        if (horario.SalidaMie < horario.EntradaMie) dia.Transdia = true;
                        else dia.Transdia = false;

                        dia.IdHorarioLaboral = horario.IdHorarioLaboral;
                        dia.IdTurnoHorarioLaboral = horario.IdTurnoHorarioLaboral;

                        db.DiaHorarioLaboral.Add(dia);
                    }

                    if (horario.chbJue)
                    {
                        dia = new DiaHorarioLaboral();
                        dia.Dia = (short)DayOfWeek.Thursday;
                        dia.HoraInicio = horario.EntradaJue;
                        dia.HoraFinal = horario.SalidaJue;

                        if (horario.SalidaJue < horario.EntradaJue) dia.Transdia = true;
                        else dia.Transdia = false;

                        dia.IdHorarioLaboral = horario.IdHorarioLaboral;
                        dia.IdTurnoHorarioLaboral = horario.IdTurnoHorarioLaboral;

                        db.DiaHorarioLaboral.Add(dia);
                    }

                    if (horario.chbVie)
                    {
                        dia = new DiaHorarioLaboral();
                        dia.Dia = (short)DayOfWeek.Friday;
                        dia.HoraInicio = horario.EntradaVie;
                        dia.HoraFinal = horario.SalidaVie;

                        if (horario.SalidaVie < horario.EntradaVie) dia.Transdia = true;
                        else dia.Transdia = false;

                        dia.IdHorarioLaboral = horario.IdHorarioLaboral;
                        dia.IdTurnoHorarioLaboral = horario.IdTurnoHorarioLaboral;

                        db.DiaHorarioLaboral.Add(dia);
                    }

                    if (horario.chbSab)
                    {
                        dia = new DiaHorarioLaboral();
                        dia.Dia = (short)DayOfWeek.Saturday;
                        dia.HoraInicio = horario.EntradaSab;
                        dia.HoraFinal = horario.SalidaSab;

                        if (horario.SalidaSab < horario.EntradaSab) dia.Transdia = true;
                        else dia.Transdia = false;

                        dia.IdHorarioLaboral = horario.IdHorarioLaboral;
                        dia.IdTurnoHorarioLaboral = horario.IdTurnoHorarioLaboral;

                        db.DiaHorarioLaboral.Add(dia);
                    }

                    if (horario.chbDom)
                    {
                        dia = new DiaHorarioLaboral();
                        dia.Dia = (short)DayOfWeek.Sunday;
                        dia.HoraInicio = horario.EntradaDom;
                        dia.HoraFinal = horario.SalidaDom;

                        if (horario.SalidaDom < horario.EntradaDom) dia.Transdia = true;
                        else dia.Transdia = false;

                        dia.IdHorarioLaboral = horario.IdHorarioLaboral;
                        dia.IdTurnoHorarioLaboral = horario.IdTurnoHorarioLaboral;

                        db.DiaHorarioLaboral.Add(dia);
                    }

                    

                    await db.SaveChangesAsync();

                    return RedirectToAction("HorariosProyecto", new { IdProyecto = horarioBD.IdProyecto });
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Ha ocurrido un error");
                    return View(horarioBD);
                }
            }
            else
            {
                if (string.IsNullOrEmpty(horario.Nombre))
                    ModelState.AddModelError("", "Ingrese un nombre para el horario.");


                if (!(horario.IdTurnoHorarioLaboral > 0))
                    ModelState.AddModelError("", "Seleccione un turno.");

                ModelState.AddModelError("", "Ha ocurrido un error, favor de llenar todos los campos y seleccionar al menos un día.");
                return View(horarioBD);
            }

        }

        [HttpGet]
        public async  Task<ActionResult> EditHorario(int IdHorarioLaboral, int IdTurnoHorarioLaboral) {

            HorarioLaboral h = await db.HorarioLaboral.FindAsync(IdHorarioLaboral);
            TurnoHorarioLaboral t = await db.TurnoHorarioLaboral.FindAsync(IdTurnoHorarioLaboral);
            Proyecto p = await db.Proyecto.FindAsync(h.IdProyecto);
            ViewBag.SelectedProject = p;

            var listSitios = await db.Database.SqlQuery<SitioLaboral>("SELECT * FROM SITIOLABORAL WHERE IdProyecto = '" + h.IdProyecto + "'", new SqlParameter("", "")).ToListAsync();

            ViewData["selectSitios"] = new SelectList(listSitios, "IdSitioLaboral", "Nombre");

            return View(t);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditHorario(Horario horario) {
            HorarioLaboral horarioBD;
            horarioBD = await db.HorarioLaboral.FindAsync(horario.IdHorarioLaboral);

            var listSitios = await db.Database.SqlQuery<SitioLaboral>("SELECT * FROM SITIOLABORAL WHERE IdProyecto = '" + horarioBD.IdProyecto + "'", new SqlParameter("", "")).ToListAsync();
            ViewData["selectSitios"] = new SelectList(listSitios, "IdSitioLaboral", "Nombre");
            TurnoHorarioLaboral turno = await db.TurnoHorarioLaboral.FindAsync(horario.IdTurnoHorarioLaboral);

            if (horarioBD != null)
            {
                if (ModelState.IsValid)
                {
                    DiaHorarioLaboral dia;
                    try
                    {
                        horarioBD.IdSitioLaboral = horario.IdSitioLaboral;
                        horarioBD.Nombre = horario.Nombre;

                        List<DiaHorarioLaboral> daysToDelete = await db.DiaHorarioLaboral.Where(x => x.IdHorarioLaboral == horario.IdHorarioLaboral && x.IdTurnoHorarioLaboral == horario.IdTurnoHorarioLaboral).ToListAsync();
                        db.DiaHorarioLaboral.RemoveRange(daysToDelete);
                        daysToDelete = null;

                        if (horario.chbLun)
                        {
                            dia = new DiaHorarioLaboral();
                            dia.Dia = (short)DayOfWeek.Monday;
                            dia.HoraInicio = horario.EntradaLun;
                            dia.HoraFinal = horario.SalidaLun;

                            if (horario.SalidaLun < horario.EntradaLun) dia.Transdia = true;
                            else dia.Transdia = false;

                            dia.IdHorarioLaboral = horario.IdHorarioLaboral;
                            dia.IdTurnoHorarioLaboral = horario.IdTurnoHorarioLaboral;

                            db.DiaHorarioLaboral.Add(dia);
                        }

                        if (horario.chbMar)
                        {
                            dia = new DiaHorarioLaboral();
                            dia.Dia = (short)DayOfWeek.Tuesday;
                            dia.HoraInicio = horario.EntradaMar;
                            dia.HoraFinal = horario.SalidaMar;

                            if (horario.SalidaMar < horario.EntradaMar) dia.Transdia = true;
                            else dia.Transdia = false;

                            dia.IdHorarioLaboral = horario.IdHorarioLaboral;
                            dia.IdTurnoHorarioLaboral = horario.IdTurnoHorarioLaboral;

                            db.DiaHorarioLaboral.Add(dia);
                        }

                        if (horario.chbMie)
                        {
                            dia = new DiaHorarioLaboral();
                            dia.Dia = (short)DayOfWeek.Wednesday;
                            dia.HoraInicio = horario.EntradaMie;
                            dia.HoraFinal = horario.SalidaMie;

                            if (horario.SalidaMie < horario.EntradaMie) dia.Transdia = true;
                            else dia.Transdia = false;

                            dia.IdHorarioLaboral = horario.IdHorarioLaboral;
                            dia.IdTurnoHorarioLaboral = horario.IdTurnoHorarioLaboral;

                            db.DiaHorarioLaboral.Add(dia);
                        }

                        if (horario.chbJue)
                        {
                            dia = new DiaHorarioLaboral();
                            dia.Dia = (short)DayOfWeek.Thursday;
                            dia.HoraInicio = horario.EntradaJue;
                            dia.HoraFinal = horario.SalidaJue;

                            if (horario.SalidaJue < horario.EntradaJue) dia.Transdia = true;
                            else dia.Transdia = false;

                            dia.IdHorarioLaboral = horario.IdHorarioLaboral;
                            dia.IdTurnoHorarioLaboral = horario.IdTurnoHorarioLaboral;

                            db.DiaHorarioLaboral.Add(dia);
                        }

                        if (horario.chbVie)
                        {
                            dia = new DiaHorarioLaboral();
                            dia.Dia = (short)DayOfWeek.Friday;
                            dia.HoraInicio = horario.EntradaVie;
                            dia.HoraFinal = horario.SalidaVie;

                            if (horario.SalidaVie < horario.EntradaVie) dia.Transdia = true;
                            else dia.Transdia = false;

                            dia.IdHorarioLaboral = horario.IdHorarioLaboral;
                            dia.IdTurnoHorarioLaboral = horario.IdTurnoHorarioLaboral;

                            db.DiaHorarioLaboral.Add(dia);
                        }

                        if (horario.chbSab)
                        {
                            dia = new DiaHorarioLaboral();
                            dia.Dia = (short)DayOfWeek.Saturday;
                            dia.HoraInicio = horario.EntradaSab;
                            dia.HoraFinal = horario.SalidaSab;

                            if (horario.SalidaSab < horario.EntradaSab) dia.Transdia = true;
                            else dia.Transdia = false;

                            dia.IdHorarioLaboral = horario.IdHorarioLaboral;
                            dia.IdTurnoHorarioLaboral = horario.IdTurnoHorarioLaboral;

                            db.DiaHorarioLaboral.Add(dia);
                        }

                        if (horario.chbDom)
                        {
                            dia = new DiaHorarioLaboral();
                            dia.Dia = (short)DayOfWeek.Sunday;
                            dia.HoraInicio = horario.EntradaDom;
                            dia.HoraFinal = horario.SalidaDom;

                            if (horario.SalidaDom < horario.EntradaDom) dia.Transdia = true;
                            else dia.Transdia = false;

                            dia.IdHorarioLaboral = horario.IdHorarioLaboral;
                            dia.IdTurnoHorarioLaboral = horario.IdTurnoHorarioLaboral;

                            db.DiaHorarioLaboral.Add(dia);
                        }

                        await db.SaveChangesAsync();

                        return RedirectToAction("HorariosProyecto", new { IdProyecto = horarioBD.IdProyecto });
                    }
                    catch (Exception)
                    {
                        ModelState.AddModelError("", "Ha ocurrido un error");
                        return View(turno);
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(horario.Nombre))
                        ModelState.AddModelError("", "Ingrese un nombre para el horario.");

                    if (!(horario.IdTurnoHorarioLaboral > 0))
                        ModelState.AddModelError("", "Seleccione un turno.");

                    ModelState.AddModelError("", "Ha ocurrido un error, asignar horarios a los días seleccionados.");
                    return View(turno);
                }
            }
            else
            {
                ModelState.AddModelError("", "No se ha encontrado el horario a modificar.");
                return View(turno);
            }

        }

        public async Task<ActionResult> DeleteHorario(int IdTurnoHorarioLaboral) {

            if (!(IdTurnoHorarioLaboral > 0))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TurnoHorarioLaboral t = await db.TurnoHorarioLaboral.FindAsync(IdTurnoHorarioLaboral);

            if (t == null)
            {
                return HttpNotFound();
            }

            return View(t);
        }



        [HttpPost, ActionName("DeleteHorario")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DelteHorarioConfirmed(int IdTurnoHorarioLaboral) {
            if (!(IdTurnoHorarioLaboral > 0))
            {
                return HttpNotFound();
            }
            TurnoHorarioLaboral turno = await db.TurnoHorarioLaboral.FindAsync(IdTurnoHorarioLaboral);
            if (turno != null)
            {
                HorarioLaboral horario = await db.HorarioLaboral.FindAsync(turno.IdHorarioLaboral);
                string IdProyecto = horario.IdProyecto;
                List<DiaHorarioLaboral> daysToDelete = await db.DiaHorarioLaboral.Where(x => x.IdHorarioLaboral == horario.IdHorarioLaboral && x.IdTurnoHorarioLaboral == turno.IdTurnoHorarioLaboral).ToListAsync();
                db.DiaHorarioLaboral.RemoveRange(daysToDelete);
                db.TurnoHorarioLaboral.Remove(turno);
                await db.SaveChangesAsync();

                turno = await db.TurnoHorarioLaboral.Where(x => x.IdHorarioLaboral == horario.IdHorarioLaboral).FirstOrDefaultAsync();
                if (turno == null)
                {
                    db.HorarioLaboral.Remove(horario);
                    await db.SaveChangesAsync();
                }

                return RedirectToAction("HorariosProyecto", new { IdProyecto = IdProyecto});
            }
            else
            {
                return HttpNotFound();
            }
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-SITIOHORARIO", P = 'D')]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteHorarios(string IdProyecto, int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                ModeloProyectos modeloProyecto = new ModeloProyectos();
                httpStatusCodeResult = base.Json(modeloProyecto.DelHorario(IdProyecto, id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        #region Turnos
        [HttpGet]
        public async Task<JsonResult> getTurnos(int IdHorarioLaboral)
        {
            List<TurnoHorarioLaboral> listaTurnos;
            if (IdHorarioLaboral > 0)
                listaTurnos = await db.TurnoHorarioLaboral.Where(x => x.IdHorarioLaboral == IdHorarioLaboral).ToListAsync();
            else
                listaTurnos = new List<TurnoHorarioLaboral>();

            List<Turno> turnos = new List<Turno>();
            foreach (TurnoHorarioLaboral turno in listaTurnos)
            {
                turnos.Add(new Turno(turno.IdTurnoHorarioLaboral, turno.Nombre));
            }

            return Json(turnos, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateTurno(string nombre, string IdProyecto, int IdHorarioLaboral = 0)
        {
            string result = "";

            if (ModelState.IsValid)
            {
                if (!string.IsNullOrEmpty(nombre))
                {
                    try
                    {
                        TurnoHorarioLaboral turno = await db.TurnoHorarioLaboral.Where(x => x.Nombre == nombre && x.IdHorarioLaboral == IdHorarioLaboral).FirstOrDefaultAsync();
                        if (turno == null)
                        {
                            turno = new TurnoHorarioLaboral();
                            turno.Nombre = nombre;

                            HorarioLaboral horario = await db.HorarioLaboral.FindAsync(IdHorarioLaboral);
                            if (horario != null) turno.IdHorarioLaboral = horario.IdHorarioLaboral;
                            else
                            {
                                horario = new HorarioLaboral();
                                horario.Nombre = "";
                                horario.IdProyecto = IdProyecto;

                                db.HorarioLaboral.Add(horario);

                                await db.SaveChangesAsync();

                                turno.IdHorarioLaboral = horario.IdHorarioLaboral;
                            }

                            db.TurnoHorarioLaboral.Add(turno);

                            await db.SaveChangesAsync();

                            result = "success," + horario.IdHorarioLaboral;
                        }
                        else
                        {
                            result = "duplicate";
                        }
                    }
                    catch (Exception)
                    {
                        result = "error";
                        throw;
                    }
                }
                else
                {
                    result = "empty";
                }
            }
            else result = "error";

            return Json(result);
        }

        [HttpGet]
        public async Task<JsonResult> EditTurno(int IdTurnoHorarioLaboral) {
            string result = "";
            if (!(IdTurnoHorarioLaboral > 0))
            {
                result = "NotExist";
            }

            TurnoHorarioLaboral turno = await db.TurnoHorarioLaboral.FindAsync(IdTurnoHorarioLaboral);
            result = "success," + turno.Nombre;

            return Json(result, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> UpdateTurno(int IdTurnoHorarioLaboral, int IdHorarioLaboral, string nombre) {
            string result = "";

            if (ModelState.IsValid)
            {
                if (!string.IsNullOrEmpty(nombre))
                {
                    try
                    {
                        TurnoHorarioLaboral turno;
                        turno = await db.TurnoHorarioLaboral.Where(x => x.Nombre == nombre 
                                                                    && x.IdHorarioLaboral == IdHorarioLaboral 
                                                                    && x.IdTurnoHorarioLaboral != IdTurnoHorarioLaboral)
                                                                    .FirstOrDefaultAsync();
                        if (turno == null)
                        {
                            turno = await db.TurnoHorarioLaboral.FindAsync(IdTurnoHorarioLaboral);
                            turno.Nombre = nombre;

                            await db.SaveChangesAsync();
                            result = "success";
                        }
                        else
                        {
                            result = "duplicate";
                        }

                    }
                    catch (Exception)
                    {
                        result = "error";
                        throw;
                    }
                }
                else
                {
                    result = "empty";
                }
            }


            return Json(result);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> DeleteTurno(int IdTurnoHorarioLaboral)
        {
            string result = "";
            if (!(IdTurnoHorarioLaboral > 0))
            {
                result = "NotExist";
            }

            TurnoHorarioLaboral turno = await db.TurnoHorarioLaboral.FindAsync(IdTurnoHorarioLaboral);
            db.TurnoHorarioLaboral.Remove(turno);
            await db.SaveChangesAsync();

            result = "success";

            return Json(result, JsonRequestBehavior.AllowGet);

        }



        #endregion





        #endregion


        #endregion

        //****************************************** 

        #region Crud Proyectos
        
        [Autorizador(Id = "ADMIN-PROYECTOS", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddProyecto(Proyecto p)
        {
            try
            {
                ModeloProyectos m = new ModeloProyectos();
                return Json(m.AddProyecto(p));
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        [Autorizador(Id = "ADMIN-PROYECTOS", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateProyecto(Proyecto c, string id)
        {
            try
            {
                ModeloProyectos m = new ModeloProyectos();
                return Json(m.UpdateProyecto(c, id));
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        [Autorizador(Id = "ADMIN-PROYECTOS", P = 'D', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteProyectos(string[] ids)
        {
            try
            {
                ModeloProyectos m = new ModeloProyectos();
                return Json(m.DeleteProyectos(ids));

            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        [Autorizador(Id = "ADMIN-PROYECTOS", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetProyectoById(string id)
        {
            try
            {
                ModeloProyectos m = new ModeloProyectos();
                return Json(m.GetProyectoById(id));

            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        [Autorizador(Id = "ADMIN-PROYECTOS", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResults(string Buscar, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "")
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
                StringDictionary stringDictionaries = new StringDictionary();
                foreach (string form in base.Request.Form)
                {
                    if (form.StartsWith("Params["))
                    {
                        stringDictionaries.Add(form.Replace("Params[", "").Replace("]", ""), base.Request.Form[form]);
                    }
                }
                ModeloProyectos modeloProyecto = new ModeloProyectos();
                PaginaResultados<ProyectoTableRow> paginaResultados = modeloProyecto.GetPaginaResultados(Buscar, stringDictionaries, page, pagesize, SortColumn, SortDirection, cookieDatum.IdEmpleado, cookieDatum.SysAdmin);
                paginaResultados.Columnas = Columnas.ToList<string>();
                paginaResultados.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_ProjectViewer", paginaResultados);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }



        #endregion

        [Autorizador(Id = "ADMIN-PROYECTOS-COSTOS", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResultsCostos(string IdProyecto, string Buscar, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "")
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
                ModeloProyectos modeloProyecto = new ModeloProyectos();
                PaginaResultados<CostoProyectoTableRow> paginaResultadosCostos = modeloProyecto.GetPaginaResultadosCostos(IdProyecto, Buscar, stringDictionaries, page, pagesize, SortColumn, SortDirection);
                paginaResultadosCostos.Columnas = Columnas.ToList<string>();
                paginaResultadosCostos.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_CostoProyectoList", paginaResultadosCostos);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-EMPLEAODS", P = 'R')]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResultsEmpleado(string IdProyecto, string Buscar, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "")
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
                ModeloProyectos modeloProyecto = new ModeloProyectos();
                PaginaResultados<EmpleadoTableRow> paginaResultadosEmpleado = modeloProyecto.GetPaginaResultadosEmpleado(IdProyecto, Buscar, stringDictionaries, page, pagesize, SortColumn, SortDirection);
                paginaResultadosEmpleado.Columnas = Columnas.ToList<string>();
                paginaResultadosEmpleado.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_ProyectoEmpleadosLista", paginaResultadosEmpleado);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-SITIOHORARIO", P = 'R')]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResultsHorarios(string IdProyecto, string Buscar, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "")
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
                ModeloProyectos modeloProyecto = new ModeloProyectos();
                PaginaResultados<HorarioLaboral> paginaResultadosHorario = modeloProyecto.GetPaginaResultadosHorario(IdProyecto, Buscar, stringDictionaries, page, pagesize, SortColumn, SortDirection);
                paginaResultadosHorario.Columnas = Columnas.ToList<string>();
                paginaResultadosHorario.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_SitioLaboralHorarioLista", paginaResultadosHorario);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-INVENTARIO", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResultsInventario(string IdProyecto, string Buscar, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "")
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
                ModeloProyectos modeloProyecto = new ModeloProyectos();
                PaginaResultados<CostoInvetarioTableRow> paginaResultadosInvetario = modeloProyecto.GetPaginaResultadosInvetario(IdProyecto, Buscar, stringDictionaries, page, pagesize, SortColumn, SortDirection);
                paginaResultadosInvetario.Columnas = Columnas.ToList<string>();
                paginaResultadosInvetario.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_InventarioProyectoList", paginaResultadosInvetario);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-PROD", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResultsMetaProduccion(string IdProyecto, string Buscar, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "")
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
                ModeloProyectos modeloProyecto = new ModeloProyectos();
                PaginaResultados<ModeloMetaProduccion> paginaResultadosMetaProduccion = modeloProyecto.GetPaginaResultadosMetaProduccion(IdProyecto, Buscar, stringDictionaries, page, pagesize, SortColumn, SortDirection);
                paginaResultadosMetaProduccion.Columnas = Columnas.ToList<string>();
                paginaResultadosMetaProduccion.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_MetaProduccionProyectoList", paginaResultadosMetaProduccion);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-NOMINA", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResultsNomina(string IdProyecto, string Buscar, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "")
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
                ModeloProyectos modeloProyecto = new ModeloProyectos();
                modeloProyecto.SetNominaDefault(IdProyecto);
                PaginaResultados<NominaTableRow> paginaResultadosCostoNomina = modeloProyecto.GetPaginaResultadosCostoNomina(IdProyecto, Buscar, stringDictionaries, page, pagesize, SortColumn, SortDirection);
                paginaResultadosCostoNomina.Columnas = Columnas.ToList<string>();
                paginaResultadosCostoNomina.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_NominaProyectoList", paginaResultadosCostoNomina);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-SITIOHORARIO", P = 'R')]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResultsSitios(string ProyectoId, string Buscar, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "")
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
                ModeloProyectos modeloProyecto = new ModeloProyectos();
                PaginaResultados<SitioTableRow> paginaResultadosSitios = modeloProyecto.GetPaginaResultadosSitios(ProyectoId, Buscar, stringDictionaries, page, pagesize, SortColumn, SortDirection);
                paginaResultadosSitios.Columnas = Columnas.ToList<string>();
                paginaResultadosSitios.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_SitioLaboralLista", paginaResultadosSitios);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-PROD", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResultsTipoLote(string IdProyecto, string Buscar, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "")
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
                ModeloProyectos modeloProyecto = new ModeloProyectos();
                PaginaResultados<TipoLote> paginaResultadosTipoLote = modeloProyecto.GetPaginaResultadosTipoLote(IdProyecto, Buscar, stringDictionaries, page, pagesize, SortColumn, SortDirection);
                paginaResultadosTipoLote.Columnas = Columnas.ToList<string>();
                paginaResultadosTipoLote.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_TiposLoteLista", paginaResultadosTipoLote);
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
                where (x.IdModuloSistema != "ADMIN-PROYECTOS" ? false : x.IdProyecto == value)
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



        [Autorizador(Id = "ADMIN-PROYECTOS-INVENTARIO", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ObtieneInventario(string ProyectoId, string CategoriaId)
        {
            ModeloProyectos modeloProyecto = new ModeloProyectos();
            return base.Json(modeloProyecto.ObtieneActivosCategoriaInventario(CategoriaId, ProyectoId));
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-COSTOS", P = 'D', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveCostos(int[] Ids)
        {
            ModeloProyectos modeloProyecto = new ModeloProyectos();
            CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            modeloProyecto.DelCostos(Ids);
            return base.Json(true);
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-INVENTARIO", P = 'D', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveInvetario(string ProyectoId, int[] Ids)
        {
            (new ModeloProyectos()).RemoveInventario(ProyectoId, Ids);
            return base.Json(true);
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-INVENTARIO", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateInvetario(CostoInvetarioTableRow model)
        {
            (new ModeloProyectos()).AddUpdateInventario(model);
            return base.Json(true);
        }


        [Autorizador(Id = "ADMIN-PROYECTOS-PROD", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateMetaProduccion(ModeloMetaProduccion model)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                ModeloProyectos modeloProyecto = new ModeloProyectos();
                httpStatusCodeResult = base.Json(modeloProyecto.UpdateMetaProduccion(model));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-PROYECTOS-NOMINA", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateNomina(CostoRolProyecto model)
        {
            ModeloProyectos modeloProyecto = new ModeloProyectos();
            modeloProyecto.SetCostoRolNomina(model.IdProyecto, model.IdRol, model.Costo, model.MonedaId, model.PeriodoPagoId);
            return base.Json(true);
        }
    }

    class Turno {
        private int _IdTurnoHorarioLaboral;

        public int IdTurnoHorarioLaboral
        {
            get { return _IdTurnoHorarioLaboral; }
            set { _IdTurnoHorarioLaboral = value; }
        }

        private string _Nombre;

        public string Nombre
        {
            get { return _Nombre; }
            set { _Nombre = value; }
        }

        public Turno() { }

        public Turno(int Id, string nombre) {
            _IdTurnoHorarioLaboral = Id;
            _Nombre = nombre;
        }

    }

    public class Horario
    {
        public int IdHorarioLaboral { get; set; }
        public string IdSitioLaboral { get; set; }
        public int IdTurnoHorarioLaboral { get; set; }
        public string Nombre{ get; set; }
        public bool chbLun { get; set; }
        public bool chbMar { get; set; }
        public bool chbMie { get; set; }
        public bool chbJue { get; set; }
        public bool chbVie { get; set; }
        public bool chbSab { get; set; }
        public bool chbDom { get; set; }

        public DateTime EntradaLun { get; set; }
        public DateTime SalidaLun { get; set; }

        public DateTime EntradaMar { get; set; }
        public DateTime SalidaMar { get; set; }

        public DateTime EntradaMie { get; set; }
        public DateTime SalidaMie { get; set; }

        public DateTime EntradaJue { get; set; }
        public DateTime SalidaJue { get; set; }

        public DateTime EntradaVie { get; set; }
        public DateTime SalidaVie { get; set; }

        public DateTime EntradaSab { get; set; }
        public DateTime SalidaSab { get; set; }

        public DateTime EntradaDom { get; set; }
        public DateTime SalidaDom { get; set; }

    }
}
