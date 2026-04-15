namespace DBModelSQL.DataModel
{
    using DBModelSQL.DataModel.Costos;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    using System.Xml.Serialization;

    [Table("Rol")]
    public partial class Rol
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Rol()
        {
            PermisoEtapa = new HashSet<PermisoEtapa>();
            PermisoEtapaRol = new HashSet<PermisoEtapaRol>();
            PermisoModulo = new HashSet<PermisoModulo>();
            RolEmpleado = new HashSet<RolEmpleado>();
            RolSupervisado = new HashSet<RolSupervisado>();
            RolSupervisado1 = new HashSet<RolSupervisado>();
            Costo = 0;
            PeriodoPagoId = PeriodoPago.Mensual;
            MonedaId = Moneda.MXP;
        }

        [Key]
        [StringLength(50)]
        public string IdRol { get; set; }

        [Required]
        [StringLength(200)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(500)]
        public string Descripcion { get; set; }

        public bool EsSupervisor { get; set; }

        [MaxLength(5)]
        [DefaultValue(PeriodoPago.Mensual)]
        public string PeriodoPagoId { get; set; }

        [Required]
        [StringLength(5)]
        [DefaultValue(Moneda.MXP)]
        public string MonedaId { get; set; }

        [Required]
        [Column(TypeName = "Money")]
        [DefaultValue(0)]
        public decimal Costo { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual Moneda Moneda { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual PeriodoPago PeriodoPago { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PermisoEtapa> PermisoEtapa { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PermisoEtapaRol> PermisoEtapaRol { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PermisoModulo> PermisoModulo { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RolEmpleado> RolEmpleado { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RolSupervisado> RolSupervisado { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RolSupervisado> RolSupervisado1 { get; set; }
    }
}
