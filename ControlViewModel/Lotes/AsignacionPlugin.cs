using ControlDefiniciones.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ControlViewModel.Lotes { 
    public class AsignacionPlugin
    {

        public AsignacionPlugin() {
            IdInstanciaPlugin = 0;
            IdHistorialProceso = 0;
            IdEstadoActual = 0;
            Estado = EstadoAsignacion.caja_invalida;
        }
        public int IdInstanciaPlugin { get; set; }

        public int IdHistorialProceso { get; set; }

        public int IdEstadoActual { get; set; }

        public string IdPlugin { get; set; }

        public EstadoAsignacion Estado { get; set; }
    }
}