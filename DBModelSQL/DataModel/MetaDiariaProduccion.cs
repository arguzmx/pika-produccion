namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MetaDiariaProduccion")]
    public partial class MetaDiariaProduccion
    {
        [Key]
        public int IdMetaDiariaProduccion { get; set; }

        public int IdMetaProduccion { get; set; }

        [Required]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        public DateTime Fecha { get; set; }

        public short TipoObjetoAsociado { get; set; }

        public double Cantidad { get; set; }

        [Required]
        [StringLength(200)]
        public string Etapa { get; set; }

        public bool EsControl { get; set; }

        public virtual MetaProduccion MetaProduccion { get; set; }

        public virtual Proyecto Proyecto { get; set; }
    }
}
