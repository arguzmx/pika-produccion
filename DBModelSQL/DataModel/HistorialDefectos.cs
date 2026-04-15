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
    [Table("HistorialDefectos")]
    public class HistorialDefectos
    {
        public HistorialDefectos() {
            Fecha = DateTime.Now;
        }
        public int Id { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        public int DefectoEtapaLoteId { get; set ;}


        [Required]
        [StringLength(50)]
        public string IdEmpleado { get; set; }


        [Required]
        [StringLength(50)]
        public string IdReportadoPor { get; set; }

        [Index]
        [Required]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        [Index]
        [Required]
        [StringLength(50)]
        public string IdSitioLaboral { get; set; }

        [Index]
        [Required]
        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        [Index]
        [Required]
        [DefaultValue(0)]
        public TipoObjetoEtapa TipoElemento { get; set; }

        [Index]
        [ForeignKey("IdEmpleado")]
        public virtual Empleado Empleado { get; set; }

        [Index]
        [ForeignKey("IdReportadoPor")]
        public virtual Empleado ReportadoPor { get; set; }

        [MaxLength(50)]
        public string CodigoExterno { get; set; }

        public int IdObjetoAsociado { get; set; }

        [Index]
        public virtual DefectoEtapaLote DefectoEtapaLote { get; set; }

        [ForeignKey("IdProyecto")]
        public virtual Proyecto Proyecto { get; set; }

        [ForeignKey("IdSitioLaboral")]
        public virtual SitioLaboral SitioLaboral { get; set; }

        [ForeignKey("IdEtapaProceso")]
        public virtual EtapaProceso EtapaProceso { get; set; }

    }
}
