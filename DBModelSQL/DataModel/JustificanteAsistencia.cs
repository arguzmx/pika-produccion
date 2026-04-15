namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("JustificanteAsistencia")]
    public partial class JustificanteAsistencia
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public JustificanteAsistencia()
        {
            EventoAsistencia = new HashSet<EventoAsistencia>();
        }

        [Key]
        public int IdJustificanteAsistencia { get; set; }

        [Required]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        [Required]
        [StringLength(50)]
        public string IdSitioLaboral { get; set; }

        public DateTime FechaCreacion { get; set; }

        [Required]
        [StringLength(500)]
        public string Motivo { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEmpleadoJustificado { get; set; }

        [StringLength(50)]
        public string IdEmpleadoCreador { get; set; }

        public virtual Empleado Empleado { get; set; }

        public virtual Empleado Empleado1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EventoAsistencia> EventoAsistencia { get; set; }

        public virtual Proyecto Proyecto { get; set; }

        public virtual SitioLaboral SitioLaboral { get; set; }
    }
}
