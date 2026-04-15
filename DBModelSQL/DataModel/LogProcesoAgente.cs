namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LogProcesoAgente")]
    public partial class LogProcesoAgente
    {
        [Key]
        public int IdLogProcesoAgente { get; set; }

        public int IdCaja { get; set; }

        [Required]
        [StringLength(100)]
        public string IdAgente { get; set; }

        public DateTime Fecha { get; set; }

        [Required]
        public string Bitacora { get; set; }

        public virtual Caja Caja { get; set; }
    }
}
