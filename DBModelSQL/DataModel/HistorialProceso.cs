namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HistorialProceso")]
    public partial class HistorialProceso
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public HistorialProceso()
        {
            HistorialMuestreo = new HashSet<HistorialMuestreo>();
            ResultadoMuestreo = new HashSet<ResultadoMuestreo>();
            ErroresProceso = new HashSet<ErrorProceso>();
        }

        [Key]
        public int IdHistorialProceso { get; set; }

        [Required]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        [Required]
        [StringLength(50)]
        public string IdSitioLaboral { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEmpleado { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        public DateTime FechaRegistro { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime? FechaFinalizacion { get; set; }

        public int TipoObjetoAplicable { get; set; }

        [Required(AllowEmptyStrings =true)]
        public string IdEmpleadosAdicionales { get; set; }

        public int IdObjetoAsociado { get; set; }

        public short EstadoProceso { get; set; }

        public virtual Empleado Empleado { get; set; }

        public virtual EtapaProceso EtapaProceso { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<HistorialMuestreo> HistorialMuestreo { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ResultadoMuestreo> ResultadoMuestreo { get; set; }

        public virtual ICollection<ErrorProceso> ErroresProceso { get; set; }

        public virtual Proyecto Proyecto { get; set; }

        public virtual SitioLaboral SitioLaboral { get; set; }
    }
}
