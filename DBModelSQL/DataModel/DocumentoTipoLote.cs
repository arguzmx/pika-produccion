namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DocumentoTipoLote")]
    public partial class DocumentoTipoLote
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public DocumentoTipoLote()
        {
            Documento = new HashSet<Documento>();
        }

        [Key]
        [StringLength(50)]
        public string IdDocumentoTipoLote { get; set; }

        [Required]
        [StringLength(50)]
        public string IdTipoLote { get; set; }

        [Required]
        [StringLength(200)]
        public string Nombre { get; set; }

        public bool Obligatorio { get; set; }

        [Required]
        [StringLength(200)]
        public string CSVFormatoSalida { get; set; }

        [Required]
        [StringLength(200)]
        public string CSVResolucion { get; set; }

        [Required]
        [StringLength(200)]
        public string CSVColor { get; set; }

        public int Indice { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Documento> Documento { get; set; }

        public virtual TipoLote TipoLote { get; set; }
    }
}
