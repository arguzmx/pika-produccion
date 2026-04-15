using ControlDefiniciones.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlDefiniciones.DTO
{
    public  class UnidadTrabajoProcesamiento
    {
        public UnidadTrabajoProcesamiento() {
           
            this._IdObjetoAsociado = 0;
            this._Mensaje = "";
        }

        private int _IdMetaProduccion;

        public int IdMetaProduccion
        {
            get { return _IdMetaProduccion; }
            set { _IdMetaProduccion = value; }
        }


        private int _IdLote;

        public int IdLote
        {
            get { return _IdLote; }
            set { _IdLote = value; }
        }


        private string _NombreLote;

        public string NombreLote
        {
            get { return _NombreLote; }
            set { _NombreLote = value; }
        }


     

        private string _IdEtapaProceso;

        public string IdEtapaProceso
        {
            get { return _IdEtapaProceso; }
            set { _IdEtapaProceso = value; }
        }


        private short _TipoProceso;

        public short TipoProceso
        {
            get { return _TipoProceso; }
            set { _TipoProceso = value; }
        }

        private int _Ejecucion;

        public int TipoEjecucion
        {
            get { return _Ejecucion; }
            set { _Ejecucion = value; }
        }


        private int _TipObjetoAplicable;

        public int TipoObjetoAplicable
        {
            get { return _TipObjetoAplicable; }
            set { _TipObjetoAplicable = value; }
        }


        private int _IdObjetoAsociado;

        public int IdObjetoAsociado
        {
            get { return _IdObjetoAsociado; }
            set { _IdObjetoAsociado = value; }
        }


        private string _Mensaje;

        public string Mensaje
        {
            get { return _Mensaje; }
            set { _Mensaje = value; }
        }

    }
}
