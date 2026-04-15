using Angle.API.filters;
using Angle.API.model;
using Angle.Helpers;
using ControlDefiniciones.Constantes;
using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.API;
using ControlViewModel.API.dtos;
using ControlViewModel.API.request;
using ControlViewModel.Publica;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace Angle.API
{

    [TokenAuthenticationFilter]
    [RoutePrefix("api/project")]
    public class APIProjectController : ApiController
    {


        public APIProjectController() {
          
        }

        //public async Task<DTOResultadoOperacionBase> (int IdCaja, string IdEtapa, int TipoDefectoId)
        
        // POST: api/APIiSession
        [Route("defectocaja", Name = "defectocaja")]
        [HttpPost]
        [ResponseType(typeof(DTOResultadoOperacionBase))]
        public async Task<IHttpActionResult> CreaDefectoDesdeCaja([FromBody]POSTDefectoCaja defecto)
        {
            SesionPermanente sp = (SesionPermanente)Request.Properties["session"];
            APIProyectos api = new APIProyectos(sp);

            DTOResultadoOperacionBase result = await api.CreaDefectoDesdeCaja(defecto.IdCaja, defecto.IdEtapa, defecto.TipoDefectoId, sp.UserId);

            return Ok(result);
        }


        // POST: api/APIiSession
        [Route("defectofull", Name = "defectofull")]
        [HttpPost]
        [ResponseType(typeof(DTOResultadoOperacionBase))]
        public async Task<IHttpActionResult> CreaDefectoFull([FromBody]POSTDefectoFull defecto)
        {
            SesionPermanente sp = (SesionPermanente)Request.Properties["session"];
            APIProyectos api = new APIProyectos(sp);
            defecto.IdReportadoPor = sp.UserId;
            DTOResultadoOperacionBase result = await api.CreaDefectoFull(defecto);

            return Ok(result);
        }

        // POST: api/APIiSession
        [Route("asistencia", Name = "asistencia")]
        [HttpPost]
        [ResponseType(typeof(APIEventoAsistenciaResponse))]
        public async Task<IHttpActionResult> Asistencia([FromBody]APIEventoAsistencia evento)
        {
            SesionPermanente sp = (SesionPermanente)Request.Properties["session"];
            APIProyectos api = new APIProyectos(sp);

            ModeloAsistencia modelo = new ModeloAsistencia();
            ResultadoAsistencia result = ResultadoAsistencia.invalido;
            double tolerancia = 10;
            double tiempoSalida = 10;

            double.TryParse( SystemCache.GetConfigValue(ConstantesConfiguracion.TOLERANCIA) , out tolerancia);
            double.TryParse(SystemCache.GetConfigValue(ConstantesConfiguracion.TIEMPOSALIDA), out tiempoSalida);

            result = await api.APIRegistrarAsistencia(tolerancia, tiempoSalida,  
                evento.ProyectoId , evento.SitioLaboralId ,  evento.Entrada );

            APIEventoAsistenciaResponse r = new APIEventoAsistenciaResponse()
            {
                Error = api.Ultimoerror,
                Fecha = api.HoraEvento,
                Resultado = (short)result.GetHashCode()
            };

            return Ok(r);
        }


        [Route("info", Name = "info")]
        [HttpGet]
        [ResponseType(typeof(DTOInfoProyecto))]
        public async Task<IHttpActionResult> GetInfoProyecto([FromUri]string id)
        {
            FileLog.Log("Ingreso");
            SesionPermanente sp = (SesionPermanente)Request.Properties["session"];
            APIProyectos api = new APIProyectos(sp);

            DTOInfoProyecto info = await Task.Run(() => api.APIProyectoInfo(id));

            FileLog.Log(info.Empleados.Count.ToString());
            if (info == null)
            {
                return InternalServerError(new Exception(api.UltimoError));
            }

            return Ok(info);
        }


        #region Carga trabajo empleados

         [Route("cajasabiertas", Name = "cajasabiertas")]
        [HttpGet]
        [ResponseType(typeof(List<DTOHPCajaUsuario>))]
        public async Task<IHttpActionResult> ObtieneCajasAbiertasUsuario([FromUri]string name="")
        {
            FileLog.Log("cajasabiertas");
            SesionPermanente sp = (SesionPermanente)Request.Properties["session"];
            APIProyectos api = new APIProyectos(sp);

            List<DTOHPCajaUsuario> list = await Task.Run(() => api.ObtieneCajasAbiertasUsuario(sp.UserId, name));

            FileLog.Log(list.Count.ToString());
            if (list == null)
            {
                return InternalServerError(new Exception(api.UltimoError));
            }

            return Ok(list);
        }



       


        [Route("caja", Name = "caja")]
        [HttpGet]
        [ResponseType(typeof(DTODetalleCaja))]
        public async Task<IHttpActionResult> ObtieneCaja([FromUri]int IdCaja)
        {
            FileLog.Log("detalle caja");
            SesionPermanente sp = (SesionPermanente)Request.Properties["session"];
            APIProyectos api = new APIProyectos(sp);

            DTODetalleCaja caja = await Task.Run(() => api.DetalleCaja(IdCaja));
          
            if (caja == null)
            {
                return InternalServerError(new Exception(api.UltimoError));
            }

            FileLog.Log(caja.CodigoInterno);
            return Ok(caja);
        }


        [Route("cajas", Name = "cajas")]
        [HttpPost]
        [ResponseType(typeof(List<DTOCaja>))]
        public async Task<IHttpActionResult> ObtieneCajas([FromBody] POSTBuscarCaja buscar)
        {
            FileLog.Log("cajas");
            SesionPermanente sp = (SesionPermanente)Request.Properties["session"];
            APIProyectos api = new APIProyectos(sp);

            List<DTOCaja> list = await Task.Run(() => api.BuscarCajas(buscar));

            FileLog.Log(list.Count.ToString());
            if (list == null)
            {
                return InternalServerError(new Exception(api.UltimoError));
            }

            return Ok(list);
        }


        [Route("fincajaedo", Name = "fincajaedo")]
        [HttpPost]
        [ResponseType(typeof(EstadoFinalizacion))]
        public async Task<IHttpActionResult> FinalizarCajaIdestado([FromUri] int Id)
        {
            FileLog.Log($"Finalizar {Id}");
            SesionPermanente sp = (SesionPermanente)Request.Properties["session"];
            APIProyectos api = new APIProyectos(sp);

            EstadoFinalizacion estado = await Task.Run(() => api.FinalizarCajaPorIdestado(Id));

            return Ok(estado);
        }

        [Route("estadisticaempleado", Name = "estadisticaempleado")]
        [HttpPost]
        [ResponseType(typeof(List<DTOEstadisticaBasica>))]
        public async Task<IHttpActionResult> EstadisticaEmpleado([FromBody] POSTEstadisticaEmpleado data)
        {
            FileLog.Log($"POSTEstadisticaEmpleado {data.IdEmpleado} { data.Dias}");
            SesionPermanente sp = (SesionPermanente)Request.Properties["session"];
            APIProyectos api = new APIProyectos(sp);

            List<DTOEstadisticaBasica> estado = await Task.Run(() => api.EstadisticaEmpleado(data.IdEmpleado,  data.Dias, true));

            return Ok(estado);
        }

        #endregion




        [Route("sitios", Name = "sitios")]
        [HttpGet]
        [ResponseType(typeof(List<DTOSitioLaboral>))]
        public async Task<IHttpActionResult> GetSitios()
        {
        
            SesionPermanente sp = (SesionPermanente)Request.Properties["session"];
            APIProyectos api = new APIProyectos(sp);

            Task<List<DTOSitioLaboral>> task = Task.Factory.StartNew(() => api.ObtieneSitiosLaborales(false));
            await task;

            if (task.Result == null) {
                return InternalServerError(new Exception(api.UltimoError));
            }

            return Ok(task.Result);
        }



        [Route("")]
        [HttpGet]
        [ResponseType(typeof(List<DTOProyecto>))]
        public async Task<IHttpActionResult> Get()
        {
            SesionPermanente sp = (SesionPermanente)Request.Properties["session"];
            APIProyectos api = new APIProyectos(sp);

            Task<List<DTOProyecto>> task = Task.Factory.StartNew(() => api.ObtieneProyectos(false));
            await task;

            if (task.Result == null) {
                return InternalServerError(new Exception(api.UltimoError));
            }

            return Ok(task.Result);
        }

    }
}
