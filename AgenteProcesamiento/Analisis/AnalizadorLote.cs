using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AgenteProcesamiento.RemotoAgente;
using ControlUtil.log;

namespace AgenteProcesamiento.Analisis
{
    public class AnalizadorLote
    {
        public AnalizadorLote()
        {
            _Token = "";
        }

        private string _Token;
     
        public string Token
        {
            get { return _Token; }
            set { _Token= value; }
        }


        private ProcesoAgenteSoapClient r = new ProcesoAgenteSoapClient();

        public ExpedienteAgente CreaExpediente(long IdCaja, string Codigo) {
            return r.CreaExpediente(IdCaja, Codigo, this._Token); 
        }

        public bool ActualizaExpedienteBulk(List<AgenteProcesamiento.RemotoAgente.ActualizacionExpediente> Expedientes, int IdCaja, int IdHistorial, int IdEstadoActual, string Plugin, int IdPlugin)
        {
            System.Diagnostics.Debug.Print(r.Endpoint.Address.Uri.AbsoluteUri);
            return r.ActualizaIndiceExpedienteBulk(Expedientes.ToArray(), IdCaja, this._Token);
        }

        public bool ActualizaExpediente(long IdExpediente,int Indice,string Codigo, string Path, int Filecount) {
            System.Diagnostics.Debug.Print(r.Endpoint.Address.Uri.AbsoluteUri);
            return r.ActualizaIndiceExpediente(IdExpediente, Indice, Codigo , Path, Filecount, this._Token);
        }

        public bool EliminaExpediente(long IdExpediente) {
            System.Diagnostics.Debug.Print(r.Endpoint.Address.Uri.AbsoluteUri);
            return r.EliminaIndiceExpediente(IdExpediente, this._Token);
        }

        public bool FinalizaCaja(long IDcaja, string Etapa)
        {
            System.Diagnostics.Debug.Print(r.Endpoint.Address.Uri.AbsoluteUri);
            return r.FinalizarCaja(IDcaja, Etapa, this._Token);
            
        }

        public bool EstableceRutaCaja(int IdCaja, string ruta) {
            return  r.EstableceRutaCaja(this._Token, IdCaja, ruta);
        }


        public bool EstableceEstadoCaja(int IdCaja, short estado)
        {
            return r.EstablecEstadoCaja(this._Token, IdCaja, estado);
        }
        public List<Dupla> GetProyectos()
        {
            return r.ObtieneProyectos(Token).ToList();
        }


        public List<Dupla> GetLotesProyecto(string IdProyecto)
        {
            return r.ObtieneLotes(IdProyecto,Token).ToList();
        }

        public List<CajaAgente> GetCajasLote(long IdLote, List<string> Etapas, List<int> Estados ) {
            ArrayOfString etapas = new ArrayOfString();
            ArrayOfInt estados = new ArrayOfInt();

            etapas.AddRange(Etapas);
            estados.AddRange(Estados);

            return r.ObtieneCajasLote(IdLote,Token, etapas, estados).ToList();

        }

        public CajaAgente GetCajaPorCodigo(string IdProyecto, string codigo)
        {
            try
            {
                return r.ObtieneCajaPorCodigo(IdProyecto, codigo, this._Token);
            }
            catch (Exception ex)
            {

              
                return null;
                
            }

            

        }


        public List<CajaAgente> GetCajasEjecucionUsuario(long IdLote, string Etapa, string IdProyecto)
        {
       

            return r.ObtieneCajasEnprocesoUsuario(Token, Etapa, IdProyecto).ToList();

        }

        public List<CajaAgente> GetCajasPersonalizadas()
        {

            return r.ObtieneCajasPersonalizadas(Token).ToList();

        }

        public List<Dupla> GetEtapasCliente(string IdProyecto)
        {
            return r.EtapasProceso(IdProyecto, Token).ToList();
        }


        public List<int> GetEstadosProcesamiento() {
            List<int> lista = new List<int>();
            lista.Add(0);
            return lista;
        } 

        public bool Connected(string Token) {
            return r.validaSesion(Token);
        }

        private string _U;
        private string _P;
            

        public bool Login(string Usuario, string contrasena) {
            _U = "";
            _P = "";
            this.Token = "";
            string id = r.Login(Usuario, contrasena);
            if (id != "")
            {
                _U = Usuario;
                _P = contrasena;
                this.Token = id;
                return true;
            }
            else {
                return false;
            }
        }

        public bool RefreshLogin(string Usuario, string contrasena)
        {
            return Login(_U, _P);
        }


        public bool AsignarCaja(int IdCaja, string Etapa) {
            return r.AsignarCaja(IdCaja, Etapa, this._Token);
        }

        public void AnalizaLote() {



        }


    }
}
