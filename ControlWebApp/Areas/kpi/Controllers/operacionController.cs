using Angle.Helpers;
using Angle.Models;
using ControlUtil.log;
using ControlViewModel.kpi;
using ControlViewModel.kpi.ConfigModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.kpi.Controllers
{
    public class operacionController : Controller
    {
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult OperacionesUnitariasConfig(int Id, bool refresh = false)
        {
            try
            {
                string idproyecto = Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
                KPIProduccionModel m = new KPIProduccionModel();
                return PartialView("_OperacionesUnitariasConfig", m.GetOperacionesUnitariasConfigModel(idproyecto, Id));

            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> OperacionesUnitarias(int Id, bool refresh = false)
        {
            try
            {
                OperacionesUnitariasConfigModel model = null;
                string data = HttpUtility.UrlDecode(Request.Form["data"]);
                if (data != "")
                {

                    FileLog.Log("Data");

                    CultureInfo MyCultureInfo = new CultureInfo("es-MX");
                    model = new OperacionesUnitariasConfigModel();
                    foreach (string par in data.Split('&'))
                    {

                        string key = par.Split('=')[0];
                        string val = par.Split('=')[1];
                        switch (key)
                        {

                            case "Start":
                                FileLog.Log($"start {val}");
                                model.Start = DateTime.Parse(val, MyCultureInfo);
                                break;

                            case "End":
                                FileLog.Log($"end {val}");
                                model.End = DateTime.Parse(val, MyCultureInfo);
                                break;

                            default:
                                if (key.StartsWith("check-"))
                                {

                                    key = key.Replace("check-", "");
                                    foreach (string x in data.Split('&'))
                                    {
                                        if (x.StartsWith($"item-{key}"))
                                        {
                                            string color = x.Split('=')[1];
                                            FileLog.Log($"serie {color} {key}");
                                            model.Series.Add(new SerieUI() { Color = color, Id = key, Label = "", Visible = true });
                                        }
                                    }
                                }

                                break;

                        }

                    }
                }


                string idproyecto = Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;

                return Json(await DashboardCache.OperacionesUnitarias(Id, idproyecto, model, refresh));

            }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString());
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult> OperacionesUnitarias(int Id)
        {
            string IdProyecto = Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;

            var result = await DashboardCache.OperacionesUnitarias(Id, IdProyecto, null, false);
            var cookie = CookieManager.readUserCookie(Request.Cookies[CookieManager.USRCOOKIENAME].Value, false);

            string name = DashboardCache.GetKPIName(Id, cookie.IdEmpleado, IdProyecto);

            byte[] fileBytes = result.Export(name);
            string fileName = $"{name}.xlsx";
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);

        }

    }
}