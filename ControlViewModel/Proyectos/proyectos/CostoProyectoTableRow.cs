using DBModelSQL.DataModel.Costos;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.proyectos
{
    public class CostoProyectoTableRow
    {
        public CostoProyectoTableRow() {
            Id = 0;
            MonedaId = "MXP";
            Costo = 0;
            Desechable = false;
            EsRecurrente = false;
            PeriodoPagoId =     PeriodoPago.SinPeriodo;
            IdProyecto = "";
        }

        [Required]
        public int Id { get; set; }
        public DateTime Fecha { get; set; }

        public string IdProyecto { get; set; }

        [Required]
        public string MonedaId { get; set; }
        public string Moneda { get; set; }

        [Required]
        public decimal Costo { get; set; }

        [Required]
        public decimal Cantidad { get; set; }

        [Required]
        public decimal Total { get; set; }

        [Required]
        public string Descripcion { get; set; }

        [Required]
        public bool Desechable { get; set; }
        public int CategoriaCostoId { get; set; }

        public string Categoria { get; set; }

        [Required]
        public bool EsRecurrente { get; set; }

        [Required]
        public string PeriodoPagoId { get; set; }

        public string Periodo { get; set; }



    }
}
