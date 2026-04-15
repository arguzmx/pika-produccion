using Angle.Models;
using ControlViewModel.Login;
using System;
using System.Web;
using System.Web.Mvc;

namespace Angle.Controllers
{
    public class ProfileController : Controller
    {
        public ProfileController()
        {
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult chpass(string a, string n)
        {
            ActionResult httpStatusCodeResult;
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            ModeloLogin modeloLogin = new ModeloLogin();
            string str = modeloLogin.CambiarContrasena(cookieDatum.IdEmpleado, a, n);
            if (str != "")
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, str);
            }
            else
            {
                httpStatusCodeResult = base.Json(true);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetAvatar()
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            ModeloLogin modeloLogin = new ModeloLogin();
            return base.Content(modeloLogin.GetAvatar(cookieDatum.IdEmpleado));
        }

        public ActionResult Index()
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            ModeloLogin modeloLogin = new ModeloLogin();
            return base.View(modeloLogin.EmpleadoById(cookieDatum.IdEmpleado));
        }
    }
}