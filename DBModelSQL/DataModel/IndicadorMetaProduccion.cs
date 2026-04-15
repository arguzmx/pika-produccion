namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("IndicadorMetaProduccion")]
    public partial class IndicadorMetaProduccion
    {
        [Key]
        public int IdIndicadorMetaProduccion { get; set; }

        public int IdMetaProduccion { get; set; }

        [Required]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        public int IdElementoMetaProdccion { get; set; }

        public double ValorMeta { get; set; }

        public double ValorActual { get; set; }

        public virtual ElementoMetaProdccion ElementoMetaProdccion { get; set; }

        public virtual MetaProduccion MetaProduccion { get; set; }

        public virtual Proyecto Proyecto { get; set; }
    }
}
