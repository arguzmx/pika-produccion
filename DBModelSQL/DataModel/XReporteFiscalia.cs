namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("XReporteFiscalia")]
    public partial class XReporteFiscalia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ReporteFiscaliaId { get; set; }

        [StringLength(250)]
        public string Etapa { get; set; }

        public int? Cajas { get; set; }

        public int? Expedientes { get; set; }

        public int? Paginas { get; set; }

        public int ExpedientesLF { get; set; }

        public int PaginasLF { get; set; }
    }
}
