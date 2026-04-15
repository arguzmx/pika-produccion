namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RolSupervisado")]
    public partial class RolSupervisado
    {
        [Key]
        public int IdRolSupervisado { get; set; }

        [Required]
        [StringLength(50)]
        public string IdRolPadre { get; set; }

        [Required]
        [StringLength(50)]
        public string IdRolHijo { get; set; }

        public virtual Rol Rol { get; set; }

        public virtual Rol Rol1 { get; set; }
    }
}
