using ControlDefiniciones.enums;
using DBModelSQL.DataModel.Enums;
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
    [Table("DefectoEtapaLote")]
    public class DefectoEtapaLote
    {
      
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nombre { get; set; }

        [Required]
        public string Descripcion { get; set; }

        [Required]
        [DefaultValue(0)]
        public int Severidad { get; set; }

        [StringLength(50)]
        public string IdEtapaProceso { get; set; }


        [StringLength(50)]
        public string IdTipoLote { get; set; }


        [Required]
        [DefaultValue(0)]
        public TipoObjetoEtapa TipoElemento { get; set; }


        [ForeignKey("IdTipoLote")]
        public TipoLote TipoLote { get; set; }


        [ForeignKey("IdEtapaProceso")]
        public EtapaProceso Etapa { get; set; }


    }
}
