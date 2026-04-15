using Angle.API.model;
using Angle.API.support;
using ControlViewModel.Login;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Angle.API
{


    [RoutePrefix("api/session")]
    public class APISessionController : ApiController
    {


        [Route("")]
        [HttpGet]
        // GET: api/APIiSession
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/APIiSession/5
        public string Get(int id)
        {
            return "value";
        }

        // POST: api/APIiSession
        public void Post([FromBody]string value)
        {
        }

        // PUT: api/APIiSession/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/APIiSession/5
        public void Delete(int id)
        {
        }






        // POST: api/APIiSession
        [Route("login", Name = "login")]
        [HttpPost]
        public IHttpActionResult Login([FromBody]APILogin values)
        {

            ControlDefiniciones.enums.ResultadoLogin resultado = ControlDefiniciones.enums.ResultadoLogin.ninguno;
            ModeloLogin helper = new ModeloLogin();
            resultado = helper.BuscaEmpleadoAPI(values.user, values.password);

            APILoginResponse resp = new APILoginResponse() { Token = "", Valid = false , UserName ="" , Message=""};

            switch (resultado)
            {
                case ControlDefiniciones.enums.ResultadoLogin.resultado_ok:
                    SesionPermanente sp = SesionesAPI.AddSession(new SesionPermanente()
                    {
                        Keep = values.keep,
                        DispositivoId = values.deviceid,
                        UserId = helper.EmpleadoLogin.IdEmpleado,
                        UserLogin = helper.EmpleadoLogin.IdUnico
                    });
                    resp.Valid = true;
                    resp.Token = sp.Token;
                    resp.UserName = helper.NombreCompletoEmpleado();
                    resp.UserId = helper.EmpleadoLogin.IdEmpleado;
                    break;

                case ControlDefiniciones.enums.ResultadoLogin.datos_incorrectos:
                    resp.Message = "El usuario o la contraseña no es válido";
                    break;

                case ControlDefiniciones.enums.ResultadoLogin.no_existe:
                    resp.Message = "El usuario no es válido";
                    break;

                case ControlDefiniciones.enums.ResultadoLogin.sin_proyecto:
                    resp.Message = "El usuario no está asignado a un proyecto";
                    break;

                default:
                    resp.Message = "Error desconocido";
                    break;

            }

             
            return  Json(resp);
        }


        // POST: api/APIiSession
        [Route("echo", Name = "echo")]
        [HttpGet]
        public IHttpActionResult echo()
        {
            ControlUtil.log.FileLog.Log("Echoing " + DateTime.Now.Ticks.ToString());
            return Json("done");
        }


    }
}
