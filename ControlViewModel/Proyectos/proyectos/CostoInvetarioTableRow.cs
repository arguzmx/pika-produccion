using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.proyectos
{
    public class CostoInvetarioTableRow
    {
        public CostoInvetarioTableRow() {
            Costo = 0;
            ActivoInventarioId = 0;
            CategoriaInventarioId = "";
        }

        [Required]
        public string IdProyecto { get; set; }

        [Required]
        public int ActivoInventarioId { get; set; }

        public string CategoriaInventarioId { get; set; }

        public string NoSerie { get; set; }
        public string CodigoBarras { get; set; }
        public string Descripcion { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }

        [Required]
        public decimal Costo { get; set; }

        [Required]
        public string MonedaId { get; set; }

        [Required]
        public string PeriodoPagoId { get; set; }
        public string Moneda { get; set; }
        public string Periodo { get; set; }

    }
}
