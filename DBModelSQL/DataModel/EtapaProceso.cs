namespace DBModelSQL.DataModel
{
    using ControlDefiniciones.enums;
    using DBModelSQL.DataModel.WF;
    using DBModelSQL.DataModel.WF.Plugin;
    using DBModelSQL.DataModel.WF.Security;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    using System.Xml.Serialization;

    [Table("EtapaProceso")]
    public partial class EtapaProceso
    {

        

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public EtapaProceso()
        {
            this.IdEtapaProceso = System.Guid.NewGuid().ToString();
            this.Elminada = false;
            Caja = new HashSet<Caja>();
            DecisionEtapa = new HashSet<DecisionEtapa>();
            DecisionEtapa1 = new HashSet<DecisionEtapa>();
            Documento = new HashSet<Documento>();
            EstadoActualObjeto = new HashSet<EstadoActualObjeto>();
            MuestreoEtapa = new HashSet<MuestreoEtapa>();
            MuestreoEtapa1 = new HashSet<MuestreoEtapa>();
            MuestreoEtapa2 = new HashSet<MuestreoEtapa>();
            EtapaProceso1 = new HashSet<EtapaProceso>();
            Expediente = new HashSet<Expediente>();
            HistorialProceso = new HashSet<HistorialProceso>();
            PermisoEtapa = new HashSet<PermisoEtapa>();
            PermisoEtapaRol = new HashSet<PermisoEtapaRol>();
            SeleccionCaja = new HashSet<SeleccionCaja>();
            SeleccionExpediente = new HashSet<SeleccionExpediente>();
            ClientesWF = new HashSet<WFClient>();
        }

        [Key]
        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        [StringLength(50)]
        public string IdEtapaProcesoPadre { get; set; }

        [Required]
        [StringLength(200)]
        public string Etapa { get; set; }

        [Required]
        [StringLength(500)]
        public string Descripcion { get; set; }

        [Required]
        [DefaultValue(TipoEstadoEtapaProceso.ninguno)]
        public TipoEstadoEtapaProceso TipoEtapaProceso { get;  set; }

        [Required]
        [DefaultValue(TipoActorEtapaProceso.ninguno)]
        public TipoActorEtapaProceso TipoActorEtapaProceso { get;  set; }

        public  Nullable<int> TipoObjetoSistemaId { get; set; }


        public Nullable<int> ProcesoId { get; set; }

        public string TipoProcesoEtapaId { get; set; }

        public string AgenteEjecucionId { get; set; }

        public string TareaAgenteEjecucionId { get; set; }


        public int Indice { get; set; }

        public short Estado { get; set; }

        public short TipoObjetoAplicable { get; set; }

        public bool RequiereRuta { get; set; }

        public bool RequiereValidacionSupervidor { get; set; }

        public short TipoSeleccion { get; set; }

        public short TipoEjecucion { get; set; }

        [Required]
        [StringLength(250)]
        public string EtiquetaReporteo { get; set; }

        public bool Paralela { get; set; }

        public bool VotoComplecion { get; set; }

        public bool RamaComplecion { get; set; }

        public short TipoEtapa { get; set; }

        [Required]
        [StringLength(50)]
        public string IdTipoLote { get; set; }


        [StringLength(50)]
        public string PluginId { get; set; }


        [DefaultValue(false)]
        public bool Elminada { get; set; }


        [JsonIgnore]
        [XmlIgnore]
        public virtual Plugin Plugin { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<Caja> Caja { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<DecisionEtapa> DecisionEtapa { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<DecisionEtapa> DecisionEtapa1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<Documento> Documento { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<EstadoActualObjeto> EstadoActualObjeto { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<MuestreoEtapa> MuestreoEtapa { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<MuestreoEtapa> MuestreoEtapa1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<MuestreoEtapa> MuestreoEtapa2 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<EtapaProceso> EtapaProceso1 { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual EtapaProceso EtapaProceso2 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<Expediente> Expediente { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<HistorialProceso> HistorialProceso { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<PermisoEtapa> PermisoEtapa { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<PermisoEtapaRol> PermisoEtapaRol { get; set; }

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
        public virtual TipoLote TipoLote { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual TipoObjetoSistema TipoObjetoSistema { get; set; }

      [JsonIgnore]
        [XmlIgnore]
        public virtual TipoProcesoEtapa TipoProcesoEtapa { get; set; }


        [JsonIgnore]
        [XmlIgnore]
        public virtual Proceso Proceso { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<WFClient> ClientesWF { get; set; }

    }
}
