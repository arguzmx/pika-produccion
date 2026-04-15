namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("VistaEstadoActualCaja")]
    public partial class VistaEstadoActualCaja
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Idcaja { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(200)]
        public string CodigoInterno { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdLote { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short EstadoProceso { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(200)]
        public string Etapa { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ConteoExpedientes { get; set; }

        [StringLength(50)]
        public string IdEmpleado { get; set; }

        [StringLength(701)]
        public string NombreEmpleado { get; set; }

        public DateTime FechaAsignacion { get; set; }

    }
}
