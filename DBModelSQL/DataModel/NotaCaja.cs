namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("NotaCaja")]
    public partial class NotaCaja
    {
        [Key]
        public int NotaId { get; set; }

        public int IdCaja { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEmpleado { get; set; }

        [Required]
        [StringLength(40)]
        public string TipoNota { get; set; }

        public DateTime Fecha { get; set; }

        [Required]
        public string Nota { get; set; }

        public virtual Caja Caja { get; set; }

        public virtual Empleado Empleado { get; set; }
    }
}
