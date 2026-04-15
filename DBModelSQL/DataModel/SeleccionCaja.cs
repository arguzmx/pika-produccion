namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SeleccionCaja")]
    public partial class SeleccionCaja
    {
        [Key]
        public int IdSeleccionCaja { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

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

        public virtual Lote Lote { get; set; }
    }
}
