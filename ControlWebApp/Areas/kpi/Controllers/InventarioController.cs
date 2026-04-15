using Angle.Helpers;
using Angle.Models;
using ControlUtil.log;
using ControlViewModel.kpi.charting;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.kpi.Controllers
{
    public class InventarioController : Controller
    {
        public InventarioController()
        {
        }

        public ActionResult Index()
        {
            return base.View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> resumeninventariocajas(int Id, bool refresh = false)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
                Chart<List<Point>> chart = await DashboardCache.resumeninventariocajas(Id, value, refresh);
                httpStatusCodeResult = base.Json(chart);
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(exception.ToString());
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpGet]
        public async Task<ActionResult> resumeninventariocajas(int Id)
        {
            string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            Chart<Point> chart = await DashboardCache.OperacionesUnitarias(Id, value, null, false);
            Chart<Point> chart1 = chart;
            chart = null;
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string kPIName = DashboardCache.GetKPIName(Id, cookieDatum.IdEmpleado, value);
            byte[] numArray = chart1.Export(kPIName);
            string str = string.Concat(kPIName, ".xlsx");
            return this.File(numArray, "application/octet-stream", str);
        }
    }
}