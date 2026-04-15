namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("IndiceDocumento")]
    public partial class IndiceDocumento
    {
        public int IndiceDocumentoId { get; set; }

        public int IdExpediente { get; set; }

        [Required]
        public string Titulo { get; set; }

        public int Pagina { get; set; }

        public int? IndiceDocumentoPadreId { get; set; }
    }
}
