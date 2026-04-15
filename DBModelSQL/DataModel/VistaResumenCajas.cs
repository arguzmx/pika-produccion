namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class VistaResumenCajas
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdLote { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short Estado { get; set; }

        [StringLength(50)]
        public string IdEmpleado { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(200)]
        public string CECaja { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(200)]
        public string CICaja { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdCaja { get; set; }

        [StringLength(50)]
        public string EtapaCaja { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IndiceCaja { get; set; }

        public DateTime? FechaAsignacion { get; set; }

        [Key]
        [Column(Order = 7)]
        public bool ProcesoFinalizado { get; set; }

        [Key]
        [Column(Order = 8)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ConteoExpedientes { get; set; }

        [Key]
        [Column(Order = 9)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short EstadoCaja { get; set; }
    }
}
