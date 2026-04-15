namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ResultadoMuestreo")]
    public partial class ResultadoMuestreo
    {
        public int ResultadoMuestreoId { get; set; }

        public int Total { get; set; }

        public int Errores { get; set; }

        public int IdHistorialProceso { get; set; }

        public short Estado { get; set; }

        public virtual HistorialProceso HistorialProceso { get; set; }
    }
}
