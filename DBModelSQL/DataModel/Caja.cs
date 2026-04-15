namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    using System.Xml.Serialization;

    [Table("Caja")]
    public partial class Caja
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Caja()
        {
            ColaProcesamientoAgente = new HashSet<ColaProcesamientoAgente>();
            Documento = new HashSet<Documento>();
            Expediente = new HashSet<Expediente>();
            LogProcesoAgente = new HashSet<LogProcesoAgente>();
            NotaCaja = new HashSet<NotaCaja>();
            SeleccionCaja = new HashSet<SeleccionCaja>();
            SeleccionExpediente = new HashSet<SeleccionExpediente>();
            DigitalizacionAlterna = false;
        }

        [Key]
        public int IdCaja { get; set; }

        [Required]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        [Required]
        [StringLength(50)]
        public string IdSitioLaboral { get; set; }

        public int? IdLote { get; set; }

        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        [Required]
        [StringLength(200)]
        public string CodigoInterno { get; set; }

        [Required]
        [StringLength(200)]
        public string CodigoExterno { get; set; }

        public int Indice { get; set; }

        [StringLength(50)]
        public string IdEmpleado { get; set; }

        public DateTime? FechaAsignacion { get; set; }

        public bool ProcesoFinalizado { get; set; }

        public int ConteoExpedientes { get; set; }

        public short EstadoCaja { get; set; }

        [StringLength(50)]
        public string IdTipoLote { get; set; }

        public bool FisicoLocalizado { get; set; }

        [StringLength(250)]
        public string RutaFisica { get; set; }

        public int ExpedientesFisicos { get; set; }

        public bool DiferenciaFisica { get; set; }

        public int CantidadArchivos { get; set; }

        public int ExpedientesCMS { get; set; }

        [DefaultValue(false)]
        public bool DigitalizacionAlterna { get; set; }

        [Required(AllowEmptyStrings =true)]
        [StringLength(500)]
        
        public string Ruta { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<ColaProcesamientoAgente> ColaProcesamientoAgente { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<Documento> Documento { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<Expediente> Expediente { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<LogProcesoAgente> LogProcesoAgente { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<NotaCaja> NotaCaja { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<SeleccionCaja> SeleccionCaja { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<SeleccionExpediente> SeleccionExpediente { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual Empleado Empleado { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual EtapaProceso EtapaProceso { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual Lote Lote { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual Proyecto Proyecto { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual SitioLaboral SitioLaboral { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual TipoLote TipoLote { get; set; }
    }
}
