namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SeleccionExpediente")]
    public partial class SeleccionExpediente
    {
        [Key]
        public int IdSeleccionExpediente { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        public int IdExpediente { get; set; }

        public int IdCaja { get; set; }

        public int IdLote { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEmpleado { get; set; }

        [Required]
        [StringLength(50)]
        public string IdGrupoSeleccion { get; set; }

        public virtual Caja Caja { get; set; }

        public virtual Empleado Empleado { get; set; }

        public virtual EtapaProceso EtapaProceso { get; set; }

        public virtual Expediente Expediente { get; set; }

        public virtual Lote Lote { get; set; }
    }
}
