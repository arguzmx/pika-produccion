using Angle.Helpers;
using Angle.Models;
using ControlViewModel.Comunes;
using ControlViewModel.kpi;
using ControlViewModel.kpi.charting;
using ControlViewModel.kpi.ConfigModels;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.kpi.Controllers
{
    public class metasController : Controller
    {
        public metasController()
        {
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> TargetTrackingGlobalData(int Id, bool refresh = false)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
                Chart<WidgetKnob> avanceEtapa = await DashboardCache.GetAvanceEtapa(Id, value, refresh);
                httpStatusCodeResult = base.Json(avanceEtapa);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpGet]
        public async Task<ActionResult> TargetTrackingGlobalData(int Id)
        {
            string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string kPIName = DashboardCache.GetKPIName(Id, cookieDatum.IdEmpleado, value);
            Chart<WidgetKnob> avanceEtapa = await DashboardCache.GetAvanceEtapa(Id, null, false);
            Chart<WidgetKnob> chart = avanceEtapa;
            avanceEtapa = null;
            byte[] numArray = chart.Export(kPIName);
            string str = string.Concat(kPIName, ".xlsx");
            return this.File(numArray, "application/octet-stream", str);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TargetTrackingStepGlobalConfig(int Id, bool refresh = false)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
                KPIProduccionModel kPIProduccionModel = new KPIProduccionModel();
                httpStatusCodeResult = this.PartialView("_TargetTrackingStepGlobalConfig", kPIProduccionModel.GetTrackingStepGlobalConfigModel(value, Id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> TargetTrackingStepGlobalData(int Id, bool refresh = false)
        {
            ActionResult httpStatusCodeResult;
            string str;
            try
            {
                string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
                TrackingStepGlobalConfigModelSelection trackingStepGlobalConfigModelSelection = null;
                string str1 = HttpUtility.UrlDecode(base.Request.Form["data"]);
                if (str1 != "")
                {
                    refresh = true;
                    trackingStepGlobalConfigModelSelection = new TrackingStepGlobalConfigModelSelection();
                    string[] strArrays = str1.Split(new char[] { '&' });
                    for (int i = 0; i < (int)strArrays.Length; i++)
                    {
                        string str2 = strArrays[i];
                        string str3 = str2;
                        char[] chrArray = new char[] { '=' };
                        string str4 = str3.Split(chrArray)[0];
                        string str5 = str2;
                        char[] chrArray1 = new char[] { '=' };
                        string str6 = str5.Split(chrArray1)[1];
                        string str7 = str4;
                        char[] chrArray2 = new char[] { '-' };
                        string str8 = str7.Split(chrArray2)[0];
                        string str9 = str8;
                        if (str9 != null)
                        {
                            string str10 = str9;
                            if (str10 == "ColorEnProceso")
                            {
                                trackingStepGlobalConfigModelSelection.ColorEnProceso = str6;
                            }
                            else if (str10 == "ColorFinalizado")
                            {
                                trackingStepGlobalConfigModelSelection.ColorFinalizado = str6;
                            }
                            else if (str10 == "ColorPendiente")
                            {
                                trackingStepGlobalConfigModelSelection.ColorPendiente = str6;
                            }
                            else if (str10 == "SelectedMeta")
                            {
                                trackingStepGlobalConfigModelSelection.SelectedMeta = int.Parse(str6);
                            }
                            else if (str10 == "SelectedTipoLote")
                            {
                                trackingStepGlobalConfigModelSelection.SelectedTipoLote = str6;
                            }
                            else if (str10 == "etapa")
                            {
                                str = str4.Replace(string.Concat(str8, "-"), "");
                                trackingStepGlobalConfigModelSelection.SelectedEtapas.Add(str);
                            }
                            else if (str10 == "Selectedlote")
                            {
                                trackingStepGlobalConfigModelSelection.Selectedlote = int.Parse(str6);
                            }
                        }
                        str = null;
                        str9 = null;
                        str4 = null;
                        str6 = null;
                        str8 = null;
                        str2 = null;
                    }
                    strArrays = null;
                }
                Chart<Point> avanceMetaEtapa = await DashboardCache.GetAvanceMetaEtapa(Id, trackingStepGlobalConfigModelSelection, refresh);
                httpStatusCodeResult = base.Json(avanceMetaEtapa);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpGet]
        public async Task<ActionResult> TargetTrackingStepGlobalData(int Id)
        {
            Chart<Point> avanceMetaEtapa = await DashboardCache.GetAvanceMetaEtapa(Id, null, false);
            Chart<Point> chart = avanceMetaEtapa;
            avanceMetaEtapa = null;
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            string kPIName = DashboardCache.GetKPIName(Id, cookieDatum.IdEmpleado, value);
            byte[] numArray = chart.Export(kPIName);
            string str = string.Concat(kPIName, ".xlsx");
            return this.File(numArray, "application/octet-stream", str);
        }
    }
}