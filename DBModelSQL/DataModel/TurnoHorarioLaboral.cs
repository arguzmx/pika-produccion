namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TurnoHorarioLaboral")]
    public partial class TurnoHorarioLaboral
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TurnoHorarioLaboral()
        {
            DiaHorarioLaboral = new HashSet<DiaHorarioLaboral>();
            RolEmpleado = new HashSet<RolEmpleado>();
        }

        [Key]
        public int IdTurnoHorarioLaboral { get; set; }

        [Required]
        [StringLength(40)]
        public string Nombre { get; set; }

        public int IdHorarioLaboral { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DiaHorarioLaboral> DiaHorarioLaboral { get; set; }

        public virtual HorarioLaboral HorarioLaboral { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RolEmpleado> RolEmpleado { get; set; }
    }
}
