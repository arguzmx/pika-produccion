using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.Costos
{
    public class CostoRolTableRow
    {
        public string Id { get; set; }
        public string Rol { get; set; }
        public string PeriodoPago { get; set; }
        public string Moneda { get; set; }
        public decimal Costo { get; set; }
        public Nullable<DateTime> FechaInicio { get; set; }
        public Nullable<DateTime> FechaFin { get; set; }
        public int Cantidad { get; set; }
        public bool TomarDeBitacora { get; set; }

        public bool PeriodoProyecto { get; set; }
    }
}
