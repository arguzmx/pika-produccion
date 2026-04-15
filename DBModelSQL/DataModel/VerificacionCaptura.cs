using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBModelSQL.DataModel
{

    [Table("VerificacionCaptura")]
    public class VerificacionCaptura
    {

        public VerificacionCaptura() {
            Items = new HashSet<VerificacionCapturaItem>();
            FechaCreacion = DateTime.UtcNow;
            EnEjecucion = true;
        }

        [Key]
        public int Id { get; set; }

        [Required]
        [Index]
        public int IdObjetoAsociado { get; set; }

        [Index]
        public int IdHistorialProceso { get; set; }

        [DefaultValue(0)]
        public int Indice { get; set; }

        [Index]
        [MaxLength(128)]
        public string MetadatosId { get; set; }

        [Required]
        [DefaultValue(true)]
        public bool EnEjecucion{ get; set; }

        [Required]
        public DateTime FechaCreacion { get; set; }


        [ForeignKey("IdHistorialProceso")]
        public HistorialProceso HistorialProceso { get; set; }


        public virtual ICollection<VerificacionCapturaItem> Items { get; set; }

    }
}
