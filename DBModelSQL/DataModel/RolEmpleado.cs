namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RolEmpleado")]
    public partial class RolEmpleado
    {
        public RolEmpleado(){
            FechasProyecto=true;    
    }

        [Key]
        public int IdRolEmpleado { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEmpleado { get; set; }

        [Required]
        [StringLength(50)]
        public string IdRol { get; set; }

        [StringLength(50)]
        public string IdProyecto { get; set; }

        [StringLength(50)]
        public string IdSitioLaboral { get; set; }

        public int? IdHorarioLaboral { get; set; }

        public int? IdTurnoHorarioLaboral { get; set; }

        public bool FechasProyecto { get; set; }
        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFinalizacion { get; set; }

        public virtual Empleado Empleado { get; set; }

        public virtual HorarioLaboral HorarioLaboral { get; set; }

        public virtual Proyecto Proyecto { get; set; }

        public virtual Rol Rol { get; set; }

        public virtual SitioLaboral SitioLaboral { get; set; }

        public virtual TurnoHorarioLaboral TurnoHorarioLaboral { get; set; }
    }
}
