using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBModelSQL.DataModel
{
    [Table("ProyectoQAEstapa")]
    public class ProyectoQAEstapa
    {

        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Index]
        public string IdProyecto { get; set; }

        [StringLength(50)]
        [Index]
        public string IdTipoLote { get; set; }

        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        public  virtual Proyecto Proyecto { get; set; }

        public virtual TipoLote TipoLote { get; set; }

        public virtual EtapaProceso EtapaProceso { get; set; }

    }
}
