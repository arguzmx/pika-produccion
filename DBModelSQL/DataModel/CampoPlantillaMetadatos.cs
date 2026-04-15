namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CampoPlantillaMetadatos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CampoPlantillaMetadatos()
        {
            ListaValoresCampoPlantillaMetadatos = new HashSet<ListaValoresCampoPlantillaMetadatos>();
        }

        [Key]
        public int IdCampoPlantillaMetadatos { get; set; }

        public int IdPlantillaMetadatos { get; set; }

        [Required]
        [StringLength(200)]
        public string Nombre { get; set; }

        public int Indice { get; set; }

        public int TipoDato { get; set; }

        public string Default { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ListaValoresCampoPlantillaMetadatos> ListaValoresCampoPlantillaMetadatos { get; set; }

        public virtual PlantillaMetadatos PlantillaMetadatos { get; set; }
    }
}
