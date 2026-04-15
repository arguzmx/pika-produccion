using Angle.API.support;
using ControlUtil.log;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Angle.API.filters
{

    public class TokenAuthenticationFilter : AuthorizationFilterAttribute
    {
        private const string STOKEN = "t";
        private const string DEVID = "d";

        /// <summary>
        /// read requested header and validated
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnAuthorization(HttpActionContext actionContext)
        {

            SesionPermanente tokenValido = ValidaSession(actionContext);

            if (tokenValido==null)
            {
                actionContext.Response = new HttpResponseMessage(HttpStatusCode.Unauthorized);
                return;

            } else {
                actionContext.Request.Properties.Add("session", tokenValido);
            }
            base.OnAuthorization(actionContext);
        }

        /// <summary>
        /// retrive header detail from the request 
        /// </summary>
        /// <param name="actionContext"></param>
        /// <returns></returns>
        private SesionPermanente ValidaSession(HttpActionContext actionContext)
        {
            FileLog.Log($"Validando");
            var re = actionContext.Request;
            var headers = re.Headers;
            string token="";
            string devid = "";
            if (headers.Contains(STOKEN))
            {
                FileLog.Log($"TOKEN OK");
                token = headers.GetValues(STOKEN).First();
            }

            if (headers.Contains(DEVID))
            {
                FileLog.Log($"DEVIDOK");
                devid = headers.GetValues(DEVID).First();
            }

            if ((devid == "") || (token == "")) {
                FileLog.Log($"ERROR VLORES");
                return null;
            }

            return SesionesAPI.ValidaToken(devid, token);

        }
    }

}