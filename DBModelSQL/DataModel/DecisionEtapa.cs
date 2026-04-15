namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DecisionEtapa")]
    public partial class DecisionEtapa
    {
        public int DecisionEtapaId { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        [Required]
        [StringLength(500)]
        public string Texto { get; set; }

        public short TipoDecision { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEtapaProcesoLink { get; set; }

        public virtual EtapaProceso EtapaProceso { get; set; }

        public virtual EtapaProceso EtapaProceso1 { get; set; }
    }
}
