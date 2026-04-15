namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HistorialMuestreo")]
    public partial class HistorialMuestreo
    {
        [Key]
        public int IdHistorialMuestreo { get; set; }

        public int IdHistorialProceso { get; set; }

        public int IdObjetoAsociado { get; set; }

        public int TipoObjetoAplicable { get; set; }

        public int PorcentajeCumplimiento { get; set; }

        public short EstadoEvaluacion { get; set; }

        [Required]
        public string Defectos { get; set; }

        public DateTime FechaRevision { get; set; }

        [StringLength(50)]
        public string IdEmpleado { get; set; }

        public virtual Empleado Empleado { get; set; }

        public virtual HistorialProceso HistorialProceso { get; set; }
    }
}
