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

    [Table("InstanciaVariableProceso")]
    public class InstanciaVariableProceso
    {
        public InstanciaVariableProceso() {
            Valor = "";
            Indice = 0;
            FechaAsignacion = DateTime.UtcNow;
        }

        [Required]
        [Index, Column(Order =1)]
        public int VariableProcesoId { get; set; }

        [Required]
        [Index, Column(Order = 2)]
        public int InstanciaProcesoId { get; set; }

        [Required]
        [Key, Column(Order = 3)]
        public int Indice { get; set; }

        [Required(AllowEmptyStrings =true)]
        public string  Valor { get; set; }

        [Required]
        public DateTime FechaAsignacion { get; set; }

        public virtual InstanciaProceso InstanciaProceso { get; set; }
        public virtual VariableProceso VariableProceso { get; set; }

    }
}
