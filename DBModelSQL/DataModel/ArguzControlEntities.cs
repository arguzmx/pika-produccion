namespace DBModelSQL.DataModel
{
    using System;
    using System.Data.Entity;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    using DBModelSQL.DataModel.WF.Security;
    using DBModelSQL.DataModel.WF;
    using DBModelSQL.DataModel.WF.Plugin;
    using DBModelSQL.DataModel.Inventario;
    using DBModelSQL.DataModel.Costos;
    using DBModelSQL.DataModel.kpi;

    public partial class ARGUZCTLEntities : DbContext
    {
        public ARGUZCTLEntities()
            : base("name=ArguzControlEntities")
        {
        }





        #region KPI

        public virtual DbSet<Indicator> KPIs { get; set; }

        public virtual DbSet<IndicatorType> KPITypes { get; set; }
        public virtual DbSet<ChartType> ChartTypes { get; set; }
        public virtual DbSet<UserDashboardKPI> UserDashboardKPIs { get; set; }
        public virtual DbSet<IndicatorColumnDef> IndicatorColumnDefs { get; set; }

        public virtual DbSet<IndicatorParam> IndicatorParams { get; set; }
        #endregion

        #region Costos

        public virtual DbSet<ConversionMoneda> ConversionesMoneda { get; set; }
        public virtual DbSet<Moneda> Monedas { get; set; }
        public virtual DbSet<PeriodoPago> PeriodosPago { get; set; }
        public virtual DbSet<CostoRolProyecto> CostoRolesProyecto { get; set; }
        public virtual DbSet<CostoProyecto> CostosProyecto { get; set; }
        public virtual DbSet<CostoInventarioProyecto> CostosInventarioProyecto { get; set; }
        public virtual DbSet<CategoriaCosto> CategoriasCosto { get; set; }
        public virtual DbSet<TipoCosto> TiposCosto { get; set; }

        #endregion


        #region Inventario
        public virtual DbSet<CategoriaInventario> CategoriasInventario { get; set; }
        public virtual DbSet<TipoActivoInventario> TipoActivoInventario { get; set; }
        public virtual DbSet<ActivoInventario> ActivosInventario { get; set; }
        public virtual DbSet<InventarioProyecto> InventarioProyectos { get; set; }

        #endregion

        #region Agentes Remotos
        public virtual DbSet<AgenteRemoto.AgenteRemoto> AgentesRemoto { get; set; }
        public virtual DbSet<AgenteRemoto.PluginAgenteRemoto> PluginsAgenteRemoto { get; set; }
        public virtual DbSet<AgenteRemoto.ConfiguracionPluginAgente> ConfiguracionPluginAgentesRemoto { get; set; }

        #endregion


        #region WorkFlowKiosk
        public virtual DbSet<WFClient> ClientesWF { get; set; }

        public virtual DbSet<VerificacionCaptura> VerificacionCaptura { get; set; }

        public virtual DbSet<VerificacionCapturaItem> VerificacionCapturaItems { get; set; }


        #endregion

        public virtual DbSet<ConfiguracionSistema> ConfiguracionSistema { get; set; }

        public virtual DbSet<ProyectoQAEstapa> ProyectosQAEstapas { get; set; }

        public virtual DbSet<ProyectoQAInfo> ProyectosQAInfo { get; set; }

        public virtual DbSet<SeleccionQA> SeleccionesQA { get; set; }
        public virtual DbSet<TipoProcesoEtapa> TiposProcesoEtapa { get; set; }

        public virtual DbSet<InstanciaProceso> InstanciasProceso { get; set; }

        public virtual DbSet<TipoObjetoSistema> TiposObjetoSistema { get; set; }
        public virtual DbSet<ElementoSeleccionQA> ElementosSeleccionQA { get; set; }

        public virtual DbSet<DefectosSeleccionQA> DefectosSeleccionQA { get; set; }

        public virtual DbSet<Caja> Caja { get; set; }
        public virtual DbSet<CampoPlantillaMetadatos> CampoPlantillaMetadatos { get; set; }
        public virtual DbSet<ColaProcesamientoAgente> ColaProcesamientoAgente { get; set; }
        public virtual DbSet<ContribucionIndicadorMetaProduccion> ContribucionIndicadorMetaProduccion { get; set; }
        public virtual DbSet<DecisionEtapa> DecisionEtapa { get; set; }
        public virtual DbSet<DiaHorarioLaboral> DiaHorarioLaboral { get; set; }
        public virtual DbSet<Documento> Documento { get; set; }
        public virtual DbSet<DocumentoTipoLote> DocumentoTipoLote { get; set; }
        public virtual DbSet<ElementoMetaProdccion> ElementoMetaProdccion { get; set; }
        public virtual DbSet<Empleado> Empleado { get; set; }
        public virtual DbSet<EstadisticaLote> EstadisticaLote { get; set; }
        public virtual DbSet<EstadoActualObjeto> EstadoActualObjeto { get; set; }
        public virtual DbSet<EtapaProceso> EtapaProceso { get; set; }
        public virtual DbSet<Plugin> WFPlugins { get; set; }
        public virtual DbSet<ConfiguracionPlugin> ConfiguracionesPlugin { get; set; }
        public virtual DbSet<EventoAsistencia> EventoAsistencia { get; set; }
        public virtual DbSet<Expediente> Expediente { get; set; }
        public virtual DbSet<HistorialMuestreo> HistorialMuestreo { get; set; }
        public virtual DbSet<HistorialProceso> HistorialProceso { get; set; }
        public virtual DbSet<ErrorProceso> ErroresProceso { get; set; }
        public virtual DbSet<HorarioLaboral> HorarioLaboral { get; set; }

        public virtual DbSet<HorarioProyecto> HorariosProyecto { get; set; }

        public virtual DbSet<IndicadorMetaProduccion> IndicadorMetaProduccion { get; set; }
        public virtual DbSet<IndiceDocumento> IndiceDocumento { get; set; }
        public virtual DbSet<JustificanteAsistencia> JustificanteAsistencia { get; set; }
        public virtual DbSet<ListaValoresCampoPlantillaMetadatos> ListaValoresCampoPlantillaMetadatos { get; set; }
        public virtual DbSet<LogProcesoAgente> LogProcesoAgente { get; set; }
        public virtual DbSet<Lote> Lote { get; set; }
        public virtual DbSet<LoteProyecto> LoteProyecto { get; set; }
        public virtual DbSet<MetaDiariaProduccion> MetaDiariaProduccion { get; set; }
        public virtual DbSet<MetaProduccion> MetaProduccion { get; set; }
        public virtual DbSet<ModuloSistema> ModuloSistema { get; set; }
        public virtual DbSet<MuestreoEtapa> MuestreoEtapa { get; set; }
        public virtual DbSet<NotaCaja> NotaCaja { get; set; }
        public virtual DbSet<NotaExpediente> NotaExpediente { get; set; }
        public virtual DbSet<PermisoEtapa> PermisoEtapa { get; set; }
        public virtual DbSet<PermisoEtapaRol> PermisoEtapaRol { get; set; }
        public virtual DbSet<PermisoModulo> PermisoModulo { get; set; }
        public virtual DbSet<PlantillaMetadatos> PlantillaMetadatos { get; set; }
        public virtual DbSet<Proyecto> Proyecto { get; set; }
        public virtual DbSet<ProyectoPlantillaMetadatos> ProyectoPlantillaMetadatos { get; set; }
        public virtual DbSet<ResultadoMuestreo> ResultadoMuestreo { get; set; }
        public virtual DbSet<Rol> Rol { get; set; }
        public virtual DbSet<RolEmpleado> RolEmpleado { get; set; }
        public virtual DbSet<RolSupervisado> RolSupervisado { get; set; }
        public virtual DbSet<RutaDocumento> RutaDocumento { get; set; }
        public virtual DbSet<RutaRed> RutaRed { get; set; }
        public virtual DbSet<SegEmpleados> SegEmpleados { get; set; }
        public virtual DbSet<SeleccionCaja> SeleccionCaja { get; set; }
        public virtual DbSet<SeleccionExpediente> SeleccionExpediente { get; set; }
        public virtual DbSet<SitioLaboral> SitioLaboral { get; set; }

        public DbSet<SesionPermanente> SesionesPermanentes { get; set; }

        public virtual DbSet<TipoLote> TipoLote { get; set; }
        public virtual DbSet<TurnoHorarioLaboral> TurnoHorarioLaboral { get; set; }
        public virtual DbSet<XReporteFiscalia> XReporteFiscalia { get; set; }
        public virtual DbSet<FolderLF> FolderLF { get; set; }
        public virtual DbSet<EstadisticaExpedientesV1> EstadisticaExpedientesV1 { get; set; }
        public virtual DbSet<EstadisticaProcesoV1> EstadisticaProcesoV1 { get; set; }
        public virtual DbSet<HistorialCaja> HistorialCaja { get; set; }
        public virtual DbSet<LotesProyecto> LotesProyecto { get; set; }
        public virtual DbSet<VistaDetalleLote> VistaDetalleLote { get; set; }
        public virtual DbSet<VistaEstadisticaEmpleadoAbiertos> VistaEstadisticaEmpleadoAbiertos { get; set; }
        public virtual DbSet<VistaEstadisticaEmpleadoFinalizados> VistaEstadisticaEmpleadoFinalizados { get; set; }
        public virtual DbSet<VistaEstadoActualCaja> VistaEstadoActualCaja { get; set; }
        public virtual DbSet<VistaExpedienteOrdenServicio> VistaExpedienteOrdenServicio { get; set; }
        public virtual DbSet<VistaHistorialCaja> VistaHistorialCaja { get; set; }
        public virtual DbSet<VistaProcesoActualCaja> VistaProcesoActualCaja { get; set; }
        public virtual DbSet<VistaReporteEjecucionActual> VistaReporteEjecucionActual { get; set; }
        public virtual DbSet<VistaReporteHistorial> VistaReporteHistorial { get; set; }
        public virtual DbSet<VistaResumenCajas> VistaResumenCajas { get; set; }
        public virtual DbSet<VistaResumenLote> VistaResumenLote { get; set; }

        public virtual DbSet<DefectoEtapaLote> DefectosEtapaLote { get; set; }

        public virtual DbSet<HistorialDefectos> HistorialDefectos { get; set; }


        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {

            modelBuilder.Entity<WFClient>().HasMany<EtapaProceso>(s => s.Etapas).WithMany(x => x.ClientesWF)
                .Map(i => { i.MapLeftKey("WFClientId"); i.MapRightKey("IdEtapaProceso"); i.ToTable("WFEtapasCliente"); });


            modelBuilder.Entity<WFClient>().HasMany<TipoLote>(s => s.TiposLote).WithMany(x => x.ClientesWF)
                .Map(i => { i.MapLeftKey("WFClientId"); i.MapRightKey("IdTipoLote"); i.ToTable("WFTiposLoteCliente"); });


            modelBuilder.Entity<InstanciaProceso>().
                HasOptional(e => e.ProcesoPadre).
                WithMany().
                HasForeignKey(k => k.PadreId); 

            modelBuilder.Entity<Caja>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<Caja>()
                .Property(e => e.IdSitioLaboral)
                .IsUnicode(false);

            modelBuilder.Entity<Caja>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<Caja>()
                .Property(e => e.CodigoInterno)
                .IsUnicode(false);

            modelBuilder.Entity<Caja>()
                .Property(e => e.CodigoExterno)
                .IsUnicode(false);

            modelBuilder.Entity<Caja>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<Caja>()
                .Property(e => e.IdTipoLote)
                .IsUnicode(false);

            modelBuilder.Entity<Caja>()
                .Property(e => e.RutaFisica)
                .IsUnicode(false);

            modelBuilder.Entity<Caja>()
                .Property(e => e.Ruta)
                .IsUnicode(false);

            modelBuilder.Entity<Caja>()
                .HasMany(e => e.ColaProcesamientoAgente)
                .WithRequired(e => e.Caja)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Caja>()
                .HasMany(e => e.Documento)
                .WithRequired(e => e.Caja)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Caja>()
                .HasMany(e => e.Expediente)
                .WithRequired(e => e.Caja)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Caja>()
                .HasMany(e => e.LogProcesoAgente)
                .WithRequired(e => e.Caja)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Caja>()
                .HasMany(e => e.NotaCaja)
                .WithRequired(e => e.Caja)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Caja>()
                .HasMany(e => e.SeleccionCaja)
                .WithRequired(e => e.Caja)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Caja>()
                .HasMany(e => e.SeleccionExpediente)
                .WithRequired(e => e.Caja)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CampoPlantillaMetadatos>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<CampoPlantillaMetadatos>()
                .Property(e => e.Default)
                .IsUnicode(false);

            modelBuilder.Entity<CampoPlantillaMetadatos>()
                .HasMany(e => e.ListaValoresCampoPlantillaMetadatos)
                .WithRequired(e => e.CampoPlantillaMetadatos)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ColaProcesamientoAgente>()
                .Property(e => e.IdAgente)
                .IsUnicode(false);

            modelBuilder.Entity<DecisionEtapa>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<DecisionEtapa>()
                .Property(e => e.Texto)
                .IsUnicode(false);

            modelBuilder.Entity<DecisionEtapa>()
                .Property(e => e.IdEtapaProcesoLink)
                .IsUnicode(false);

            modelBuilder.Entity<Documento>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<Documento>()
                .Property(e => e.IdSitioLaboral)
                .IsUnicode(false);

            modelBuilder.Entity<Documento>()
                .Property(e => e.IdDocumentoTipoLote)
                .IsUnicode(false);

            modelBuilder.Entity<Documento>()
                .Property(e => e.CodigoInterno)
                .IsUnicode(false);

            modelBuilder.Entity<Documento>()
                .Property(e => e.CodigoExterno)
                .IsUnicode(false);

            modelBuilder.Entity<Documento>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<Documento>()
                .HasMany(e => e.RutaDocumento)
                .WithRequired(e => e.Documento)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<DocumentoTipoLote>()
                .Property(e => e.IdDocumentoTipoLote)
                .IsUnicode(false);

            modelBuilder.Entity<DocumentoTipoLote>()
                .Property(e => e.IdTipoLote)
                .IsUnicode(false);

            modelBuilder.Entity<DocumentoTipoLote>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<DocumentoTipoLote>()
                .Property(e => e.CSVFormatoSalida)
                .IsUnicode(false);

            modelBuilder.Entity<DocumentoTipoLote>()
                .Property(e => e.CSVResolucion)
                .IsUnicode(false);

            modelBuilder.Entity<DocumentoTipoLote>()
                .Property(e => e.CSVColor)
                .IsUnicode(false);

            modelBuilder.Entity<DocumentoTipoLote>()
                .HasMany(e => e.Documento)
                .WithRequired(e => e.DocumentoTipoLote)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ElementoMetaProdccion>()
                .HasMany(e => e.IndicadorMetaProduccion)
                .WithRequired(e => e.ElementoMetaProdccion)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.IdUnico)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.Apellidos)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.Contrasena)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.Email)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.Foto)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.Nss)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.Curp)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.Compania)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.TipoMovimiento)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.Sdi)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.Puesto)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.NoCreditoInfonavit)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.TipoDescuentoInfonavit)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.ValorDescuentoInfonavit)
                .HasPrecision(10, 4);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.LugarNacimiento)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.Calle)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.Numero)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.Colonia)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.CP)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.Municipio)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.EstadoDireccion)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.LugarTrabajo)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.ProyectoCliente)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .Property(e => e.Solicitante)
                .IsUnicode(false);

            modelBuilder.Entity<Empleado>()
                .HasMany(e => e.EventoAsistencia)
                .WithRequired(e => e.Empleado)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Empleado>()
                .HasMany(e => e.HistorialProceso)
                .WithRequired(e => e.Empleado)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Empleado>()
                .HasMany(e => e.JustificanteAsistencia)
                .WithOptional(e => e.Empleado)
                .HasForeignKey(e => e.IdEmpleadoCreador);

            modelBuilder.Entity<Empleado>()
                .HasMany(e => e.JustificanteAsistencia1)
                .WithRequired(e => e.Empleado1)
                .HasForeignKey(e => e.IdEmpleadoJustificado)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Empleado>()
                .HasMany(e => e.NotaCaja)
                .WithRequired(e => e.Empleado)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Empleado>()
                .HasMany(e => e.NotaExpediente)
                .WithRequired(e => e.Empleado)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Empleado>()
                .HasMany(e => e.RolEmpleado)
                .WithRequired(e => e.Empleado)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Empleado>()
                .HasMany(e => e.SeleccionCaja)
                .WithRequired(e => e.Empleado)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Empleado>()
                .HasMany(e => e.SeleccionExpediente)
                .WithRequired(e => e.Empleado)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<EstadisticaLote>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<EstadisticaLote>()
                .Property(e => e.IdSitioLaboral)
                .IsUnicode(false);

            modelBuilder.Entity<EstadisticaLote>()
                .Property(e => e.Tipo)
                .IsUnicode(false);

            modelBuilder.Entity<EstadisticaLote>()
                .Property(e => e.Estado)
                .IsUnicode(false);

            modelBuilder.Entity<EstadoActualObjeto>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<EstadoActualObjeto>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<EtapaProceso>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<EtapaProceso>()
                .Property(e => e.IdEtapaProcesoPadre)
                .IsUnicode(false);

            modelBuilder.Entity<EtapaProceso>()
                .Property(e => e.Etapa)
                .IsUnicode(false);

            modelBuilder.Entity<EtapaProceso>()
                .Property(e => e.Descripcion)
                .IsUnicode(false);

            modelBuilder.Entity<EtapaProceso>()
                .Property(e => e.EtiquetaReporteo)
                .IsUnicode(false);

            modelBuilder.Entity<EtapaProceso>()
                .Property(e => e.IdTipoLote)
                .IsUnicode(false);

            modelBuilder.Entity<EtapaProceso>()
                .HasMany(e => e.DecisionEtapa)
                .WithRequired(e => e.EtapaProceso)
                .HasForeignKey(e => e.IdEtapaProcesoLink)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<EtapaProceso>()
                .HasMany(e => e.DecisionEtapa1)
                .WithRequired(e => e.EtapaProceso1)
                .HasForeignKey(e => e.IdEtapaProceso)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<EtapaProceso>()
                .HasMany(e => e.EstadoActualObjeto)
                .WithRequired(e => e.EtapaProceso)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<EtapaProceso>()
                .HasMany(e => e.MuestreoEtapa)
                .WithOptional(e => e.EtapaProceso)
                .HasForeignKey(e => e.IdEtapaProcesoAprobado);

            modelBuilder.Entity<EtapaProceso>()
                .HasMany(e => e.MuestreoEtapa1)
                .WithOptional(e => e.EtapaProceso1)
                .HasForeignKey(e => e.IdEtapaProcesoDeclinado);

            modelBuilder.Entity<EtapaProceso>()
                .HasMany(e => e.MuestreoEtapa2)
                .WithRequired(e => e.EtapaProceso2)
                .HasForeignKey(e => e.IdEtapaProceso)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<EtapaProceso>()
                .HasMany(e => e.EtapaProceso1)
                .WithOptional(e => e.EtapaProceso2)
                .HasForeignKey(e => e.IdEtapaProcesoPadre);

            modelBuilder.Entity<EtapaProceso>()
                .HasMany(e => e.HistorialProceso)
                .WithRequired(e => e.EtapaProceso)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<EtapaProceso>()
                .HasMany(e => e.PermisoEtapa)
                .WithRequired(e => e.EtapaProceso)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<EtapaProceso>()
                .HasMany(e => e.PermisoEtapaRol)
                .WithRequired(e => e.EtapaProceso)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<EtapaProceso>()
                .HasMany(e => e.SeleccionCaja)
                .WithRequired(e => e.EtapaProceso)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<EtapaProceso>()
                .HasMany(e => e.SeleccionExpediente)
                .WithRequired(e => e.EtapaProceso)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<EventoAsistencia>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<EventoAsistencia>()
                .Property(e => e.IdSitioLaboral)
                .IsUnicode(false);

            modelBuilder.Entity<EventoAsistencia>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<Expediente>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<Expediente>()
                .Property(e => e.IdSitioLaboral)
                .IsUnicode(false);

            modelBuilder.Entity<Expediente>()
                .Property(e => e.CodigoInterno)
                .IsUnicode(false);

            modelBuilder.Entity<Expediente>()
                .Property(e => e.CodigoExterno)
                .IsUnicode(false);

            modelBuilder.Entity<Expediente>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<Expediente>()
                .Property(e => e.Contenido)
                .IsUnicode(false);

            modelBuilder.Entity<Expediente>()
                .Property(e => e.Error)
                .IsUnicode(false);

            modelBuilder.Entity<Expediente>()
                .Property(e => e.Ruta)
                .IsUnicode(false);

            modelBuilder.Entity<Expediente>()
                .Property(e => e.IdImportacion)
                .IsUnicode(false);

            modelBuilder.Entity<Expediente>()
                .HasMany(e => e.Documento)
                .WithRequired(e => e.Expediente)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Expediente>()
                .HasMany(e => e.NotaExpediente)
                .WithRequired(e => e.Expediente)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Expediente>()
                .HasMany(e => e.SeleccionExpediente)
                .WithRequired(e => e.Expediente)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<HistorialMuestreo>()
                .Property(e => e.Defectos)
                .IsUnicode(false);

            modelBuilder.Entity<HistorialMuestreo>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<HistorialProceso>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<HistorialProceso>()
                .Property(e => e.IdSitioLaboral)
                .IsUnicode(false);

            modelBuilder.Entity<HistorialProceso>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<HistorialProceso>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<HistorialProceso>()
                .Property(e => e.IdEmpleadosAdicionales)
                .IsUnicode(false);

            modelBuilder.Entity<HistorialProceso>()
                .HasMany(e => e.HistorialMuestreo)
                .WithRequired(e => e.HistorialProceso)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<HistorialProceso>()
                .HasMany(e => e.ResultadoMuestreo)
                .WithRequired(e => e.HistorialProceso)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<HorarioLaboral>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<HorarioLaboral>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<HorarioLaboral>()
                .Property(e => e.IdSitioLaboral)
                .IsUnicode(false);

        
            modelBuilder.Entity<IndicadorMetaProduccion>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<IndiceDocumento>()
                .Property(e => e.Titulo)
                .IsUnicode(false);

            modelBuilder.Entity<JustificanteAsistencia>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<JustificanteAsistencia>()
                .Property(e => e.IdSitioLaboral)
                .IsUnicode(false);

            modelBuilder.Entity<JustificanteAsistencia>()
                .Property(e => e.Motivo)
                .IsUnicode(false);

            modelBuilder.Entity<JustificanteAsistencia>()
                .Property(e => e.IdEmpleadoJustificado)
                .IsUnicode(false);

            modelBuilder.Entity<JustificanteAsistencia>()
                .Property(e => e.IdEmpleadoCreador)
                .IsUnicode(false);

            modelBuilder.Entity<ListaValoresCampoPlantillaMetadatos>()
                .Property(e => e.Valor)
                .IsUnicode(false);

            modelBuilder.Entity<LogProcesoAgente>()
                .Property(e => e.IdAgente)
                .IsUnicode(false);

            modelBuilder.Entity<LogProcesoAgente>()
                .Property(e => e.Bitacora)
                .IsUnicode(false);

            modelBuilder.Entity<Lote>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<Lote>()
                .Property(e => e.IdSitioLaboral)
                .IsUnicode(false);

            modelBuilder.Entity<Lote>()
                .Property(e => e.IdTipoLote)
                .IsUnicode(false);

            modelBuilder.Entity<Lote>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<Lote>()
                .HasMany(e => e.EstadisticaLote)
                .WithRequired(e => e.Lote)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Lote>()
                .HasMany(e => e.SeleccionCaja)
                .WithRequired(e => e.Lote)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Lote>()
                .HasMany(e => e.SeleccionExpediente)
                .WithRequired(e => e.Lote)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<LoteProyecto>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<LoteProyecto>()
                .Property(e => e.IdTipoLote)
                .IsUnicode(false);

            modelBuilder.Entity<MetaDiariaProduccion>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<MetaDiariaProduccion>()
                .Property(e => e.Etapa)
                .IsUnicode(false);

            modelBuilder.Entity<MetaProduccion>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<MetaProduccion>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<MetaProduccion>()
                .HasMany(e => e.IndicadorMetaProduccion)
                .WithRequired(e => e.MetaProduccion)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MetaProduccion>()
                .HasMany(e => e.MetaDiariaProduccion)
                .WithRequired(e => e.MetaProduccion)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ModuloSistema>()
                .Property(e => e.IdModuloSistema)
                .IsUnicode(false);

            modelBuilder.Entity<ModuloSistema>()
                .Property(e => e.NombreModulo)
                .IsUnicode(false);

            modelBuilder.Entity<ModuloSistema>()
                .Property(e => e.Area)
                .IsUnicode(false);

            modelBuilder.Entity<ModuloSistema>()
                .Property(e => e.Controlador)
                .IsUnicode(false);

            modelBuilder.Entity<ModuloSistema>()
                .Property(e => e.Accion)
                .IsUnicode(false);

            modelBuilder.Entity<ModuloSistema>()
                .Property(e => e.Icono)
                .IsUnicode(false);

            modelBuilder.Entity<ModuloSistema>()
                .Property(e => e.IdModuloSistemaPadre)
                .IsUnicode(false);

            modelBuilder.Entity<ModuloSistema>()
                .HasMany(e => e.ModuloSistema1)
                .WithOptional(e => e.ModuloSistema2)
                .HasForeignKey(e => e.IdModuloSistemaPadre);

            modelBuilder.Entity<ModuloSistema>()
                .HasMany(e => e.PermisoModulo)
                .WithRequired(e => e.ModuloSistema)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MuestreoEtapa>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<MuestreoEtapa>()
                .Property(e => e.Porcentaje)
                .HasPrecision(18, 0);

            modelBuilder.Entity<MuestreoEtapa>()
                .Property(e => e.TipoMuestreo)
                .IsUnicode(false);

            modelBuilder.Entity<MuestreoEtapa>()
                .Property(e => e.ProcentajeLimiteDefectos)
                .HasPrecision(18, 0);

            modelBuilder.Entity<MuestreoEtapa>()
                .Property(e => e.IdEtapaProcesoAprobado)
                .IsUnicode(false);

            modelBuilder.Entity<MuestreoEtapa>()
                .Property(e => e.IdEtapaProcesoDeclinado)
                .IsUnicode(false);

            modelBuilder.Entity<NotaCaja>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<NotaCaja>()
                .Property(e => e.TipoNota)
                .IsUnicode(false);

            modelBuilder.Entity<NotaCaja>()
                .Property(e => e.Nota)
                .IsUnicode(false);

            modelBuilder.Entity<NotaExpediente>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<NotaExpediente>()
                .Property(e => e.TipoNota)
                .IsUnicode(false);

            modelBuilder.Entity<NotaExpediente>()
                .Property(e => e.Nota)
                .IsUnicode(false);

            modelBuilder.Entity<PermisoEtapa>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<PermisoEtapa>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<PermisoEtapa>()
                .Property(e => e.IdRol)
                .IsUnicode(false);

            modelBuilder.Entity<PermisoEtapaRol>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<PermisoEtapaRol>()
                .Property(e => e.IdRol)
                .IsUnicode(false);

            modelBuilder.Entity<PermisoEtapaRol>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<PermisoModulo>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<PermisoModulo>()
                .Property(e => e.IdRol)
                .IsUnicode(false);

            modelBuilder.Entity<PermisoModulo>()
                .Property(e => e.IdModuloSistema)
                .IsUnicode(false);

            modelBuilder.Entity<PlantillaMetadatos>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<PlantillaMetadatos>()
                .HasMany(e => e.CampoPlantillaMetadatos)
                .WithRequired(e => e.PlantillaMetadatos)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<PlantillaMetadatos>()
                .HasMany(e => e.ProyectoPlantillaMetadatos)
                .WithRequired(e => e.PlantillaMetadatos)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Proyecto>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<Proyecto>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<Proyecto>()
                .Property(e => e.NombreSupervisor)
                .IsUnicode(false);

            modelBuilder.Entity<Proyecto>()
                .Property(e => e.Telefono)
                .IsUnicode(false);

            modelBuilder.Entity<Proyecto>()
                .Property(e => e.Email)
                .IsUnicode(false);

            modelBuilder.Entity<Proyecto>()
                .Property(e => e.Direccion)
                .IsUnicode(false);

            modelBuilder.Entity<Proyecto>()
                .HasMany(e => e.Caja)
                .WithRequired(e => e.Proyecto)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Proyecto>()
                .HasMany(e => e.EstadisticaLote)
                .WithRequired(e => e.Proyecto)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Proyecto>()
                .HasMany(e => e.EventoAsistencia)
                .WithRequired(e => e.Proyecto)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Proyecto>()
                .HasMany(e => e.Expediente)
                .WithRequired(e => e.Proyecto)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Proyecto>()
                .HasMany(e => e.HistorialProceso)
                .WithRequired(e => e.Proyecto)
                .WillCascadeOnDelete(false);


            modelBuilder.Entity<Proyecto>()
                .HasMany(e => e.IndicadorMetaProduccion)
                .WithRequired(e => e.Proyecto)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Proyecto>()
                .HasMany(e => e.JustificanteAsistencia)
                .WithRequired(e => e.Proyecto)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Proyecto>()
                .HasMany(e => e.Lote)
                .WithRequired(e => e.Proyecto)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Proyecto>()
                .HasMany(e => e.MetaDiariaProduccion)
                .WithRequired(e => e.Proyecto)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Proyecto>()
                .HasMany(e => e.MetaProduccion)
                .WithRequired(e => e.Proyecto)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Proyecto>()
                .HasMany(e => e.PermisoEtapaRol)
                .WithRequired(e => e.Proyecto)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Proyecto>()
                .HasMany(e => e.ProyectoPlantillaMetadatos)
                .WithRequired(e => e.Proyecto)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Proyecto>()
                .HasMany(e => e.SitioLaboral)
                .WithRequired(e => e.Proyecto)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ProyectoPlantillaMetadatos>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<Rol>()
                .Property(e => e.IdRol)
                .IsUnicode(false);

            modelBuilder.Entity<Rol>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<Rol>()
                .Property(e => e.Descripcion)
                .IsUnicode(false);

            modelBuilder.Entity<Rol>()
                .HasMany(e => e.PermisoEtapaRol)
                .WithRequired(e => e.Rol)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Rol>()
                .HasMany(e => e.RolEmpleado)
                .WithRequired(e => e.Rol)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Rol>()
                .HasMany(e => e.RolSupervisado)
                .WithRequired(e => e.Rol)
                .HasForeignKey(e => e.IdRolHijo)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Rol>()
                .HasMany(e => e.RolSupervisado1)
                .WithRequired(e => e.Rol1)
                .HasForeignKey(e => e.IdRolPadre)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<RolEmpleado>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<RolEmpleado>()
                .Property(e => e.IdRol)
                .IsUnicode(false);

            modelBuilder.Entity<RolEmpleado>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<RolEmpleado>()
                .Property(e => e.IdSitioLaboral)
                .IsUnicode(false);

            modelBuilder.Entity<RolSupervisado>()
                .Property(e => e.IdRolPadre)
                .IsUnicode(false);

            modelBuilder.Entity<RolSupervisado>()
                .Property(e => e.IdRolHijo)
                .IsUnicode(false);

            modelBuilder.Entity<RutaDocumento>()
                .Property(e => e.IdRutaRed)
                .IsUnicode(false);

            modelBuilder.Entity<RutaRed>()
                .Property(e => e.IdRutaRed)
                .IsUnicode(false);

            modelBuilder.Entity<RutaRed>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<RutaRed>()
                .Property(e => e.Ruta)
                .IsUnicode(false);

            modelBuilder.Entity<RutaRed>()
                .Property(e => e.Usuario)
                .IsUnicode(false);

            modelBuilder.Entity<RutaRed>()
                .Property(e => e.Contrasena)
                .IsUnicode(false);

            modelBuilder.Entity<RutaRed>()
                .Property(e => e.Dominio)
                .IsUnicode(false);

            modelBuilder.Entity<RutaRed>()
                .HasMany(e => e.RutaDocumento)
                .WithRequired(e => e.RutaRed)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SegEmpleados>()
                .Property(e => e.RFC)
                .IsUnicode(false);

            modelBuilder.Entity<SegEmpleados>()
                .Property(e => e.ID_EMPLEADO)
                .IsUnicode(false);

            modelBuilder.Entity<SegEmpleados>()
                .Property(e => e.CURP)
                .IsUnicode(false);

            modelBuilder.Entity<SegEmpleados>()
                .Property(e => e.NOMBRE)
                .IsUnicode(false);

            modelBuilder.Entity<SegEmpleados>()
                .Property(e => e.APP)
                .IsUnicode(false);

            modelBuilder.Entity<SegEmpleados>()
                .Property(e => e.APM)
                .IsUnicode(false);

            modelBuilder.Entity<SegEmpleados>()
                .Property(e => e.SECCION)
                .IsUnicode(false);

            modelBuilder.Entity<SeleccionCaja>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<SeleccionCaja>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<SeleccionCaja>()
                .Property(e => e.IdGrupoSeleccion)
                .IsUnicode(false);

            modelBuilder.Entity<SeleccionExpediente>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<SeleccionExpediente>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<SeleccionExpediente>()
                .Property(e => e.IdGrupoSeleccion)
                .IsUnicode(false);

            modelBuilder.Entity<SitioLaboral>()
                .Property(e => e.IdSitioLaboral)
                .IsUnicode(false);

            modelBuilder.Entity<SitioLaboral>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<SitioLaboral>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<SitioLaboral>()
                .Property(e => e.Direccion)
                .IsUnicode(false);

            modelBuilder.Entity<SitioLaboral>()
                .HasMany(e => e.Caja)
                .WithRequired(e => e.SitioLaboral)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SitioLaboral>()
                .HasMany(e => e.EstadisticaLote)
                .WithRequired(e => e.SitioLaboral)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SitioLaboral>()
                .HasMany(e => e.EventoAsistencia)
                .WithRequired(e => e.SitioLaboral)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SitioLaboral>()
                .HasMany(e => e.Expediente)
                .WithRequired(e => e.SitioLaboral)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SitioLaboral>()
                .HasMany(e => e.HistorialProceso)
                .WithRequired(e => e.SitioLaboral)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SitioLaboral>()
                .HasMany(e => e.JustificanteAsistencia)
                .WithRequired(e => e.SitioLaboral)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SitioLaboral>()
                .HasMany(e => e.Lote)
                .WithRequired(e => e.SitioLaboral)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TipoLote>()
                .Property(e => e.IdTipoLote)
                .IsUnicode(false);

            modelBuilder.Entity<TipoLote>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<TipoLote>()
                .Property(e => e.Descripcion)
                .IsUnicode(false);

            modelBuilder.Entity<TipoLote>()
                .HasMany(e => e.DocumentoTipoLote)
                .WithRequired(e => e.TipoLote)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TipoLote>()
                .HasMany(e => e.EtapaProceso)
                .WithRequired(e => e.TipoLote)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TipoLote>()
                .HasMany(e => e.Lote)
                .WithRequired(e => e.TipoLote)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TurnoHorarioLaboral>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<XReporteFiscalia>()
                .Property(e => e.Etapa)
                .IsUnicode(false);

            modelBuilder.Entity<FolderLF>()
                .Property(e => e.name)
                .IsUnicode(false);

            modelBuilder.Entity<FolderLF>()
                .Property(e => e.Path)
                .IsUnicode(false);

            modelBuilder.Entity<EstadisticaExpedientesV1>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<EstadisticaExpedientesV1>()
                .Property(e => e.CodigoExpediente)
                .IsUnicode(false);

            modelBuilder.Entity<EstadisticaExpedientesV1>()
                .Property(e => e.Etapa)
                .IsUnicode(false);

            modelBuilder.Entity<EstadisticaExpedientesV1>()
                .Property(e => e.CodigoCaja)
                .IsUnicode(false);

            modelBuilder.Entity<EstadisticaExpedientesV1>()
                .Property(e => e.NombreLote)
                .IsUnicode(false);

            modelBuilder.Entity<EstadisticaExpedientesV1>()
                .Property(e => e.NombreMeta)
                .IsUnicode(false);

            modelBuilder.Entity<EstadisticaProcesoV1>()
                .Property(e => e.NombreCompleto)
                .IsUnicode(false);

            modelBuilder.Entity<EstadisticaProcesoV1>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<EstadisticaProcesoV1>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<EstadisticaProcesoV1>()
                .Property(e => e.IdSitioLaboral)
                .IsUnicode(false);

            modelBuilder.Entity<EstadisticaProcesoV1>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<EstadisticaProcesoV1>()
                .Property(e => e.Etapa)
                .IsUnicode(false);

            modelBuilder.Entity<EstadisticaProcesoV1>()
                .Property(e => e.NombreLote)
                .IsUnicode(false);

            modelBuilder.Entity<EstadisticaProcesoV1>()
                .Property(e => e.NombreMeta)
                .IsUnicode(false);

            modelBuilder.Entity<HistorialCaja>()
                .Property(e => e.codigointerno)
                .IsUnicode(false);

            modelBuilder.Entity<HistorialCaja>()
                .Property(e => e.NombreCompleto)
                .IsUnicode(false);

            modelBuilder.Entity<HistorialCaja>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<HistorialCaja>()
                .Property(e => e.etapa)
                .IsUnicode(false);

            modelBuilder.Entity<LotesProyecto>()
                .Property(e => e.Proyecto)
                .IsUnicode(false);

            modelBuilder.Entity<LotesProyecto>()
                .Property(e => e.Lote)
                .IsUnicode(false);

            modelBuilder.Entity<VistaDetalleLote>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<VistaDetalleLote>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<VistaDetalleLote>()
                .Property(e => e.CECaja)
                .IsUnicode(false);

            modelBuilder.Entity<VistaDetalleLote>()
                .Property(e => e.CICaja)
                .IsUnicode(false);

            modelBuilder.Entity<VistaDetalleLote>()
                .Property(e => e.EtapaCaja)
                .IsUnicode(false);

            modelBuilder.Entity<VistaDetalleLote>()
                .Property(e => e.CEExpediente)
                .IsUnicode(false);

            modelBuilder.Entity<VistaDetalleLote>()
                .Property(e => e.CIExpediente)
                .IsUnicode(false);

            modelBuilder.Entity<VistaDetalleLote>()
                .Property(e => e.EtapaExpediente)
                .IsUnicode(false);

            modelBuilder.Entity<VistaDetalleLote>()
                .Property(e => e.CEDocumento)
                .IsUnicode(false);

            modelBuilder.Entity<VistaDetalleLote>()
                .Property(e => e.CIDocumento)
                .IsUnicode(false);

            modelBuilder.Entity<VistaDetalleLote>()
                .Property(e => e.EtapaDocumento)
                .IsUnicode(false);

            modelBuilder.Entity<VistaDetalleLote>()
                .Property(e => e.NombreDocumento)
                .IsUnicode(false);

            modelBuilder.Entity<VistaEstadisticaEmpleadoAbiertos>()
                .Property(e => e.Etapa)
                .IsUnicode(false);

            modelBuilder.Entity<VistaEstadisticaEmpleadoAbiertos>()
                .Property(e => e.NombreCompleto)
                .IsUnicode(false);

            modelBuilder.Entity<VistaEstadisticaEmpleadoAbiertos>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<VistaEstadisticaEmpleadoAbiertos>()
                .Property(e => e.IdEtapaProcesoPadre)
                .IsUnicode(false);

            modelBuilder.Entity<VistaEstadisticaEmpleadoFinalizados>()
                .Property(e => e.Etapa)
                .IsUnicode(false);

            modelBuilder.Entity<VistaEstadisticaEmpleadoFinalizados>()
                .Property(e => e.NombreCompleto)
                .IsUnicode(false);

            modelBuilder.Entity<VistaEstadoActualCaja>()
                .Property(e => e.CodigoInterno)
                .IsUnicode(false);

            modelBuilder.Entity<VistaEstadoActualCaja>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<VistaEstadoActualCaja>()
                .Property(e => e.Etapa)
                .IsUnicode(false);

            modelBuilder.Entity<VistaEstadoActualCaja>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<VistaEstadoActualCaja>()
                .Property(e => e.NombreEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<VistaExpedienteOrdenServicio>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<VistaExpedienteOrdenServicio>()
                .Property(e => e.IdSitioLaboral)
                .IsUnicode(false);

            modelBuilder.Entity<VistaExpedienteOrdenServicio>()
                .Property(e => e.CodigoInterno)
                .IsUnicode(false);

            modelBuilder.Entity<VistaExpedienteOrdenServicio>()
                .Property(e => e.CodigoExterno)
                .IsUnicode(false);

            modelBuilder.Entity<VistaExpedienteOrdenServicio>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<VistaExpedienteOrdenServicio>()
                .Property(e => e.Contenido)
                .IsUnicode(false);

            modelBuilder.Entity<VistaHistorialCaja>()
                .Property(e => e.CodigoInterno)
                .IsUnicode(false);

            modelBuilder.Entity<VistaHistorialCaja>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<VistaHistorialCaja>()
                .Property(e => e.Etapa)
                .IsUnicode(false);

            modelBuilder.Entity<VistaHistorialCaja>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<VistaHistorialCaja>()
                .Property(e => e.NommbreEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<VistaProcesoActualCaja>()
                .Property(e => e.CodigoInterno)
                .IsUnicode(false);

            modelBuilder.Entity<VistaProcesoActualCaja>()
                .Property(e => e.IdEtapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<VistaProcesoActualCaja>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<VistaProcesoActualCaja>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<VistaProcesoActualCaja>()
                .Property(e => e.IdSitioLaboral)
                .IsUnicode(false);

            modelBuilder.Entity<VistaReporteEjecucionActual>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<VistaReporteEjecucionActual>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<VistaReporteEjecucionActual>()
                .Property(e => e.IdSitioLaboral)
                .IsUnicode(false);

            modelBuilder.Entity<VistaReporteEjecucionActual>()
                .Property(e => e.IdetapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<VistaReporteEjecucionActual>()
                .Property(e => e.NombreEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<VistaReporteEjecucionActual>()
                .Property(e => e.Etapa)
                .IsUnicode(false);

            modelBuilder.Entity<VistaReporteEjecucionActual>()
                .Property(e => e.EtiquetaReporteo)
                .IsUnicode(false);

            modelBuilder.Entity<VistaReporteEjecucionActual>()
                .Property(e => e.IdTipoLote)
                .IsUnicode(false);

            modelBuilder.Entity<VistaReporteHistorial>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<VistaReporteHistorial>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<VistaReporteHistorial>()
                .Property(e => e.IdSitioLaboral)
                .IsUnicode(false);

            modelBuilder.Entity<VistaReporteHistorial>()
                .Property(e => e.IdetapaProceso)
                .IsUnicode(false);

            modelBuilder.Entity<VistaReporteHistorial>()
                .Property(e => e.NombreEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<VistaReporteHistorial>()
                .Property(e => e.Etapa)
                .IsUnicode(false);

            modelBuilder.Entity<VistaReporteHistorial>()
                .Property(e => e.EtiquetaReporteo)
                .IsUnicode(false);

            modelBuilder.Entity<VistaReporteHistorial>()
                .Property(e => e.IdTipoLote)
                .IsUnicode(false);

            modelBuilder.Entity<VistaResumenCajas>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<VistaResumenCajas>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<VistaResumenCajas>()
                .Property(e => e.CECaja)
                .IsUnicode(false);

            modelBuilder.Entity<VistaResumenCajas>()
                .Property(e => e.CICaja)
                .IsUnicode(false);

            modelBuilder.Entity<VistaResumenCajas>()
                .Property(e => e.EtapaCaja)
                .IsUnicode(false);

            modelBuilder.Entity<VistaResumenLote>()
                .Property(e => e.IdProyecto)
                .IsUnicode(false);

            modelBuilder.Entity<VistaResumenLote>()
                .Property(e => e.IdEmpleado)
                .IsUnicode(false);

            modelBuilder.Entity<VistaResumenLote>()
                .Property(e => e.CECaja)
                .IsUnicode(false);

            modelBuilder.Entity<VistaResumenLote>()
                .Property(e => e.CICaja)
                .IsUnicode(false);

            modelBuilder.Entity<VistaResumenLote>()
                .Property(e => e.EtapaCaja)
                .IsUnicode(false);

            modelBuilder.Entity<VistaResumenLote>()
                .Property(e => e.CEExpediente)
                .IsUnicode(false);

            modelBuilder.Entity<VistaResumenLote>()
                .Property(e => e.CIExpediente)
                .IsUnicode(false);

            modelBuilder.Entity<VistaResumenLote>()
                .Property(e => e.EtapaExpediente)
                .IsUnicode(false);

            modelBuilder.Entity<VistaResumenLote>()
                .Property(e => e.IdImportacion)
                .IsUnicode(false);
        }
    }
}
