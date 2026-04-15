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

    [Table("Proceso")]
    public class Proceso
    {
        public Proceso() {
            this.EtapasProceso = new HashSet<EtapaProceso>();
             this.VariablesProceso = new HashSet<VariableProceso>();
        }

        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Nombre { get; set; }

        [Required]
        [MaxLength(500)]
        public string Descripcion { get; set; }

        [Required]
        [StringLength(50)]
        public string IdTipoLote { get; set; }


        [JsonIgnore]
        public virtual TipoLote TipoLote { get; set; }
        public virtual ICollection<EtapaProceso> EtapasProceso { get; set; }
        public virtual ICollection<VariableProceso> VariablesProceso { get; set; }

    }
}
