namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class PlantillaMetadatos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public PlantillaMetadatos()
        {
            CampoPlantillaMetadatos = new HashSet<CampoPlantillaMetadatos>();
            ProyectoPlantillaMetadatos = new HashSet<ProyectoPlantillaMetadatos>();
        }

        [Key]
        public int IdPlantillaMetadatos { get; set; }

        [Required]
        [StringLength(200)]
        public string Nombre { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CampoPlantillaMetadatos> CampoPlantillaMetadatos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ProyectoPlantillaMetadatos> ProyectoPlantillaMetadatos { get; set; }
    }
}
