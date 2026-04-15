namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("VistaReporteEjecucionActual")]
    public partial class VistaReporteEjecucionActual
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdHistorialProceso { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime FechaInicio { get; set; }

        public DateTime? FechaFinalizacion { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string IdEmpleado { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string IdSitioLaboral { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string IdetapaProceso { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(701)]
        public string NombreEmpleado { get; set; }

        [Key]
        [Column(Order = 7)]
        public bool DeSistema { get; set; }

        [Key]
        [Column(Order = 8)]
        [StringLength(200)]
        public string Etapa { get; set; }

        [Key]
        [Column(Order = 9)]
        [StringLength(250)]
        public string EtiquetaReporteo { get; set; }

        [Key]
        [Column(Order = 10)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short TipoEtapa { get; set; }

        [Key]
        [Column(Order = 11)]
        [StringLength(50)]
        public string IdTipoLote { get; set; }
    }
}
