namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ListaValoresCampoPlantillaMetadatos
    {
        [Key]
        public int IdListaValoresCampoPlantillaMetadatos { get; set; }

        public int IdCampoPlantillaMetadatos { get; set; }

        [Required]
        [StringLength(500)]
        public string Valor { get; set; }

        public virtual CampoPlantillaMetadatos CampoPlantillaMetadatos { get; set; }
    }
}
