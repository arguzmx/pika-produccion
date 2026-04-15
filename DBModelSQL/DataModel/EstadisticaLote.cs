namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EstadisticaLote")]
    public partial class EstadisticaLote
    {
        [Key]
        public int IdEstadisticaLote { get; set; }

        [Required]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        [Required]
        [StringLength(50)]
        public string IdSitioLaboral { get; set; }

        public int IdLote { get; set; }

        [Required]
        [StringLength(200)]
        public string Tipo { get; set; }

        [Required]
        [StringLength(200)]
        public string Estado { get; set; }

        public int Conteo { get; set; }

        public DateTime UltimaActualizacion { get; set; }

        public virtual Lote Lote { get; set; }

        public virtual Proyecto Proyecto { get; set; }

        public virtual SitioLaboral SitioLaboral { get; set; }
    }
}
