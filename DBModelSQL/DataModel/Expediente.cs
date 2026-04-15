namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Expediente")]
    public partial class Expediente
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Expediente()
        {
            Documento = new HashSet<Documento>();
            NotaExpediente = new HashSet<NotaExpediente>();
            SeleccionExpediente = new HashSet<SeleccionExpediente>();
        }

        [Key]
        public int IdExpediente { get; set; }

        [Required]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        [Required]
        [StringLength(50)]
        public string IdSitioLaboral { get; set; }

        public int IdCaja { get; set; }

        [Required]
        [StringLength(200)]
        public string CodigoInterno { get; set; }

        [Required]
        [StringLength(200)]
        public string CodigoExterno { get; set; }

        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        public int Indice { get; set; }

        public short Estado { get; set; }

        public string Contenido { get; set; }

        public string Error { get; set; }

        public string Ruta { get; set; }

        [StringLength(100)]
        public string IdImportacion { get; set; }

        public int? ConteoArchivos { get; set; }

        public bool RevisadoQA { get; set; }

        public virtual Caja Caja { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Documento> Documento { get; set; }

        public virtual EtapaProceso EtapaProceso { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<NotaExpediente> NotaExpediente { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SeleccionExpediente> SeleccionExpediente { get; set; }

        public virtual Proyecto Proyecto { get; set; }

        public virtual SitioLaboral SitioLaboral { get; set; }
    }
}
