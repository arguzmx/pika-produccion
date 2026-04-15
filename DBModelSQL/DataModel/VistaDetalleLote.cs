namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("VistaDetalleLote")]
    public partial class VistaDetalleLote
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

        [StringLength(50)]
        public string EtapaCaja { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IndiceCaja { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(200)]
        public string CEExpediente { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(200)]
        public string CIExpediente { get; set; }

        [StringLength(50)]
        public string EtapaExpediente { get; set; }

        [Key]
        [Column(Order = 8)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IndiceExpediente { get; set; }

        [Key]
        [Column(Order = 9)]
        [StringLength(200)]
        public string CEDocumento { get; set; }

        [Key]
        [Column(Order = 10)]
        [StringLength(200)]
        public string CIDocumento { get; set; }

        [StringLength(50)]
        public string EtapaDocumento { get; set; }

        [Key]
        [Column(Order = 11)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IndiceDocumento { get; set; }

        [Key]
        [Column(Order = 12)]
        [StringLength(200)]
        public string NombreDocumento { get; set; }
    }
}
