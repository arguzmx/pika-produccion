namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LotesProyecto")]
    public partial class LotesProyecto
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(500)]
        public string Proyecto { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(200)]
        public string Lote { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime FechaCreacion { get; set; }
    }
}
