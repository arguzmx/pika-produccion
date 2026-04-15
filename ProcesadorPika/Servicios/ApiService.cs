using ProcesadorPika.pika.api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProcesadorPika.Servicios
{
    public static class ApiService
    {
        private static pika.api.kioskSoapClient apcli = new pika.api.kioskSoapClient();

        public static List<string> Errors { get; set; } = new List<string>();
        private static pika.api.kioskSoapClient api = new pika.api.kioskSoapClient();
        private const string INVALID_SESSION = "Invalid sesssion";
        private const string NETWORK_FAILURE = "network failure";
        private const string IDPLUGINQA = "pikacapturadatosexpedientes";

        private const int MAX_ATTEMPTS = 3;


        public static List<DuplaKiosko> CapturasExistentes(int IdCaja)
        {
            int attempts = 1;

            while (attempts <= MAX_ATTEMPTS)
            {
                try
                {
                    List<DuplaKiosko> r = api.CapturasMetadatos(AppCache.CurrentToken, IdCaja).ToList();
                    return r;

                }
                catch (Exception ex)
                {
                    if (ex.ToString().IndexOf(INVALID_SESSION) > 0)
                    {
                        RefreshToken();
                    }
                    attempts++;
                }
            }

            throw new Exception(NETWORK_FAILURE);
        }

        public static List<DuplaKiosko> EliminarExpediente(int IdCaja)
        {
            int attempts = 1;

            while (attempts <= MAX_ATTEMPTS)
            {
                try
                {
                    List<DuplaKiosko> r = api.EliminarExpedientesCaja(IdCaja, 1, AppCache.CurrentToken).ToList();
                    return r;

                }
                catch (Exception ex)
                {
                    if (ex.ToString().IndexOf(INVALID_SESSION) > 0)
                    {
                        RefreshToken();
                    }
                    attempts++;
                }
            }

            throw new Exception(NETWORK_FAILURE);
        }

        public static List<DuplaKiosko> AdicionarExpediente(int IdCaja)
        {
            int attempts = 1;

            while (attempts <= MAX_ATTEMPTS)
            {
                try
                {
                    List<DuplaKiosko> r = api.InsertarExpedientesCaja(IdCaja, 1, AppCache.CurrentToken).ToList();
                    return r;

                }
                catch (Exception ex)
                {
                    if (ex.ToString().IndexOf(INVALID_SESSION) > 0)
                    {
                        RefreshToken();
                    }
                    attempts++;
                }
            }

            throw new Exception(NETWORK_FAILURE);
        }


        public static bool EstablecRutaCaja(int IdCaja, string Ruta) {
            int attempts = 1;

            while (attempts <= MAX_ATTEMPTS)
            {
                try
                {
                    bool r = api.EstablecRutaCaja(AppCache.CurrentToken, IdCaja, Ruta);
                   return r;
                   
                }
                catch (Exception ex)
                {
                    if (ex.ToString().IndexOf(INVALID_SESSION) > 0)
                    {
                        RefreshToken();
                    }
                    attempts++;
                }
            }

            throw new Exception(NETWORK_FAILURE);
        }

        public static EstadoFinalizacion FinalizaCaja(int IDcaja, string Etapa)
        {
            int attempts = 1;

            while (attempts <= MAX_ATTEMPTS)
            {
                try
                {
                    EstadoFinalizacion r = api.FinalizarProceso(IDcaja, "", Etapa, true,  "", AppCache.CurrentToken);
                    return r;
                }
                catch (Exception ex)
                {
                    if (ex.ToString().IndexOf(INVALID_SESSION) > 0)
                    {
                        RefreshToken();
                    }
                    attempts++;
                }
            }

            throw new Exception(NETWORK_FAILURE);
            

        }


        public static EstadoFinalizacion FinalizarProcesoPlugin(int IdCaja, string idempleado, string IdEtapaProceso, bool bypass,  int PluginInstaceId, int HistorialProcesoId, int EstadoActualId)
        {
            int attempts = 1;

            while (attempts <= MAX_ATTEMPTS)
            {
                try
                {
                    EstadoFinalizacion r = api.FinalizarProcesoPlugin(IdCaja, idempleado, IdEtapaProceso, true, IDPLUGINQA, PluginInstaceId, HistorialProcesoId, EstadoActualId, AppCache.CurrentToken);
                    return r;
                }
                catch (Exception ex)
                {
                    if (ex.ToString().IndexOf(INVALID_SESSION) > 0)
                    {
                        RefreshToken();
                    }
                    attempts++;
                }
            }

            throw new Exception(NETWORK_FAILURE);
            

        }



        public static bool EstablecEstadoCaja(int IdCaja, short estado) {
            int attempts = 1;

            while (attempts <= MAX_ATTEMPTS)
            {
                try
                {
                    bool r = api.EstablecEstadoCaja(AppCache.CurrentToken, IdCaja, estado);
                    return r;
                }
                catch (Exception ex)
                {
                    if (ex.ToString().IndexOf(INVALID_SESSION) > 0)
                    {
                        RefreshToken();
                    }
                    attempts++;
                }
            }

            throw new Exception(NETWORK_FAILURE);
        }

        public static EstadoFinalizacion FinalizarProceso(int IdCaja, string idempleado, string IdEtapaProceso, bool bypass)
        {


            int attempts = 1;

            while (attempts <= MAX_ATTEMPTS)
            {
                try
                {
                    EstadoFinalizacion r = api.FinalizarProceso(IdCaja, idempleado, IdEtapaProceso, true, IDPLUGINQA, AppCache.CurrentToken);
                    return r;
                }
                catch (Exception ex)
                {
                    if (ex.ToString().IndexOf(INVALID_SESSION) > 0)
                    {
                        RefreshToken();
                    }
                    attempts++;
                }
            }

            throw new Exception(NETWORK_FAILURE);

        }

        public static EstadoAsignacion AsignarProceso(int IdCaja, string idempleado, string IdEtapaProceso, bool bypass)
        {
            int attempts = 1;

            while (attempts <= MAX_ATTEMPTS)
            {
                try
                {
                    EstadoAsignacion r = api.AsignarProceso(IdCaja, idempleado, IdEtapaProceso, bypass, IDPLUGINQA, AppCache.CurrentToken);
                    return r;
                }
                catch (Exception ex)
                {
                    if (ex.ToString().IndexOf(INVALID_SESSION) > 0)
                    {
                        RefreshToken();
                    }
                    attempts++;
                }
            }

            throw new Exception(NETWORK_FAILURE);
        }

        public static AsignacionPlugin AsignarProcesoPlugin(int IdCaja, string idempleado, string IdEtapaProceso, bool bypass)
        {
            int attempts = 1;

            while (attempts <= MAX_ATTEMPTS)
            {
                try
                {
                    AsignacionPlugin r = api.AsignarProcesoPlugin(IdCaja, idempleado, IdEtapaProceso, bypass, IDPLUGINQA, AppCache.CurrentToken);
                    return r;
                }
                catch (Exception ex)
                {
                    if (ex.ToString().IndexOf(INVALID_SESSION) > 0)
                    {
                        RefreshToken();
                    }
                    attempts++;
                }
            }

            throw new Exception(NETWORK_FAILURE);
        }

        public static AsignacionPlugin ObtieneAsignacionPlugin(int IdCaja, string idempleado, string IdEtapaProceso, bool bypass)
        {
            int attempts = 1;

            while (attempts <= MAX_ATTEMPTS)
            {
                try
                {
                    AsignacionPlugin r = api.AsignacionActual(IdCaja, idempleado, IdEtapaProceso, bypass, IDPLUGINQA, AppCache.CurrentToken);


                    return r;
                }
                catch (Exception ex)
                {
                    if (ex.ToString().IndexOf(INVALID_SESSION) > 0)
                    {
                        RefreshToken();
                    }
                    attempts++;
                }
            }

            throw new Exception(NETWORK_FAILURE);
        }



        public static List<CajaAgente> GetCajasPlugin(string idproyecto, string idtipolote, int idlote, string idetapa, int Cantidad) {
            int attempts = 1;
            while (attempts <= MAX_ATTEMPTS)
            {
                try
                {
                    List<CajaAgente> r = apcli.GetCajasPlugin(idproyecto, idtipolote, idlote, AppCache.EmpleadoSesion.IdEmpleado, idetapa, AppCache.CurrentToken, Cantidad).ToList();
                
                    return r;
                }
                catch (Exception ex)
                {
                    if (ex.ToString().IndexOf(INVALID_SESSION) > 0)
                    {
                        RefreshToken();
                    }
                    attempts++;
                }
            }
            throw new Exception(NETWORK_FAILURE);
        }

        public static List<ExpedienteAgente> ObtieneExpedientesCaja(int IdCaja)
        {
            int attempts = 1;

            while (attempts <= MAX_ATTEMPTS)
            {
                try
                {
                    List<ExpedienteAgente> r = apcli.GetExpedientesCajasPlugin(IdCaja, AppCache.CurrentToken).ToList();

                    return r;

                }
                catch (Exception ex)
                {
                    if (ex.ToString().IndexOf(INVALID_SESSION) > 0)
                    {
                        RefreshToken();
                    }
                    attempts++;
                }
            }
            throw new Exception(NETWORK_FAILURE);
        }


        public static EstadoCaptura ActualizaIndiceExpedienteBulk(List<ActualizacionExpediente> expedientes, int IdCaja, int IdHistorial, int IdEstadoActual, int IdPlugin)
        {
            int attempts = 1;

            while (attempts <= MAX_ATTEMPTS)
            {
                try
                {
                    EstadoCaptura r = api.ActualizaIndiceExpedienteBulk(expedientes.ToArray(), IdCaja, IdHistorial, IdEstadoActual, IDPLUGINQA, IdPlugin , AppCache.CurrentToken);
                    return r;
                }
                catch (Exception ex)
                {
                    if (ex.ToString().IndexOf(INVALID_SESSION) > 0)
                    {
                        RefreshToken();
                    }
                    attempts++;
                }
            }

            throw new Exception(NETWORK_FAILURE);
        }




        public static List<DuplaKiosko> ObtieneLotes(string IdProyetco, string IdTipoLote)
        {
            int attempts = 1;
            if (AppCache.Lotes == null) {
                AppCache.Lotes = new List<ListaDuplas>();
            }

            ListaDuplas lote = AppCache.Lotes.Where(x => x.Id == IdProyetco && x.Name == IdTipoLote).SingleOrDefault();

            if (lote != null) {
                return lote.Items.ToList();
            }

            while (attempts <= MAX_ATTEMPTS)
            {
                try
                {
                    List<DuplaKiosko> r = apcli.LotesProyecto(IdTipoLote, IdProyetco, AppCache.CurrentToken).ToList();
                    lote = new ListaDuplas() { Id = IdProyetco, Name = IdTipoLote };
                    lote.Items = r.ToArray();

                    AppCache.Lotes.Add(lote) ;
                    return lote.Items.ToList();

                }
                catch (Exception ex)
                {
                    if (ex.ToString().IndexOf(INVALID_SESSION) > 0)
                    {
                        RefreshToken();
                    }
                    attempts++;
                }
            }
            throw new Exception(NETWORK_FAILURE);
        }

            public static List<ListaDuplas> ObtieneLotesQA() {
            int attempts = 1;
            AppCache.LotesQA = null;

            while (attempts <= MAX_ATTEMPTS)
            {
                try
                {
                    List<ListaDuplas> r = apcli.GetTipoLotesConPlugin(IDPLUGINQA, AppCache.CurrentToken).ToList();
                    AppCache.LotesQA = r;
                    return r;
                }
                catch (Exception ex)
                {
                    if (ex.ToString().IndexOf(INVALID_SESSION) > 0)
                    {
                        RefreshToken();
                    }
                    attempts++;
                }
            }
            throw new Exception(NETWORK_FAILURE);
        }

        public static List<DuplaKiosko> ProyectosEmpleado() {
            int attempts = 1;
            AppCache.EmpleadoProyectos = null;

            while (attempts <= MAX_ATTEMPTS)
            {
                try
                {
                    List<DuplaKiosko> r = apcli.GetProyectosUsuario(AppCache.EmpleadoSesion.IdEmpleado, AppCache.CurrentToken).ToList();
                    AppCache.EmpleadoProyectos = r;
                    return r;
                }
                catch (Exception ex)
                {
                    if (ex.ToString().IndexOf(INVALID_SESSION) > 0)
                    {
                        RefreshToken();
                    }
                    attempts++;
                }
            }
            throw new Exception(NETWORK_FAILURE);
        }

        public static EmpleadoProyecto ObtieneEmpleadoSession() {
            int attempts = 1;
            AppCache.EmpleadoSesion = null;
            while (attempts <= MAX_ATTEMPTS)
            {
                try
                {
                    EmpleadoProyecto r = apcli.GetEmpleadoBySession(AppCache.CurrentToken);
                    AppCache.EmpleadoSesion = r;
                    return r;

                }
                catch (Exception ex)
                {
                    if (ex.ToString().IndexOf(INVALID_SESSION) > 0)
                    {
                        RefreshToken();
                    }
                    attempts++;
                }
            }
            throw new Exception(NETWORK_FAILURE);
        }


        private static string RefreshToken()
        {
            return Login(AppCache.UserName, AppCache.UserPass);
        }


        public static string Login(string user, string pass)
        {
            AppCache.CurrentToken = "";
            //apcli.Endpoint.Address = new System.ServiceModel.EndpointAddress(url);

            Errors.Clear();
            string token = "";

            token = apcli.Login(user, pass);

            AppCache.CurrentToken = token;
            return token;


        }


    }
}
