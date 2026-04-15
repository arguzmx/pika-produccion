namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EventoAsistencia")]
    public partial class EventoAsistencia
    {
        [Key]
        public int IdEventoAsistencia { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEmpleado { get; set; }

        [Required]
        [StringLength(50)]
        public string IdSitioLaboral { get; set; }

        [Required]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        public DateTime Fecha { get; set; }

        public short Tipo { get; set; }

        public bool Retardo { get; set; }

        public int IndiceDia { get; set; }

        public bool Justificado { get; set; }

        public int? IdJustificanteAsistencia { get; set; }

        public virtual Empleado Empleado { get; set; }

        public virtual JustificanteAsistencia JustificanteAsistencia { get; set; }

        public virtual Proyecto Proyecto { get; set; }

        public virtual SitioLaboral SitioLaboral { get; set; }
    }
}
