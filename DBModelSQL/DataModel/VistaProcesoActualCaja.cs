namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("VistaProcesoActualCaja")]
    public partial class VistaProcesoActualCaja
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdCaja { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(200)]
        public string CodigoInterno { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short EstadoCaja { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdLote { get; set; }

        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        [StringLength(50)]
        public string IdEmpleado { get; set; }

        public DateTime? FechaInicio { get; set; }

        [StringLength(50)]
        public string IdProyecto { get; set; }

        [StringLength(50)]
        public string IdSitioLaboral { get; set; }

        public short? EstadoProceso { get; set; }
    }
}
