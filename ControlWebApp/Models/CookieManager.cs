using ControlUtil.log;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Angle.Models
{


    public class CookieData {
        private string _IdEmpleado="";

        public string IdEmpleado
        {
            get { return _IdEmpleado; }
            set { _IdEmpleado = value; }
        }


        private string _Nombre="";

        public string Nombre
        {
            get { return _Nombre; }
            set { _Nombre = value; }
        }


        private string _Email="";

        public string Email
        {
            get { return _Email; }
            set { _Email = value; }
        }

        private bool _SysAdmin=false;

        public bool SysAdmin
        {
            get { return _SysAdmin; }
            set { _SysAdmin = value; }
        }



    }


    public class CookieManager
    {

        public static string USRCOOKIENAME = "sysarguz";
        public static string LOTECOOKIENAME = "tipoLoteCookie";
        public static string PROYECTOCOOKIE = "pikaProyecto"; 

        public static HttpCookie createUserCookie(CookieData data) {
            HttpCookie c = new HttpCookie(USRCOOKIENAME);

            string sysadm = "0";
            if (data.SysAdmin) {
                sysadm = "1";
            }

            c.Value = data.IdEmpleado + "|"
                                      + data.Nombre + "|"
                                      + ControlUtil.Secutity.RijndaelAlgorithm.Encrypt(data.Email
                                      + "|" + sysadm);
            return c;
        }

        public static HttpCookie createLoteCookie(string IdProyecto, string IdSitioLaboral, string IdTipoLote)
        {
            HttpCookie c = new HttpCookie(LOTECOOKIENAME);
            c.Value = IdProyecto + "|" + IdSitioLaboral + "," + IdTipoLote;
            return c;
        }

        public static string GetTipoLoteFromCookie(HttpCookie cookie) {

            if (cookie == null) {
                return "";
            }
            string data = cookie.Value;

            string[] valores = data.Split('|');

            //string IdProyecto = valores[0];
            //string IdSitiolaboral = valores[1];
            string IdTipoLote = valores[2];

            return IdTipoLote;
        }


        public static string GetProyectoFromCookie(HttpCookie cookie)
        {
            if (cookie == null)
            {
                return "";
            }
            string data = cookie.Value;
            string[] valores = data.Split('|');

            string IdProyecto = valores[0];
            //string IdSitiolaboral = valores[1];
            //string IdTipoLote = valores[2];

            return IdProyecto;
        }


        public static string GetSitioFromCookie(HttpCookie cookie)
        {

            if(cookie == null)
            {
                return "";
            }
            string data = cookie.Value;
            string[] valores = data.Split('|');

            //string IdProyecto = valores[0];
            string IdSitiolaboral = valores.Length > 1 ? valores[1] : "";
            //string IdTipoLote = valores[2];

            return IdSitiolaboral;
        }

        public static HttpCookie createProyectoCookie(string IdProyecto)
        {
            HttpCookie c = new HttpCookie(PROYECTOCOOKIE);
            c.Value = IdProyecto;
            return c;
        }

        public static Proyecto readProyectoCookie(string Id) {
            Proyecto p = null;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                p = db.Proyecto.Find(Id);
                db.Dispose();
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error readProyectoCookie: " + ex.ToString());
            }
            return p;
        }


        public static CookieData readUserCookie(string data, bool decrypt) {
            CookieData c = new CookieData();
            string decrypteds;
            List<string> raw = data.Split('|').ToList();
            List<string> decrypted;


            c.IdEmpleado = raw[0];
            c.Nombre = raw[1];
            if (decrypt)
            {
                
                decrypteds = ControlUtil.Secutity.RijndaelAlgorithm.Decrypt(raw[2]);
                decrypted = decrypteds.Split('|').ToList();
                c.Email = decrypted[0];
                if (decrypted[1] == "1")
                {
                    c.SysAdmin = true;
                }
                else
                {
                    c.SysAdmin = false;
                }
            }
            
            return c;

        }

    }

    public class UserInfo {


    }
}