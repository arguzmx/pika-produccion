namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class EstadisticaProcesoV1
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(701)]
        public string NombreCompleto { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IdEmpleado { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string IdSitioLaboral { get; set; }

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
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CajaId { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(200)]
        public string Etapa { get; set; }

        [Key]
        [Column(Order = 8)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Indice { get; set; }

        [Key]
        [Column(Order = 9)]
        [StringLength(200)]
        public string NombreLote { get; set; }

        [Key]
        [Column(Order = 10)]
        [StringLength(200)]
        public string NombreMeta { get; set; }

        public int? Minutos { get; set; }
    }
}
