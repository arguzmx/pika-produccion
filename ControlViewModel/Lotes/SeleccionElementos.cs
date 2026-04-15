using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Lotes
{
    public class SeleccionElementos
    {

        public SeleccionElementos()
        {
            _CajasDisponibles = new List<Caja>();
            _ExpedientesDisponibles = new List<ExpedienteSeleccion>();
            _CajasSelecccionadas = new List<Caja>();
            _ExpedientesSeleccionados = new List<ExpedienteSeleccion>();
            _etapa = new EtapaProceso();
            _IdGrupoSeleccion = "";
        }


        private bool _MostrarCajas;

        public bool MostrarCajas
        {
            get { return _MostrarCajas; }
            set { _MostrarCajas = value; }
        }

        private bool _MostrarExpedientes;

        public bool MostrarExpedientes
        {
            get { return _MostrarExpedientes; }
            set { _MostrarExpedientes = value; }
        }



        private List<Caja> _CajasDisponibles;

        public List<Caja> CajasDisponibles
        {
            get { return _CajasDisponibles; }
            set { _CajasDisponibles = value; }
        }


        private List<ExpedienteSeleccion> _ExpedientesDisponibles;

        public List<ExpedienteSeleccion> ExpedientesDisponibles
        {
            get { return _ExpedientesDisponibles; }
            set { _ExpedientesDisponibles = value; }
        }


        private List<Caja> _CajasSelecccionadas;

        public List<Caja> CajasSelecccionadas
        {
            get { return _CajasSelecccionadas; }
            set { _CajasSelecccionadas = value; }
        }


        private List<ExpedienteSeleccion> _ExpedientesSeleccionados;

        public List<ExpedienteSeleccion> ExpedientesSeleccionados
        {
            get { return _ExpedientesSeleccionados; }
            set { _ExpedientesSeleccionados = value; }
        }



        private string _IdGrupoSeleccion;

        public string IdGrupoSeleccion
        {
            get { return _IdGrupoSeleccion; }
            set { _IdGrupoSeleccion = value; }
        }

        private EtapaProceso _etapa;

        public EtapaProceso etapa
        {
            get { return _etapa; }
            set { _etapa = value; }
        }

        private int _conteoExpedientesSeleccionados;

        public int conteoExpedientesSeleccionados
        {
            get { return _conteoExpedientesSeleccionados; }
            set { _conteoExpedientesSeleccionados = value; }
        }

        private List<ExpedienteSeleccion> _ExpedientesSeleccionadosVista;

        public List<ExpedienteSeleccion> ExpedientesSeleccionadosVista
        {
            get { return _ExpedientesSeleccionadosVista; }
            set { _ExpedientesSeleccionadosVista = value; }
        }



        public List<Caja> obtieneCajasSeleccionadas(string IdEtapaProceso, string IdGrupoSeleccion)
        {
            DBModelSQL.DataModel.ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<Caja> lista = (from o in db.SeleccionCaja where o.IdGrupoSeleccion == IdGrupoSeleccion && o.IdEtapaProceso == IdEtapaProceso select o.Caja).ToList();
            db.Dispose();
            return lista;
        }

        public List<ExpedienteSeleccion> obtienExpedientesSeleccionadas(string IdEtapaProceso, string IdGrupoSeleccion)
        {
            DBModelSQL.DataModel.ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<Expediente> lista = (from o in db.SeleccionExpediente where o.IdGrupoSeleccion == IdGrupoSeleccion && o.IdEtapaProceso == IdEtapaProceso select o.Expediente).ToList();
            db.Dispose();

            List<ExpedienteSeleccion> listaResult = transformarLista(lista);
            _ExpedientesSeleccionadosVista = listaResult;
            return listaResult;
        }

        public List<ExpedienteSeleccion> obtienExpedientesSeleccionadas(string IdEtapaProceso, string IdGrupoSeleccion, int IdCaja)
        {
            DBModelSQL.DataModel.ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<Expediente> lista = (from o in db.SeleccionExpediente where o.IdCaja == IdCaja && o.IdGrupoSeleccion == IdGrupoSeleccion && o.IdEtapaProceso == IdEtapaProceso select o.Expediente).ToList();
            db.Dispose();

            List<ExpedienteSeleccion> listaResult = transformarLista(lista);
            return listaResult;
        }

        public List<ExpedienteSeleccion> obtienExpedienteCaja(int idCaja)
        {
            DBModelSQL.DataModel.ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<Expediente> lista = (from o in db.Expediente where o.IdCaja == idCaja select o).ToList();
            db.Dispose();

            List<ExpedienteSeleccion> listaResult = transformarLista(lista);
            return listaResult;
        }

        private  List<ExpedienteSeleccion> transformarLista(List<Expediente> lista) {
            List<ExpedienteSeleccion> result = lista.Select(x => new ExpedienteSeleccion(x.IdExpediente,x.IdProyecto,x.IdSitioLaboral,x.IdCaja,x.CodigoInterno,x.CodigoExterno,x.IdEtapaProceso,x.Indice)).ToList();
            return result;
        }

        public List<ExpedienteSeleccion> getExpcSelecc(List<ExpedienteSeleccion> expedientesSeleccionados, int IdCaja) {

            List<ExpedienteSeleccion> result;
            result = expedientesSeleccionados.Where(x => x.IdCaja == IdCaja).ToList();
            return result;
        }

    }

    /// <summary>
    /// Clase auxiliar identica a Expediente
    /// </summary>
    public class ExpedienteSeleccion
    {

        public int IdExpediente { get; set; }
        public string IdProyecto { get; set; }
        public string IdSitioLaboral { get; set; }
        public int IdCaja { get; set; }
        public string CodigoInterno { get; set; }
        public string CodigoExterno { get; set; }
        public string IdEtapaProceso { get; set; }
        public int Indice { get; set; }

        public ExpedienteSeleccion(int idExpediente, string idProyecto, string idSitioLaboral, int idCaja, string codigoInterno, string codigoExterno, string idEtapaProceso, int indice)
        {
            IdExpediente = idExpediente;
            IdProyecto = idProyecto;
            IdSitioLaboral = idSitioLaboral;
            IdCaja = idCaja;
            CodigoInterno = codigoInterno;
            CodigoExterno = codigoExterno;
            IdEtapaProceso = idEtapaProceso;
            Indice = indice;
        }
    }
}
