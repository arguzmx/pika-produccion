using ControlDefiniciones.enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBModelSQL.DataModel
{

    [Table("InstanciaProceso")]
    public class InstanciaProceso
    {
        public InstanciaProceso() {
            this.EstadoEjecucionProceso = EstadoEjecucionProceso.nuevo;
            this.EstadoAsignacionProceso = EstadoAsignacionProceso.sin_asignar;
        }

        [Key]
        public int Id { get; set; }

        [Required]
        public int ProcesoId { get; set; }

        [Required]
        [Index]
        public DateTime FechaCreacion { get; set; }

        [Index]
        public DateTime FechaAsignacion { get; set; }

        [Required]
        [Index]
        public DateTime FechaActualizacion { get; set; }

        [Index]
        public DateTime FechaFinalizacion { get; set; }

        [Required]
        [Index]
        public EstadoEjecucionProceso EstadoEjecucionProceso { get; set; }

        [Required]
        [Index]
        public EstadoAsignacionProceso EstadoAsignacionProceso { get; set; }


        [Index]
        [MaxLength(50)]
        public string GetewayId { get; set; }


        [Index]
        [MaxLength(128)]
        public string UsuarioId { get; set; }

     


        [Index]
        public Nullable<int> PadreId { get; set; }


        [JsonIgnore]
        public virtual InstanciaProceso ProcesoPadre { get; set; }


        [JsonIgnore]
        public virtual Proceso Proceso { get; set; }

    }
}
