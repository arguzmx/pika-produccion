namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LoteProyecto")]
    public partial class LoteProyecto
    {
        [Key]
        public int IdLoteProyecto { get; set; }

        [StringLength(50)]
        public string IdProyecto { get; set; }

        [StringLength(50)]
        public string IdTipoLote { get; set; }

        public virtual Proyecto Proyecto { get; set; }

        public virtual TipoLote TipoLote { get; set; }
    }
}
