namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Documento")]
    public partial class Documento
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Documento()
        {
            RutaDocumento = new HashSet<RutaDocumento>();
        }

        [Key]
        public int IdDocumento { get; set; }

        [StringLength(50)]
        public string IdProyecto { get; set; }

        [StringLength(50)]
        public string IdSitioLaboral { get; set; }

        public int IdExpediente { get; set; }

        public int IdCaja { get; set; }

        [Required]
        [StringLength(50)]
        public string IdDocumentoTipoLote { get; set; }

        [Required]
        [StringLength(200)]
        public string CodigoInterno { get; set; }

        [Required]
        [StringLength(200)]
        public string CodigoExterno { get; set; }

        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        public int Indice { get; set; }

        public virtual Caja Caja { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RutaDocumento> RutaDocumento { get; set; }

        public virtual DocumentoTipoLote DocumentoTipoLote { get; set; }

        public virtual EtapaProceso EtapaProceso { get; set; }

        public virtual Expediente Expediente { get; set; }

        public virtual Proyecto Proyecto { get; set; }

        public virtual SitioLaboral SitioLaboral { get; set; }
    }
}
