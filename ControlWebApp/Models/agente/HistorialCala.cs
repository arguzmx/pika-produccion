using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Angle.Models.agente
{
    public class HistorialCaJa
    {
        public int Id { get; set; }
        public string CodigoInterno { get; set; }

        public int CantidadExpedientes { get; set; }

        public int CantidadPaginas { get; set; }

        public List<ElementoHistorial> Historial { get; set; }
    }

    public class ElementoHistorial {

        public Nullable<DateTime> FechaInicio { get; set; }
        public Nullable<DateTime> FechaCierre { get; set; }

        public string Etapa { get; set; }
        public string Empleado { get; set; }

    }

}