namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RutaDocumento")]
    public partial class RutaDocumento
    {
        [Key]
        public int IdRutaDocumento { get; set; }

        [Required]
        [StringLength(50)]
        public string IdRutaRed { get; set; }

        public int IdDocumento { get; set; }

        public virtual Documento Documento { get; set; }

        public virtual RutaRed RutaRed { get; set; }
    }
}
