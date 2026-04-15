namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("VistaExpedienteOrdenServicio")]
    public partial class VistaExpedienteOrdenServicio
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdExpediente { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string IdSitioLaboral { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdCaja { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(200)]
        public string CodigoInterno { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(200)]
        public string CodigoExterno { get; set; }

        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Indice { get; set; }

        [Key]
        [Column(Order = 7)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short Estado { get; set; }

        public string Contenido { get; set; }
    }
}
