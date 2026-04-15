using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.API.dtos
{
    public class DTODetalleCaja
    {
        public int IdCaja { get; set; }
        public string CodigoInterno { get; set; }

        public int ConteoExpedientes { get; set; }
        public int Indice { get; set; }

        public int ExpedientesFisicos { get; set; }

        public int ExpedientesCMS { get; set; }

        public string Ruta { get; set; }

        public int CantidadArchivos { get; set; }

        public List<DTOHistorialProceso> Historial { get; set; }

      public List<DTOExpediente> Expedientes { get; set; }

        public List<DTOEstadoActualObjeto> EstadoActual { get; set; }

    }
}
