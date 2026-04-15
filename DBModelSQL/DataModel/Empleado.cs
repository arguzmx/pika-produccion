namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    using System.Xml.Serialization;

    [Table("Empleado")]
    public partial class Empleado
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Empleado()
        {
            Caja = new HashSet<Caja>();
            EventoAsistencia = new HashSet<EventoAsistencia>();
            HistorialMuestreo = new HashSet<HistorialMuestreo>();
            HistorialProceso = new HashSet<HistorialProceso>();
            JustificanteAsistencia = new HashSet<JustificanteAsistencia>();
            JustificanteAsistencia1 = new HashSet<JustificanteAsistencia>();
            NotaCaja = new HashSet<NotaCaja>();
            NotaExpediente = new HashSet<NotaExpediente>();
            PermisoEtapa = new HashSet<PermisoEtapa>();
            PermisoModulo = new HashSet<PermisoModulo>();
            RolEmpleado = new HashSet<RolEmpleado>();
            SeleccionCaja = new HashSet<SeleccionCaja>();
            SeleccionExpediente = new HashSet<SeleccionExpediente>();
        }

        [Key]
        [StringLength(50)]
        public string IdEmpleado { get; set; }

        [Required]
        [StringLength(50)]
        public string IdUnico { get; set; }

        [Required]
        [StringLength(200)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(500)]
        public string Apellidos { get; set; }

        public short Genero { get; set; }

        public DateTime FechaNamiento { get; set; }

        [Required]
        [StringLength(200)]
        public string Contrasena { get; set; }

        public bool DeSistema { get; set; }

        public short Estado { get; set; }

        [Required]
        [StringLength(250)]
        public string Email { get; set; }

        public bool AdministradorSistema { get; set; }

        public string Foto { get; set; }

        [StringLength(11)]
        public string Nss { get; set; }

        [StringLength(18)]
        public string Curp { get; set; }

        [StringLength(50)]
        public string Compania { get; set; }

        [StringLength(30)]
        public string TipoMovimiento { get; set; }

        public DateTime? FechaMovimiento { get; set; }

        [StringLength(50)]
        public string Sdi { get; set; }

        [StringLength(50)]
        public string Puesto { get; set; }

        [StringLength(50)]
        public string NoCreditoInfonavit { get; set; }

        [StringLength(50)]
        public string TipoDescuentoInfonavit { get; set; }

        [Column(TypeName = "smallmoney")]
        public decimal? ValorDescuentoInfonavit { get; set; }

        public short? Edad { get; set; }

        [StringLength(50)]
        public string LugarNacimiento { get; set; }

        public short? EstadoCivil { get; set; }

        [StringLength(50)]
        public string Calle { get; set; }

        [StringLength(50)]
        public string Numero { get; set; }

        [StringLength(50)]
        public string Colonia { get; set; }

        [StringLength(5)]
        public string CP { get; set; }

        [StringLength(50)]
        public string Municipio { get; set; }

        [StringLength(50)]
        public string EstadoDireccion { get; set; }

        [StringLength(50)]
        public string LugarTrabajo { get; set; }

        [StringLength(50)]
        public string ProyectoCliente { get; set; }

        [StringLength(50)]
        public string Solicitante { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<Caja> Caja { get; set; }
     

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<EventoAsistencia> EventoAsistencia { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<HistorialMuestreo> HistorialMuestreo { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<HistorialProceso> HistorialProceso { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<JustificanteAsistencia> JustificanteAsistencia { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<JustificanteAsistencia> JustificanteAsistencia1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<NotaCaja> NotaCaja { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<NotaExpediente> NotaExpediente { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<PermisoEtapa> PermisoEtapa { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<PermisoModulo> PermisoModulo { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<RolEmpleado> RolEmpleado { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<SeleccionCaja> SeleccionCaja { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<SeleccionExpediente> SeleccionExpediente { get; set; }
    }
}
