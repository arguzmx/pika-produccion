namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HistorialCaja")]
    public partial class HistorialCaja
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int idcaja { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(200)]
        public string codigointerno { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(701)]
        public string NombreCompleto { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string IdEmpleado { get; set; }

        [Key]
        [Column(Order = 4)]
        public DateTime FechaInicio { get; set; }

        public DateTime? FechaFinalizacion { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(200)]
        public string etapa { get; set; }
    }
}
