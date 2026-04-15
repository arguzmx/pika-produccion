namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PermisoModulo")]
    public partial class PermisoModulo
    {
        [Key]
        public int IdPermisoModulo { get; set; }

        [StringLength(50)]
        public string IdEmpleado { get; set; }

        [StringLength(50)]
        public string IdRol { get; set; }

        [Required]
        [StringLength(50)]
        public string IdModuloSistema { get; set; }

        public short TipoAcceso { get; set; }

        public bool Lectura { get; set; }

        public bool Escritura { get; set; }

        public bool Eliminacion { get; set; }

        public bool Administrar { get; set; }
        public virtual Empleado Empleado { get; set; }

        public virtual ModuloSistema ModuloSistema { get; set; }

        public virtual Rol Rol { get; set; }
    }
}
