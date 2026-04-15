namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MuestreoEtapa")]
    public partial class MuestreoEtapa
    {
        public int MuestreoEtapaID { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        public decimal Porcentaje { get; set; }

        [Required]
        [StringLength(40)]
        public string TipoMuestreo { get; set; }

        public decimal ProcentajeLimiteDefectos { get; set; }

        [StringLength(50)]
        public string IdEtapaProcesoAprobado { get; set; }

        [StringLength(50)]
        public string IdEtapaProcesoDeclinado { get; set; }

        public virtual EtapaProceso EtapaProceso { get; set; }

        public virtual EtapaProceso EtapaProceso1 { get; set; }

        public virtual EtapaProceso EtapaProceso2 { get; set; }
    }
}
