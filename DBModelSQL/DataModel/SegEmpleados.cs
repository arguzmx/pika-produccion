namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class SegEmpleados
    {
        [Key]
        [StringLength(20)]
        public string RFC { get; set; }

        [StringLength(20)]
        public string ID_EMPLEADO { get; set; }

        [StringLength(20)]
        public string CURP { get; set; }

        [StringLength(100)]
        public string NOMBRE { get; set; }

        [StringLength(100)]
        public string APP { get; set; }

        [StringLength(100)]
        public string APM { get; set; }

        [StringLength(20)]
        public string SECCION { get; set; }
    }
}
