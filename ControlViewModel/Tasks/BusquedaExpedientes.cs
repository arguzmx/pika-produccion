using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Tasks
{
    public class BusquedaExpedientes
    {
        #region Props
        private string _IdProyecto;

        public string IdProyecto
        {
            get { return _IdProyecto; }
            set { _IdProyecto = value; }
        }

        private string _IdTipoLote;

        public string IdTipoLote
        {
            get { return _IdTipoLote; }
            set { _IdTipoLote = value; }
        }

        private int _IdLote;

        public int IdLote
        {
            get { return _IdLote; }
            set { _IdLote = value; }
        }

        private int _Estado;

        public int Estado
        {
            get { return _Estado; }
            set { _Estado = value; }
        }

       
        #endregion
        public BusquedaExpedientes() { }

        public static ResultadoBusquedaExpedientes Buscar(BusquedaExpedientes busqueda, int page, int rows, string sidx, string sord)
        {
            ControlUtil.log.FileLog.Log("Buscar");
            ResultadoBusquedaExpedientes resultado = new ResultadoBusquedaExpedientes();
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                int skiped = page > 1 ? (page * rows - rows) : 0;
                resultado.Pagina = page;
                resultado.TamanoPagina = rows;
                resultado.Expedientes = obtieneExpedientes(busqueda.IdProyecto, busqueda.IdTipoLote, busqueda.IdLote, busqueda.Estado);
                resultado.TotalResultados = resultado.Expedientes.Count;

                if (sidx == "CodigoInterno")
                {
                    resultado.Expedientes = resultado.Expedientes.OrderBy(x => x.CodigoInterno).ToList();
                    if (sord == "desc")
                    {
                        resultado.Expedientes = resultado.Expedientes.OrderByDescending(x => x.CodigoInterno).ToList();
                    }
                }

            }
            catch (Exception)
            {
                resultado.Expedientes = new List<Expediente>();
            }

            return resultado;
        }

        private static List<Expediente> obtieneExpedientes(string IdProyecto, string IdTipoLote, int IdLote, int estado) {
            List<Expediente> expedientes;
            List<Expediente> expToSearch;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                List<Caja> cajas = db.Caja.Where(x => x.IdProyecto == IdProyecto && x.IdLote == IdLote).ToList();
                List<EtapaProceso> etapas = db.EtapaProceso.Where(x => x.IdTipoLote == IdTipoLote && x.Elminada ==false).ToList();
                expedientes = new List<Expediente>();
                foreach (Caja caja in cajas)
                {
                    expToSearch = db.Expediente.Where(x => x.IdProyecto == IdProyecto && x.IdCaja == caja.IdCaja).ToList();
                    if (expToSearch != null)
                    {
                        foreach (Expediente exp in expToSearch)
                        {
                            if (etapas.Any(x => x.IdEtapaProceso == exp.IdEtapaProceso))
                            {
                                expedientes.Add(exp);
                            }
                        }
                    }
                }

                foreach (Expediente ex in expedientes)
                {
                    ex.IdProyecto = cajas.Where(x => x.IdCaja == ex.IdCaja).FirstOrDefault().CodigoInterno;
                    ex.IdEtapaProceso = etapas.Where(x => x.IdEtapaProceso == ex.IdEtapaProceso).FirstOrDefault().Etapa;
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error ObtieneExpedientes: "+ex.ToString());
                expedientes = null;
            }
            return expedientes;
        }
    }
    public class ResultadoBusquedaExpedientes
    {

        public ResultadoBusquedaExpedientes()
        {
            _TotalResultados = 0;
            _Expedientes = new List<Expediente>();
        }

        private int _TotalResultados;

        public int TotalResultados
        {
            get { return _TotalResultados; }
            set { _TotalResultados = value; }
        }


        private int _Pagina;

        public int Pagina
        {
            get { return _Pagina; }
            set { _Pagina = value; }
        }

        private int _TamanoPagina;

        public int TamanoPagina
        {
            get { return _TamanoPagina; }
            set { _TamanoPagina = value; }
        }

        private int _TotalPaginas;

        public int TotalPaginas
        {
            get { return _TotalPaginas; }
            set { _TotalPaginas = value; }
        }



        private List<Expediente> _Expedientes;
        public List<Expediente> Expedientes
        {
            get { return _Expedientes; }
            set { _Expedientes = value; }
        }


    }

    public class JSonExpediente {
        private int _IdExpediente;

        public int IdExpediente
        {
            get { return _IdExpediente; }
            set { _IdExpediente = value; }
        }

        private string _ExpCodigoInterno;

        public string ExpCodigoInterno
        {
            get { return _ExpCodigoInterno; }
            set { _ExpCodigoInterno = value; }
        }

        private string _CajaCodigoInterno;

        public string CajaCodigoInterno
        {
            get { return _CajaCodigoInterno; }
            set { _CajaCodigoInterno = value; }
        }

        private string _Etapa;

        public string Etapa
        {
            get { return _Etapa; }
            set { _Etapa = value; }
        }

        public JSonExpediente() { }
        public JSonExpediente(int IdExpediente, string ExpCodigoInterno, string CajaCodigoInterno, string etapa) {
            _IdExpediente = IdExpediente;
            _ExpCodigoInterno = ExpCodigoInterno;
            _CajaCodigoInterno = CajaCodigoInterno;
            _Etapa = etapa;
        }

    }
}
