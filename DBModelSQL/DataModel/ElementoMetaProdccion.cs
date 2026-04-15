namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ElementoMetaProdccion")]
    public partial class ElementoMetaProdccion
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ElementoMetaProdccion()
        {
            ContribucionIndicadorMetaProduccion = new HashSet<ContribucionIndicadorMetaProduccion>();
            IndicadorMetaProduccion = new HashSet<IndicadorMetaProduccion>();
        }

        [Key]
        public int IdElementoMetaProdccion { get; set; }

        public short Tipo { get; set; }

        public double Cantidad { get; set; }

        public int? IdMetaProduccion { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ContribucionIndicadorMetaProduccion> ContribucionIndicadorMetaProduccion { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<IndicadorMetaProduccion> IndicadorMetaProduccion { get; set; }

        public virtual MetaProduccion MetaProduccion { get; set; }
    }
}
