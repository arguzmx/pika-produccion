namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class EstadisticaExpedientesV1
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdExpediente { get; set; }

        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(200)]
        public string CodigoExpediente { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(250)]
        public string Etapa { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdCaja { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(200)]
        public string CodigoCaja { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdLote { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(200)]
        public string NombreLote { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(200)]
        public string NombreMeta { get; set; }

        [Key]
        [Column(Order = 8)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdMetaProduccion { get; set; }

        [Key]
        [Column(Order = 9)]
        public double Cantidad { get; set; }

        [Key]
        [Column(Order = 10)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short Tipo { get; set; }
    }
}
