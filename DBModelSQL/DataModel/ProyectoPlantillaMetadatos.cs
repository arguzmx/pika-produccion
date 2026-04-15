namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ProyectoPlantillaMetadatos
    {
        [Key]
        public int IdProyectoPlantillaMetadatos { get; set; }

        [Required]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        public int IdPlantillaMetadatos { get; set; }

        public virtual PlantillaMetadatos PlantillaMetadatos { get; set; }

        public virtual Proyecto Proyecto { get; set; }
    }
}
