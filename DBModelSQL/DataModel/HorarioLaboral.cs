namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HorarioLaboral")]
    public partial class HorarioLaboral
    {

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public HorarioLaboral()
        {
            DiaHorarioLaboral = new HashSet<DiaHorarioLaboral>();
            RolEmpleado = new HashSet<RolEmpleado>();
            IdHorarioLaboral = 0;
        }

        [Key]
        public int IdHorarioLaboral { get; set; }

        [Required]
        [StringLength(200)]
        public string Nombre { get; set; }

        [StringLength(50)]
        public string IdProyecto { get; set; }

        [StringLength(50)]
        public string IdSitioLaboral { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DiaHorarioLaboral> DiaHorarioLaboral { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RolEmpleado> RolEmpleado { get; set; }

    }
}
