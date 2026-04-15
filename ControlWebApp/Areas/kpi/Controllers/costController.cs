using Angle.Helpers;
using Angle.Models;
using ControlViewModel.Comunes;
using ControlViewModel.kpi.charting;
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.kpi.Controllers
{
    public class CostController : Controller
    {
        public CostController()
        {
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> KPICurrencyResume(bool refresh = false)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
                await Task.Delay(1);
                httpStatusCodeResult = base.Json(DashboardCache.KPICurrencyResume(value, refresh));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpGet]
        public async Task<ActionResult> KPICurrencyResume(int Id)
        {
            string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string kPIName = DashboardCache.GetKPIName(Id, cookieDatum.IdEmpleado, value);
            Chart<WidgetIndicador> chart = DashboardCache.KPICurrencyResume(value, false);
            await Task.Delay(1);
            byte[] numArray = chart.Export(kPIName);
            string str = string.Concat(kPIName, ".xlsx");
            return this.File(numArray, "application/octet-stream", str);
        }
    }
}