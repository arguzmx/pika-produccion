using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.proyectos
{
    public class NominaTableRow
    {
        public string IdProyecto { get; set; }

        public string IdRol { get; set; }

        public string Rol { get; set; }

        public string MonedaId { get; set; }

        public string PeriodoPagoId { get; set; }

        public int Headcount { get; set; }

        public decimal Costo { get; set; }

        public decimal Total { get; set; }

        public string Periodo { get; set; }

        public string Moneda { get; set; }


        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFinalizacion { get; set; }

    }
}
