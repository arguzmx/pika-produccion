namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Lote")]
    public partial class Lote
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Lote()
        {
            Caja = new HashSet<Caja>();
            EstadisticaLote = new HashSet<EstadisticaLote>();
            SeleccionCaja = new HashSet<SeleccionCaja>();
            SeleccionExpediente = new HashSet<SeleccionExpediente>();
        }

        [Key]
        public int IdLote { get; set; }

        [Required]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        [Required]
        [StringLength(50)]
        public string IdSitioLaboral { get; set; }

        [Required]
        [StringLength(50)]
        public string IdTipoLote { get; set; }

        [Required]
        [StringLength(200)]
        public string Nombre { get; set; }

        public DateTime FechaCreacion { get; set; }

        public short Estado { get; set; }

        public int Indice { get; set; }

        public int? IdMetaProduccion { get; set; }

        public bool? OrdenServicio { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Caja> Caja { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EstadisticaLote> EstadisticaLote { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SeleccionCaja> SeleccionCaja { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SeleccionExpediente> SeleccionExpediente { get; set; }

        public virtual MetaProduccion MetaProduccion { get; set; }

        public virtual Proyecto Proyecto { get; set; }

        public virtual SitioLaboral SitioLaboral { get; set; }

        public virtual TipoLote TipoLote { get; set; }
    }
}
