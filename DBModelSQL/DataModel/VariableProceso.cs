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

    [Table("VariableProceso")]
    public class VariableProceso
    {
        public VariableProceso() {
            this.Default = "";
        }

        [Key]
        public int Id { get; set; }

        [Required]
        [Index]
        public int ProcesoId { get; set; }

        [MaxLength(150)]
        public string Nombre { get; set; }

        [MaxLength(500)]
        public string Descripcion { get; set; }

        [Required]
        public TipoDato Tipo { get; set; }

        [Required(AllowEmptyStrings =true)]
        public string Default { get; set; }

        public DireccionVariableProceso Direccion { get; set; }


      

        public virtual Proceso Proceso { get; set; }

    }
}
