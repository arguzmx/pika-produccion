namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RutaRed")]
    public partial class RutaRed
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public RutaRed()
        {
            RutaDocumento = new HashSet<RutaDocumento>();
        }

        [Key]
        [StringLength(50)]
        public string IdRutaRed { get; set; }

        [Required]
        [StringLength(200)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(500)]
        public string Ruta { get; set; }

        [Required]
        [StringLength(200)]
        public string Usuario { get; set; }

        [Required]
        [StringLength(200)]
        public string Contrasena { get; set; }

        [Required]
        [StringLength(100)]
        public string Dominio { get; set; }

        public short TipoRuta { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RutaDocumento> RutaDocumento { get; set; }
    }
}
