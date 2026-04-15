namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ColaProcesamientoAgente")]
    public partial class ColaProcesamientoAgente
    {
        [Key]
        public int IdColaProcesamientoAgente { get; set; }

        public int IdCaja { get; set; }

        [Required]
        [StringLength(100)]
        public string IdAgente { get; set; }

        public short Estado { get; set; }

        public virtual Caja Caja { get; set; }
    }
}
