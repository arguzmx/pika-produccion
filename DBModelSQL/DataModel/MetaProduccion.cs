namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MetaProduccion")]
    public partial class MetaProduccion
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MetaProduccion()
        {
            ElementoMetaProdccion = new HashSet<ElementoMetaProdccion>();
            IndicadorMetaProduccion = new HashSet<IndicadorMetaProduccion>();
            Lote = new HashSet<Lote>();
            MetaDiariaProduccion = new HashSet<MetaDiariaProduccion>();
        }

        [Key]
        public int IdMetaProduccion { get; set; }

        [Required]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        [Required]
        [StringLength(200)]
        public string Nombre { get; set; }

        public DateTime FechaMeta { get; set; }

        public DateTime InicioMeta { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ElementoMetaProdccion> ElementoMetaProdccion { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<IndicadorMetaProduccion> IndicadorMetaProduccion { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Lote> Lote { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MetaDiariaProduccion> MetaDiariaProduccion { get; set; }

        public virtual Proyecto Proyecto { get; set; }
    }
}
