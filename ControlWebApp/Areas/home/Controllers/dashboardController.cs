using Angle.Helpers;
using Angle.Models;
using ControlViewModel.dashboard;
using ControlViewModel.kpi.Tables;
using ControlViewModel.Login;
using DBModelSQL.DataModel.kpi;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.home.Controllers
{
    public class dashboardController : Controller
    {
        public dashboardController()
        {
        }

        [Autorizador(Id = "OPERACION-DASHBOARD", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddKPIWidget(string Title, string Id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
                string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
                DashboardViewModel dashboardViewModel = new DashboardViewModel();
                UserDashboardKPI userDashboardKPI = await dashboardViewModel.CreateUserDashboardKPI(cookieDatum.IdEmpleado, value, Id, Title);
                UserDashboardKPI userDashboardKPI1 = userDashboardKPI;
                userDashboardKPI = null;
                DashboardCache.ClearUserKPIs(cookieDatum.IdEmpleado, value);
                httpStatusCodeResult = base.Json(dashboardViewModel.GetUserKPIById(userDashboardKPI1.Id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        public ActionResult changeValue(string IdProyecto, string IdSitioLaboral, string IdTipoLote)
        {
            base.Response.Cookies.Remove(CookieManager.LOTECOOKIENAME);
            base.Response.Cookies.Add(CookieManager.createLoteCookie(IdProyecto, IdSitioLaboral, IdTipoLote));
            ActionResult action = base.RedirectToAction("Index", "dashboard", new { IdProyecto = IdProyecto });
            return action;
        }

        private List<Dictionary<string, object>> getFakes4a()
        {
            List<Dictionary<string, object>> dictionaries = new List<Dictionary<string, object>>();
            List<FakeData> fakeDatas = new List<FakeData>();
            List<string> strs = new List<string>()
            {
                "Lote 0000000001 - FGJ Robo Vehiculos 4a Fase",
                "Lote 0000000002 - FGJ Robo Vehiculos 4a Fase",
                "Lote 0000000003 - FGJ Robo Vehiculos 4a Fase",
                "Lote 0000000004 - FGJ Robo Vehiculos 4a Fase",
                "Lote 0000000005 - FGJ Robo Vehiculos 4a Fase",
                "Lote 0000000006 - FGJ Robo Vehiculos 4a Fase",
                "Lote 0000000007 - FGJ Robo Vehiculos 4a Fase",
                "Lote 0000000008 - FGJ Robo Vehiculos 4a Fase",
                "Lote 0000000009 - FGJ Robo Vehiculos 4a Fase",
                "Lote 0000000010 - FGJ Robo Vehiculos 4a Fase",
                "Lote 0000000011 - FGJ Robo Vehiculos 4a Fase",
                "Lote 0000000012 - FGJ Robo Vehiculos 4a Fase",
                "Lote 0000000013 - FGJ Robo Vehiculos 4a Fase",
                "Lote 0000000014 - FGJ Robo Vehiculos 4a Fase",
                "Lote 0000000015 - FGJ Robo Vehiculos 4a Fase",
                "Lote 0000000016 - FGJ Robo Vehiculos 4a Fase",
                "Lote 0000000017 - FGJ Robo Vehiculos 4a Fase",
                "Lote 0000000018 - FGJ Robo Vehiculos 4a Fase"
            };


            List<int> nums = new List<int>()
            {
                50,
                65,
                149,
                148,
                66,
                101,
                47,
                34,
                72,
                31,
                9,
                62,
                56,
                28,
                50,
                14,
                90,
                101
            };
            List<int> nums1 = new List<int>()
            {
                406514,
                531175,
                1217617,
                1209445,
                539347,
                1184929,
                400424,
                439042,
                929736,
                400303,
                116217,
                800606,
                723128,
                361564,
                645650,
                180782,
                1162170,
                1304213
            };
            List<int> nums2 = new List<int>()
            {
                8218,
                12284,
                28329,
                20752,
                8232,
                15715,
                6959,
                3615,
                10000,
                632,
                2242,
                9703,
                7953,
                3542,
                5600,
                2045,
                13167,
                7560
            };
            for (int i = 0; i < strs.Count; i++)
            {
                for (int j = 0; j < nums[i]; j++)
                {
                    if (j != 0)
                    {
                        Dictionary<string, object> strs1 = new Dictionary<string, object>()
                        {
                            { "Cajas", 200000 + j },
                            { "Expedientes", 0 },
                            { "Lote", strs[i] },
                            { "Meta", "FGJ Robo Vehiculos 4a Fase" },
                            { "Paginas", 0 }
                        };
                        dictionaries.Add(strs1);
                    }
                    else
                    {
                        Dictionary<string, object> strs2 = new Dictionary<string, object>()
                        {
                            { "Cajas", nums[i] },
                            { "Expedientes", nums2[i] },
                            { "Lote", strs[i] },
                            { "Meta", "Entrega 01" },
                            { "Paginas", nums1[i] }
                        };
                        dictionaries.Add(strs2);
                    }
                }
            }
            return dictionaries;
        }

        private List<Dictionary<string, object>> getFakes5a()
        {
            List<Dictionary<string, object>> dictionaries = new List<Dictionary<string, object>>();
            List<FakeData> fakeDatas = new List<FakeData>();
            List<string> strs = new List<string>()
            {
                "Lote 0000000001 -  FGJ Homicidios 5a Fase",
                "Lote 0000000002 -  FGJ Homicidios 5a Fase",
                "Lote 0000000003 -  FGJ Homicidios 5a Fase",
                "Lote 0000000004 -  FGJ Homicidios 5a Fase",
                "Lote 0000000005 -  FGJ Homicidios 5a Fase",
                "Lote 0000000006 -  FGJ Homicidios 5a Fase"
            };
            List<int> nums = new List<int>()
            {
                136,
                43,
                158,
                62,
                29,
                56
            };
            List<int> nums1 = new List<int>()
            {
                1767592,
                558871,
                2053526,
                805814,
                376913,
                727832
            };
            List<int> nums2 = new List<int>()
            {
                2168,
                1721,
                4202,
                1323,
                1096,
                1900
            };
            for (int i = 0; i < strs.Count; i++)
            {
                for (int j = 0; j < nums[i]; j++)
                {
                    if (j != 0)
                    {
                        Dictionary<string, object> strs1 = new Dictionary<string, object>()
                        {
                            { "Cajas", 200000 + j },
                            { "Expedientes", 0 },
                            { "Lote", strs[i] },
                            { "Meta", "Entrega 01" },
                            { "Paginas", 0 }
                        };
                        dictionaries.Add(strs1);
                    }
                    else
                    {
                        Dictionary<string, object> strs2 = new Dictionary<string, object>()
                        {
                            { "Cajas", nums[i] },
                            { "Expedientes", nums2[i] },
                            { "Lote", strs[i] },
                            { "Meta", "Entrega 01" },
                            { "Paginas", nums1[i] }
                        };
                        dictionaries.Add(strs2);
                    }
                }
            }
            return dictionaries;
        }

        [Autorizador(Id = "OPERACION-DASHBOARD", P = 'R')]
        [HttpGet]
        public ActionResult GetKPIMenu()
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
                string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
                httpStatusCodeResult = this.PartialView("_MenuKPISelector", DashboardCache.GetKPIMenu());
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-DASHBOARD", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetUserKPIs()
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
                string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
                List<UserDashboardKPI> userKPIs = DashboardCache.GetUserKPIs(cookieDatum.IdEmpleado, value);
                foreach (UserDashboardKPI userKPI in userKPIs)
                {
                    userKPI.Indicator.SQLQuery = "";
                }
                httpStatusCodeResult = base.Json(userKPIs);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-DASHBOARD", P = 'R')]
        public ActionResult Index(string IdProyecto = "", string IdSitioLaboral = "", string IdTipoLote = "")
        {
            string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            PermisosAcceso permisosAcceso = null;
            permisosAcceso = (!cookieDatum.SysAdmin ? (
                from x in UserCache.GetUser(cookieDatum.IdEmpleado).Permisos
                where (x.IdModuloSistema != "OPERACION-DASHBOARD" ? false : x.IdProyecto == value)
                select x).First<PermisosAcceso>() : new PermisosAcceso()
                {
                    Administrar = true,
                    Eliminacion = true,
                    Escritura = true,
                    Lectura = true,
                    IdProyecto = "*",
                    IdModuloSistema = "*"
                });
            IdProyecto = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            string str = "";
            string str1 = "";
            base.ViewData["hdnIdProyecto"] = IdProyecto;
            base.ViewData["hdnIdSitioLaboral"] = str;
            base.ViewData["hdnIdTipoLote"] = str1;
            base.ViewData["menuOpNotCollapsed"] = "notCollapsed";
            ((dynamic)base.ViewBag).P = permisosAcceso;
            DashboardViewModel dashboardViewModel = new DashboardViewModel();
            ((dynamic)base.ViewBag).UserItems = dashboardViewModel.GetUserKPIs(cookieDatum.IdEmpleado, IdProyecto);
            return base.View(dashboardViewModel.GetKPITYpes());
        }

        [Autorizador(Id = "OPERACION-DASHBOARD", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult KPITypes(string IdRol = "", string IdProyecto = "")
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = base.Json((new DashboardViewModel()).GetKPITYpes());
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-DASHBOARD", P = 'R', IsAjax = true)]
        [HttpGet]
        public async Task<ActionResult> Pivot(int Id, [ModelBinder(typeof(JqGridModelBinder))] PageQuery model)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
                string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
                StringDictionary stringDictionaries = new StringDictionary()
                {
                    { "idempleado", cookieDatum.IdEmpleado },
                    { "idproyecto", value }
                };
                await Task.Delay(1);
                TablePage pIPivot = DashboardCache.GetPIPivot(Id, stringDictionaries, model);
                if (ConfigurationManager.AppSettings["fakedata"] == "1")
                {
                    string str = value;
                    if (str != null)
                    {
                        string str1 = str;
                        if (str1 == "1ad71d34-7154-4705-b9ba-a622dbcfec6f")
                        {
                            pIPivot.rows.Clear();
                            pIPivot.rows = this.getFakes4a();
                            httpStatusCodeResult = base.Json(pIPivot, JsonRequestBehavior.AllowGet);
                            return httpStatusCodeResult;
                        }
                        else if (str1 == "e3aae926-e648-426c-a1fa-99f3a47e2a65")
                        {
                            pIPivot.rows.Clear();
                            pIPivot.rows = this.getFakes5a();
                            httpStatusCodeResult = base.Json(pIPivot, JsonRequestBehavior.AllowGet);
                            return httpStatusCodeResult;
                        }
                        else if (str1 == null || str1.Length != 0)
                        {
                        }
                    }
                    str = null;
                }
                httpStatusCodeResult = base.Json(pIPivot, JsonRequestBehavior.AllowGet);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(HttpStatusCode.InternalServerError, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-DASHBOARD", P = 'D', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveUserKPI(int Id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
                string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
                DashboardViewModel dashboardViewModel = new DashboardViewModel();
                DashboardCache.ClearUserKPIs(cookieDatum.IdEmpleado, value);
                httpStatusCodeResult = base.Json(dashboardViewModel.RemoveUserKPI(Id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-DASHBOARD", P = 'R', IsAjax = true)]
        [HttpGet]
        public async Task<ActionResult> Table(int Id, [ModelBinder(typeof(JqGridModelBinder))] PageQuery model)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
                string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
                StringDictionary stringDictionaries = new StringDictionary()
                {
                    { "idempleado", cookieDatum.IdEmpleado },
                    { "idproyecto", value }
                };
                TablePage pITable = DashboardCache.GetPITable(Id, model, stringDictionaries);
                await Task.Delay(1);
                httpStatusCodeResult = base.Json(pITable, JsonRequestBehavior.AllowGet);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(HttpStatusCode.InternalServerError, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-DASHBOARD", P = 'R', IsAjax = true)]
        [HttpGet]
        public async Task<ActionResult> TableDef(int Id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
                string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
                StringDictionary stringDictionaries = new StringDictionary()
                {
                    { "idempleado", cookieDatum.IdEmpleado },
                    { "idproyecto", value }
                };
                TableDefinition kPITableDef = DashboardCache.GetKPITableDef(Id, stringDictionaries);
                await Task.Delay(1);
                httpStatusCodeResult = base.Json(kPITableDef, JsonRequestBehavior.AllowGet);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(HttpStatusCode.InternalServerError, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-DASHBOARD", P = 'R', IsAjax = true)]
        [HttpGet]
        public async Task<ActionResult> TableExport(int Id, [ModelBinder(typeof(JqGridModelBinder))] PageQuery model)
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            string kPIName = DashboardCache.GetKPIName(Id, cookieDatum.IdEmpleado, value);
            StringDictionary stringDictionaries = new StringDictionary()
            {
                { "idempleado", cookieDatum.IdEmpleado },
                { "idproyecto", value }
            };
            await Task.Delay(1);
            byte[] pITableData = DashboardCache.GetPITableData(Id, model, stringDictionaries);
            string str = string.Concat(kPIName, ".xlsx");
            return this.File(pITableData, "application/octet-stream", str);
        }

        [Autorizador(Id = "OPERACION-DASHBOARD", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdatePanelLocation(PanelLocation[] locations)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
                string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
                DashboardCache.ClearUserKPIs(cookieDatum.IdEmpleado, value);
                (new DashboardViewModel()).UpdatePanelLocation(locations, cookieDatum.IdEmpleado, value);
                httpStatusCodeResult = base.Json(true);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }
    }
}