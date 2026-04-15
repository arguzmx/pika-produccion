namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("VistaResumenLote")]
    public partial class VistaResumenLote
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
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdCaja { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(200)]
        public string CECaja { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(200)]
        public string CICaja { get; set; }

        [StringLength(50)]
        public string EtapaCaja { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IndiceCaja { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(200)]
        public string CEExpediente { get; set; }

        [Key]
        [Column(Order = 8)]
        [StringLength(200)]
        public string CIExpediente { get; set; }

        [Key]
        [Column(Order = 9)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdExpediente { get; set; }

        [StringLength(50)]
        public string EtapaExpediente { get; set; }

        [Key]
        [Column(Order = 10)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IndiceExpediente { get; set; }

        [Key]
        [Column(Order = 11)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short EstadoCaja { get; set; }

        [StringLength(100)]
        public string IdImportacion { get; set; }

        [Key]
        [Column(Order = 12)]
        public bool RevisadoQA { get; set; }

        public int? ConteoArchivos { get; set; }
    }
}
