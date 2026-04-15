using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.Costos
{
    public class CostoInventarioTableRow
    {
        public int Id { get; set; }
        public string PeriodoPago { get; set; }
        public string Moneda { get; set; }
        public decimal Costo { get; set; }
        public Nullable<DateTime> FechaInicio { get; set; }
        public  Nullable<DateTime> FechaFin { get; set; }
        public bool Activo { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string NoSerie { get; set; }
        public bool PeriodoProyecto { get; set; }

        public string Descripcion { get; set; }

    }
}
