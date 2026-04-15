namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class VistaEstadisticaEmpleadoAbiertos
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(200)]
        public string Etapa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(701)]
        public string NombreCompleto { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime FechaRegistro { get; set; }

        [Key]
        [Column(Order = 3)]
        public DateTime FechaInicio { get; set; }

        public DateTime? FechaFinalizacion { get; set; }

        public int? IntervaloEjecucion { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdHistorialProceso { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdObjetoAsociado { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int TipoObjetoAplicable { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        [StringLength(50)]
        public string IdEtapaProcesoPadre { get; set; }
    }
}
