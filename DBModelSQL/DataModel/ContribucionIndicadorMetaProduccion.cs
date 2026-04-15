namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ContribucionIndicadorMetaProduccion")]
    public partial class ContribucionIndicadorMetaProduccion
    {
        [Key]
        public int IdContribucionIndicadorMetaProduccion { get; set; }

        public int TipoObjeto { get; set; }

        public int IdObjeto { get; set; }

        public int? IdElementoMetaProdccion { get; set; }

        public virtual ElementoMetaProdccion ElementoMetaProdccion { get; set; }
    }
}
