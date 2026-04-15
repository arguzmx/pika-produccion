using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgenteProcesamiento.foundation
{
    public class BitacoraProcesamientoCaja
    {

        public BitacoraProcesamientoCaja() {
            _Bitacora = new StringBuilder();
            _Expedientes = new List<ExpedienteDigitalizado>();
        }

        public enum Estado
        {
            sin_error = 0, no_encontrado = 1, conteo_folders_erroneo = 2, folders_vacios = 3, sin_metadatos=4, impotacion_lf=5, generico=100
        }

        public Estado EstadoCaja{ get; set; }

        private StringBuilder _Bitacora;

        public StringBuilder Bitacora
        {
            get { return _Bitacora; }
            set { _Bitacora = value; }
        }

        private List<ExpedienteDigitalizado> _Expedientes;

        public List<ExpedienteDigitalizado> Expedientes
        {
            get { return _Expedientes; }
            set { _Expedientes = value; }
        }

        public int ExpedientesEsperados{ get; set; }

    }
}
