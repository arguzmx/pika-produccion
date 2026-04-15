namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("VistaHistorialCaja")]
    public partial class VistaHistorialCaja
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
        public int IdLote { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ConteoExpedientes { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        [Key]
        [Column(Order = 5)]
        public DateTime FechaInicio { get; set; }

        public DateTime? FechaFinalizacion { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(200)]
        public string Etapa { get; set; }

        [Key]
        [Column(Order = 7)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short TipoEtapa { get; set; }

        [Key]
        [Column(Order = 8)]
        [StringLength(50)]
        public string IdEmpleado { get; set; }

        [Key]
        [Column(Order = 9)]
        [StringLength(701)]
        public string NommbreEmpleado { get; set; }
    }
}
