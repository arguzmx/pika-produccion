namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PermisoEtapaRol")]
    public partial class PermisoEtapaRol
    {
        [Key]
        [Column("PermisoEtapaRol")]
        public int PermisoEtapaRol1 { get; set; }

        [Required]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        [Required]
        [StringLength(50)]
        public string IdRol { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        public bool Ver { get; set; }

        public bool Ejecutar { get; set; }

        public bool Crear { get; set; }

        public bool Eliminar { get; set; }

        public bool CambiarEstado { get; set; }

        public virtual EtapaProceso EtapaProceso { get; set; }

        public virtual Proyecto Proyecto { get; set; }

        public virtual Rol Rol { get; set; }
    }
}
