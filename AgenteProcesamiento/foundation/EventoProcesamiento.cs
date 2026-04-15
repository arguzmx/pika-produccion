using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgenteProcesamiento.foundation
{

    public enum ResultadoEjecucion {
        finalizado_ok=0, finalizado_error=10
    }

    public class EventoProcesamiento: EventArgs
    {
        public EventoProcesamiento() {
            this._Resultado = ResultadoEjecucion.finalizado_ok;
            this._ParametrosSalida = new StringDictionary();
        }

        private ResultadoEjecucion _Resultado;

        public ResultadoEjecucion Resultado
        {
            get { return _Resultado; }
            set { _Resultado = value; }
        }


        private string _Mensaje;

        public string Mensaje
        {
            get { return _Mensaje; }
            set { _Mensaje = value; }
        }

        private StringDictionary _ParametrosSalida;

        public StringDictionary ParametrosSalida
        {
            get { return _ParametrosSalida; }
            set { _ParametrosSalida = value; }
        }




    }
}
