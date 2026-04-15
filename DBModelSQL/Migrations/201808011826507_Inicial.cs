namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Inicial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Caja",
                c => new
                {
                    IdCaja = c.Int(nullable: false, identity: true),
                    IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdSitioLaboral = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdLote = c.Int(),
                    IdEtapaProceso = c.String(maxLength: 50, unicode: false),
                    CodigoInterno = c.String(nullable: false, maxLength: 200, unicode: false),
                    CodigoExterno = c.String(nullable: false, maxLength: 200, unicode: false),
                    Indice = c.Int(nullable: false),
                    IdEmpleado = c.String(maxLength: 50, unicode: false),
                    FechaAsignacion = c.DateTime(),
                    ProcesoFinalizado = c.Boolean(nullable: false),
                    ConteoExpedientes = c.Int(nullable: false),
                    EstadoCaja = c.Short(nullable: false),
                    IdTipoLote = c.String(maxLength: 50, unicode: false),
                    FisicoLocalizado = c.Boolean(nullable: false),
                    RutaFisica = c.String(maxLength: 250, unicode: false),
                    ExpedientesFisicos = c.Int(nullable: false),
                    DiferenciaFisica = c.Boolean(nullable: false),
                    CantidadArchivos = c.Int(nullable: false),
                    ExpedientesCMS = c.Int(nullable: false),
                    Ruta = c.String(nullable: false, maxLength: 500, unicode: false),
                })
                .PrimaryKey(t => t.IdCaja)
                .ForeignKey("dbo.TipoLote", t => t.IdTipoLote)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProceso)
                .ForeignKey("dbo.Empleado", t => t.IdEmpleado)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .ForeignKey("dbo.Lote", t => t.IdLote)
                .ForeignKey("dbo.SitioLaboral", t => t.IdSitioLaboral)
                .Index(t => t.IdProyecto)
                .Index(t => t.IdSitioLaboral)
                .Index(t => t.IdLote)
                .Index(t => t.IdEtapaProceso)
                .Index(t => t.IdEmpleado)
                .Index(t => t.IdTipoLote);

            CreateTable(
                "dbo.ColaProcesamientoAgente",
                c => new
                {
                    IdColaProcesamientoAgente = c.Int(nullable: false, identity: true),
                    IdCaja = c.Int(nullable: false),
                    IdAgente = c.String(nullable: false, maxLength: 100, unicode: false),
                    Estado = c.Short(nullable: false),
                })
                .PrimaryKey(t => t.IdColaProcesamientoAgente)
                .ForeignKey("dbo.Caja", t => t.IdCaja)
                .Index(t => t.IdCaja);

            CreateTable(
                "dbo.Documento",
                c => new
                {
                    IdDocumento = c.Int(nullable: false, identity: true),
                    IdProyecto = c.String(maxLength: 50, unicode: false),
                    IdSitioLaboral = c.String(maxLength: 50, unicode: false),
                    IdExpediente = c.Int(nullable: false),
                    IdCaja = c.Int(nullable: false),
                    IdDocumentoTipoLote = c.String(nullable: false, maxLength: 50, unicode: false),
                    CodigoInterno = c.String(nullable: false, maxLength: 200, unicode: false),
                    CodigoExterno = c.String(nullable: false, maxLength: 200, unicode: false),
                    IdEtapaProceso = c.String(maxLength: 50, unicode: false),
                    Indice = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.IdDocumento)
                .ForeignKey("dbo.DocumentoTipoLote", t => t.IdDocumentoTipoLote)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProceso)
                .ForeignKey("dbo.Expediente", t => t.IdExpediente)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .ForeignKey("dbo.SitioLaboral", t => t.IdSitioLaboral)
                .ForeignKey("dbo.Caja", t => t.IdCaja)
                .Index(t => t.IdProyecto)
                .Index(t => t.IdSitioLaboral)
                .Index(t => t.IdExpediente)
                .Index(t => t.IdCaja)
                .Index(t => t.IdDocumentoTipoLote)
                .Index(t => t.IdEtapaProceso);

            CreateTable(
                "dbo.DocumentoTipoLote",
                c => new
                {
                    IdDocumentoTipoLote = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdTipoLote = c.String(nullable: false, maxLength: 50, unicode: false),
                    Nombre = c.String(nullable: false, maxLength: 200, unicode: false),
                    Obligatorio = c.Boolean(nullable: false),
                    CSVFormatoSalida = c.String(nullable: false, maxLength: 200, unicode: false),
                    CSVResolucion = c.String(nullable: false, maxLength: 200, unicode: false),
                    CSVColor = c.String(nullable: false, maxLength: 200, unicode: false),
                    Indice = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.IdDocumentoTipoLote)
                .ForeignKey("dbo.TipoLote", t => t.IdTipoLote)
                .Index(t => t.IdTipoLote);

            CreateTable(
                "dbo.TipoLote",
                c => new
                {
                    IdTipoLote = c.String(nullable: false, maxLength: 50, unicode: false),
                    Nombre = c.String(nullable: false, maxLength: 200, unicode: false),
                    Descripcion = c.String(nullable: false, maxLength: 500, unicode: false),
                })
                .PrimaryKey(t => t.IdTipoLote);

            CreateTable(
                "dbo.EtapaProceso",
                c => new
                {
                    IdEtapaProceso = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdEtapaProcesoPadre = c.String(maxLength: 50, unicode: false),
                    Etapa = c.String(nullable: false, maxLength: 200, unicode: false),
                    Descripcion = c.String(nullable: false, maxLength: 500, unicode: false),
                    Indice = c.Int(nullable: false),
                    Estado = c.Short(nullable: false),
                    TipoObjetoAplicable = c.Short(nullable: false),
                    RequiereRuta = c.Boolean(nullable: false),
                    RequiereValidacionSupervidor = c.Boolean(nullable: false),
                    TipoSeleccion = c.Short(nullable: false),
                    TipoEjecucion = c.Short(nullable: false),
                    EtiquetaReporteo = c.String(nullable: false, maxLength: 250, unicode: false),
                    Paralela = c.Boolean(nullable: false),
                    VotoComplecion = c.Boolean(nullable: false),
                    RamaComplecion = c.Boolean(nullable: false),
                    TipoEtapa = c.Short(nullable: false),
                    IdTipoLote = c.String(nullable: false, maxLength: 50, unicode: false),
                })
                .PrimaryKey(t => t.IdEtapaProceso)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProcesoPadre)
                .ForeignKey("dbo.TipoLote", t => t.IdTipoLote)
                .Index(t => t.IdEtapaProcesoPadre)
                .Index(t => t.IdTipoLote);

            CreateTable(
                "dbo.DecisionEtapa",
                c => new
                {
                    DecisionEtapaId = c.Int(nullable: false, identity: true),
                    IdEtapaProceso = c.String(nullable: false, maxLength: 50, unicode: false),
                    Texto = c.String(nullable: false, maxLength: 500, unicode: false),
                    TipoDecision = c.Short(nullable: false),
                    IdEtapaProcesoLink = c.String(nullable: false, maxLength: 50, unicode: false),
                })
                .PrimaryKey(t => t.DecisionEtapaId)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProcesoLink)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProceso)
                .Index(t => t.IdEtapaProceso)
                .Index(t => t.IdEtapaProcesoLink);

            CreateTable(
                "dbo.EstadoActualObjeto",
                c => new
                {
                    EstadoActualObjetoId = c.Int(nullable: false, identity: true),
                    TipoObjetoAplicable = c.Int(nullable: false),
                    IdObjetoAsociado = c.Int(nullable: false),
                    IdEtapaProceso = c.String(nullable: false, maxLength: 50, unicode: false),
                    FechaAsignacionEstado = c.DateTime(nullable: false),
                    EstadoProceso = c.Short(nullable: false),
                    IdEmpleado = c.String(maxLength: 50, unicode: false),
                })
                .PrimaryKey(t => t.EstadoActualObjetoId)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProceso)
                .Index(t => t.IdEtapaProceso);

            CreateTable(
                "dbo.Expediente",
                c => new
                {
                    IdExpediente = c.Int(nullable: false, identity: true),
                    IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdSitioLaboral = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdCaja = c.Int(nullable: false),
                    CodigoInterno = c.String(nullable: false, maxLength: 200, unicode: false),
                    CodigoExterno = c.String(nullable: false, maxLength: 200, unicode: false),
                    IdEtapaProceso = c.String(maxLength: 50, unicode: false),
                    Indice = c.Int(nullable: false),
                    Estado = c.Short(nullable: false),
                    Contenido = c.String(unicode: false),
                    Error = c.String(unicode: false),
                    Ruta = c.String(unicode: false),
                    IdImportacion = c.String(maxLength: 100, unicode: false),
                    ConteoArchivos = c.Int(),
                    RevisadoQA = c.Boolean(nullable: false),
                })
                .PrimaryKey(t => t.IdExpediente)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProceso)
                .ForeignKey("dbo.SitioLaboral", t => t.IdSitioLaboral)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .ForeignKey("dbo.Caja", t => t.IdCaja)
                .Index(t => t.IdProyecto)
                .Index(t => t.IdSitioLaboral)
                .Index(t => t.IdCaja)
                .Index(t => t.IdEtapaProceso);

            CreateTable(
                "dbo.NotaExpediente",
                c => new
                {
                    NotaId = c.Int(nullable: false, identity: true),
                    IdExpediente = c.Int(nullable: false),
                    IdEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
                    TipoNota = c.String(nullable: false, maxLength: 40, unicode: false),
                    Fecha = c.DateTime(nullable: false),
                    Nota = c.String(nullable: false, unicode: false),
                })
                .PrimaryKey(t => t.NotaId)
                .ForeignKey("dbo.Empleado", t => t.IdEmpleado)
                .ForeignKey("dbo.Expediente", t => t.IdExpediente)
                .Index(t => t.IdExpediente)
                .Index(t => t.IdEmpleado);

            CreateTable(
                "dbo.Empleado",
                c => new
                {
                    IdEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdUnico = c.String(nullable: false, maxLength: 50, unicode: false),
                    Nombre = c.String(nullable: false, maxLength: 200, unicode: false),
                    Apellidos = c.String(nullable: false, maxLength: 500, unicode: false),
                    Genero = c.Short(nullable: false),
                    FechaNamiento = c.DateTime(nullable: false),
                    Contrasena = c.String(nullable: false, maxLength: 200, unicode: false),
                    DeSistema = c.Boolean(nullable: false),
                    Estado = c.Short(nullable: false),
                    Email = c.String(nullable: false, maxLength: 250, unicode: false),
                    AdministradorSistema = c.Boolean(nullable: false),
                    Foto = c.String(unicode: false),
                    Nss = c.String(maxLength: 11, unicode: false),
                    Curp = c.String(maxLength: 18, unicode: false),
                    Compania = c.String(maxLength: 50, unicode: false),
                    TipoMovimiento = c.String(maxLength: 30, unicode: false),
                    FechaMovimiento = c.DateTime(),
                    Sdi = c.String(maxLength: 50, unicode: false),
                    Puesto = c.String(maxLength: 50, unicode: false),
                    NoCreditoInfonavit = c.String(maxLength: 50, unicode: false),
                    TipoDescuentoInfonavit = c.String(maxLength: 50, unicode: false),
                    ValorDescuentoInfonavit = c.Decimal(storeType: "smallmoney"),
                    Edad = c.Short(),
                    LugarNacimiento = c.String(maxLength: 50, unicode: false),
                    EstadoCivil = c.Short(),
                    Calle = c.String(maxLength: 50, unicode: false),
                    Numero = c.String(maxLength: 50, unicode: false),
                    Colonia = c.String(maxLength: 50, unicode: false),
                    CP = c.String(maxLength: 5, unicode: false),
                    Municipio = c.String(maxLength: 50, unicode: false),
                    EstadoDireccion = c.String(maxLength: 50, unicode: false),
                    LugarTrabajo = c.String(maxLength: 50, unicode: false),
                    ProyectoCliente = c.String(maxLength: 50, unicode: false),
                    Solicitante = c.String(maxLength: 50, unicode: false),
                })
                .PrimaryKey(t => t.IdEmpleado);

            CreateTable(
                "dbo.EventoAsistencia",
                c => new
                {
                    IdEventoAsistencia = c.Int(nullable: false, identity: true),
                    IdEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdSitioLaboral = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                    Fecha = c.DateTime(nullable: false),
                    Tipo = c.Short(nullable: false),
                    Retardo = c.Boolean(nullable: false),
                    IndiceDia = c.Int(nullable: false),
                    Justificado = c.Boolean(nullable: false),
                    IdJustificanteAsistencia = c.Int(),
                })
                .PrimaryKey(t => t.IdEventoAsistencia)
                .ForeignKey("dbo.JustificanteAsistencia", t => t.IdJustificanteAsistencia)
                .ForeignKey("dbo.SitioLaboral", t => t.IdSitioLaboral)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .ForeignKey("dbo.Empleado", t => t.IdEmpleado)
                .Index(t => t.IdEmpleado)
                .Index(t => t.IdSitioLaboral)
                .Index(t => t.IdProyecto)
                .Index(t => t.IdJustificanteAsistencia);

            CreateTable(
                "dbo.JustificanteAsistencia",
                c => new
                {
                    IdJustificanteAsistencia = c.Int(nullable: false, identity: true),
                    IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdSitioLaboral = c.String(nullable: false, maxLength: 50, unicode: false),
                    FechaCreacion = c.DateTime(nullable: false),
                    Motivo = c.String(nullable: false, maxLength: 500, unicode: false),
                    FechaInicio = c.DateTime(nullable: false),
                    FechaFin = c.DateTime(nullable: false),
                    IdEmpleadoJustificado = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdEmpleadoCreador = c.String(maxLength: 50, unicode: false),
                })
                .PrimaryKey(t => t.IdJustificanteAsistencia)
                .ForeignKey("dbo.SitioLaboral", t => t.IdSitioLaboral)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .ForeignKey("dbo.Empleado", t => t.IdEmpleadoCreador)
                .ForeignKey("dbo.Empleado", t => t.IdEmpleadoJustificado)
                .Index(t => t.IdProyecto)
                .Index(t => t.IdSitioLaboral)
                .Index(t => t.IdEmpleadoJustificado)
                .Index(t => t.IdEmpleadoCreador);

            CreateTable(
                "dbo.Proyecto",
                c => new
                {
                    IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                    Nombre = c.String(nullable: false, maxLength: 500, unicode: false),
                    FechaCreacion = c.DateTime(nullable: false),
                    NombreSupervisor = c.String(nullable: false, maxLength: 100, unicode: false),
                    Telefono = c.String(nullable: false, maxLength: 20, unicode: false),
                    Email = c.String(nullable: false, maxLength: 250, unicode: false),
                    Direccion = c.String(nullable: false, maxLength: 500, unicode: false),
                    Status = c.Short(nullable: false),
                })
                .PrimaryKey(t => t.IdProyecto);

            CreateTable(
                "dbo.EstadisticaLote",
                c => new
                {
                    IdEstadisticaLote = c.Int(nullable: false, identity: true),
                    IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdSitioLaboral = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdLote = c.Int(nullable: false),
                    Tipo = c.String(nullable: false, maxLength: 200, unicode: false),
                    Estado = c.String(nullable: false, maxLength: 200, unicode: false),
                    Conteo = c.Int(nullable: false),
                    UltimaActualizacion = c.DateTime(nullable: false),
                })
                .PrimaryKey(t => t.IdEstadisticaLote)
                .ForeignKey("dbo.Lote", t => t.IdLote)
                .ForeignKey("dbo.SitioLaboral", t => t.IdSitioLaboral)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .Index(t => t.IdProyecto)
                .Index(t => t.IdSitioLaboral)
                .Index(t => t.IdLote);

            CreateTable(
                "dbo.Lote",
                c => new
                {
                    IdLote = c.Int(nullable: false, identity: true),
                    IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdSitioLaboral = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdTipoLote = c.String(nullable: false, maxLength: 50, unicode: false),
                    Nombre = c.String(nullable: false, maxLength: 200, unicode: false),
                    FechaCreacion = c.DateTime(nullable: false),
                    Estado = c.Short(nullable: false),
                    Indice = c.Int(nullable: false),
                    IdMetaProduccion = c.Int(),
                    OrdenServicio = c.Boolean(),
                })
                .PrimaryKey(t => t.IdLote)
                .ForeignKey("dbo.MetaProduccion", t => t.IdMetaProduccion)
                .ForeignKey("dbo.SitioLaboral", t => t.IdSitioLaboral)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .ForeignKey("dbo.TipoLote", t => t.IdTipoLote)
                .Index(t => t.IdProyecto)
                .Index(t => t.IdSitioLaboral)
                .Index(t => t.IdTipoLote)
                .Index(t => t.IdMetaProduccion);

            CreateTable(
                "dbo.MetaProduccion",
                c => new
                {
                    IdMetaProduccion = c.Int(nullable: false, identity: true),
                    IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                    Nombre = c.String(nullable: false, maxLength: 200, unicode: false),
                    FechaMeta = c.DateTime(nullable: false),
                    InicioMeta = c.DateTime(nullable: false),
                })
                .PrimaryKey(t => t.IdMetaProduccion)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .Index(t => t.IdProyecto);

            CreateTable(
                "dbo.ElementoMetaProdccion",
                c => new
                {
                    IdElementoMetaProdccion = c.Int(nullable: false, identity: true),
                    Tipo = c.Short(nullable: false),
                    Cantidad = c.Double(nullable: false),
                    IdMetaProduccion = c.Int(),
                })
                .PrimaryKey(t => t.IdElementoMetaProdccion)
                .ForeignKey("dbo.MetaProduccion", t => t.IdMetaProduccion)
                .Index(t => t.IdMetaProduccion);

            CreateTable(
                "dbo.ContribucionIndicadorMetaProduccion",
                c => new
                {
                    IdContribucionIndicadorMetaProduccion = c.Int(nullable: false, identity: true),
                    TipoObjeto = c.Int(nullable: false),
                    IdObjeto = c.Int(nullable: false),
                    IdElementoMetaProdccion = c.Int(),
                })
                .PrimaryKey(t => t.IdContribucionIndicadorMetaProduccion)
                .ForeignKey("dbo.ElementoMetaProdccion", t => t.IdElementoMetaProdccion)
                .Index(t => t.IdElementoMetaProdccion);

            CreateTable(
                "dbo.IndicadorMetaProduccion",
                c => new
                {
                    IdIndicadorMetaProduccion = c.Int(nullable: false, identity: true),
                    IdMetaProduccion = c.Int(nullable: false),
                    IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdElementoMetaProdccion = c.Int(nullable: false),
                    ValorMeta = c.Double(nullable: false),
                    ValorActual = c.Double(nullable: false),
                })
                .PrimaryKey(t => t.IdIndicadorMetaProduccion)
                .ForeignKey("dbo.ElementoMetaProdccion", t => t.IdElementoMetaProdccion)
                .ForeignKey("dbo.MetaProduccion", t => t.IdMetaProduccion)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .Index(t => t.IdMetaProduccion)
                .Index(t => t.IdProyecto)
                .Index(t => t.IdElementoMetaProdccion);

            CreateTable(
                "dbo.MetaDiariaProduccion",
                c => new
                {
                    IdMetaDiariaProduccion = c.Int(nullable: false, identity: true),
                    IdMetaProduccion = c.Int(nullable: false),
                    IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                    Fecha = c.DateTime(nullable: false),
                    TipoObjetoAsociado = c.Short(nullable: false),
                    Cantidad = c.Double(nullable: false),
                    Etapa = c.String(nullable: false, maxLength: 200, unicode: false),
                    EsControl = c.Boolean(nullable: false),
                })
                .PrimaryKey(t => t.IdMetaDiariaProduccion)
                .ForeignKey("dbo.MetaProduccion", t => t.IdMetaProduccion)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .Index(t => t.IdMetaProduccion)
                .Index(t => t.IdProyecto);

            CreateTable(
                "dbo.SeleccionCaja",
                c => new
                {
                    IdSeleccionCaja = c.Int(nullable: false, identity: true),
                    IdEtapaProceso = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdCaja = c.Int(nullable: false),
                    IdLote = c.Int(nullable: false),
                    IdEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdGrupoSeleccion = c.String(nullable: false, maxLength: 50, unicode: false),
                })
                .PrimaryKey(t => t.IdSeleccionCaja)
                .ForeignKey("dbo.Lote", t => t.IdLote)
                .ForeignKey("dbo.Empleado", t => t.IdEmpleado)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProceso)
                .ForeignKey("dbo.Caja", t => t.IdCaja)
                .Index(t => t.IdEtapaProceso)
                .Index(t => t.IdCaja)
                .Index(t => t.IdLote)
                .Index(t => t.IdEmpleado);

            CreateTable(
                "dbo.SeleccionExpediente",
                c => new
                {
                    IdSeleccionExpediente = c.Int(nullable: false, identity: true),
                    IdEtapaProceso = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdExpediente = c.Int(nullable: false),
                    IdCaja = c.Int(nullable: false),
                    IdLote = c.Int(nullable: false),
                    IdEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdGrupoSeleccion = c.String(nullable: false, maxLength: 50, unicode: false),
                })
                .PrimaryKey(t => t.IdSeleccionExpediente)
                .ForeignKey("dbo.Lote", t => t.IdLote)
                .ForeignKey("dbo.Empleado", t => t.IdEmpleado)
                .ForeignKey("dbo.Expediente", t => t.IdExpediente)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProceso)
                .ForeignKey("dbo.Caja", t => t.IdCaja)
                .Index(t => t.IdEtapaProceso)
                .Index(t => t.IdExpediente)
                .Index(t => t.IdCaja)
                .Index(t => t.IdLote)
                .Index(t => t.IdEmpleado);

            CreateTable(
                "dbo.SitioLaboral",
                c => new
                {
                    IdSitioLaboral = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                    Nombre = c.String(nullable: false, maxLength: 40, unicode: false),
                    Direccion = c.String(nullable: false, maxLength: 500, unicode: false),
                })
                .PrimaryKey(t => t.IdSitioLaboral)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .Index(t => t.IdProyecto);

            CreateTable(
                "dbo.HistorialProceso",
                c => new
                {
                    IdHistorialProceso = c.Int(nullable: false, identity: true),
                    IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdSitioLaboral = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdEtapaProceso = c.String(nullable: false, maxLength: 50, unicode: false),
                    FechaRegistro = c.DateTime(nullable: false),
                    FechaInicio = c.DateTime(nullable: false),
                    FechaFinalizacion = c.DateTime(),
                    TipoObjetoAplicable = c.Int(nullable: false),
                    IdEmpleadosAdicionales = c.String(nullable: false, unicode: false),
                    IdObjetoAsociado = c.Int(nullable: false),
                    EstadoProceso = c.Short(nullable: false),
                })
                .PrimaryKey(t => t.IdHistorialProceso)
                .ForeignKey("dbo.SitioLaboral", t => t.IdSitioLaboral)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .ForeignKey("dbo.Empleado", t => t.IdEmpleado)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProceso)
                .Index(t => t.IdProyecto)
                .Index(t => t.IdSitioLaboral)
                .Index(t => t.IdEmpleado)
                .Index(t => t.IdEtapaProceso);

            CreateTable(
                "dbo.HistorialMuestreo",
                c => new
                {
                    IdHistorialMuestreo = c.Int(nullable: false, identity: true),
                    IdHistorialProceso = c.Int(nullable: false),
                    IdObjetoAsociado = c.Int(nullable: false),
                    TipoObjetoAplicable = c.Int(nullable: false),
                    PorcentajeCumplimiento = c.Int(nullable: false),
                    EstadoEvaluacion = c.Short(nullable: false),
                    Defectos = c.String(nullable: false, unicode: false),
                    FechaRevision = c.DateTime(nullable: false),
                    IdEmpleado = c.String(maxLength: 50, unicode: false),
                })
                .PrimaryKey(t => t.IdHistorialMuestreo)
                .ForeignKey("dbo.Empleado", t => t.IdEmpleado)
                .ForeignKey("dbo.HistorialProceso", t => t.IdHistorialProceso)
                .Index(t => t.IdHistorialProceso)
                .Index(t => t.IdEmpleado);

            CreateTable(
                "dbo.ResultadoMuestreo",
                c => new
                {
                    ResultadoMuestreoId = c.Int(nullable: false, identity: true),
                    Total = c.Int(nullable: false),
                    Errores = c.Int(nullable: false),
                    IdHistorialProceso = c.Int(nullable: false),
                    Estado = c.Short(nullable: false),
                })
                .PrimaryKey(t => t.ResultadoMuestreoId)
                .ForeignKey("dbo.HistorialProceso", t => t.IdHistorialProceso)
                .Index(t => t.IdHistorialProceso);

            CreateTable(
                "dbo.HorarioLaboral",
                c => new
                {
                    IdHorarioLaboral = c.Int(nullable: false, identity: true),
                    Nombre = c.String(nullable: false, maxLength: 200, unicode: false),
                    IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdSitioLaboral = c.String(maxLength: 50, unicode: false),
                })
                .PrimaryKey(t => t.IdHorarioLaboral)
                .ForeignKey("dbo.SitioLaboral", t => t.IdSitioLaboral)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .Index(t => t.IdProyecto)
                .Index(t => t.IdSitioLaboral);

            CreateTable(
                "dbo.DiaHorarioLaboral",
                c => new
                {
                    IdDiaHorarioLaboral = c.Int(nullable: false, identity: true),
                    Dia = c.Short(nullable: false),
                    HoraInicio = c.DateTime(nullable: false),
                    HoraFinal = c.DateTime(nullable: false),
                    Transdia = c.Boolean(nullable: false),
                    IdHorarioLaboral = c.Int(),
                    IdTurnoHorarioLaboral = c.Int(),
                })
                .PrimaryKey(t => t.IdDiaHorarioLaboral)
                .ForeignKey("dbo.HorarioLaboral", t => t.IdHorarioLaboral)
                .ForeignKey("dbo.TurnoHorarioLaboral", t => t.IdTurnoHorarioLaboral)
                .Index(t => t.IdHorarioLaboral)
                .Index(t => t.IdTurnoHorarioLaboral);

            CreateTable(
                "dbo.TurnoHorarioLaboral",
                c => new
                {
                    IdTurnoHorarioLaboral = c.Int(nullable: false, identity: true),
                    Nombre = c.String(nullable: false, maxLength: 40, unicode: false),
                    IdHorarioLaboral = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.IdTurnoHorarioLaboral)
                .ForeignKey("dbo.HorarioLaboral", t => t.IdHorarioLaboral)
                .Index(t => t.IdHorarioLaboral);

            CreateTable(
                "dbo.RolEmpleado",
                c => new
                {
                    IdRolEmpleado = c.Int(nullable: false, identity: true),
                    IdEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdRol = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdProyecto = c.String(maxLength: 50, unicode: false),
                    IdSitioLaboral = c.String(maxLength: 50, unicode: false),
                    IdHorarioLaboral = c.Int(),
                    IdTurnoHorarioLaboral = c.Int(),
                })
                .PrimaryKey(t => t.IdRolEmpleado)
                .ForeignKey("dbo.HorarioLaboral", t => t.IdHorarioLaboral)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .ForeignKey("dbo.Rol", t => t.IdRol)
                .ForeignKey("dbo.SitioLaboral", t => t.IdSitioLaboral)
                .ForeignKey("dbo.TurnoHorarioLaboral", t => t.IdTurnoHorarioLaboral)
                .ForeignKey("dbo.Empleado", t => t.IdEmpleado)
                .Index(t => t.IdEmpleado)
                .Index(t => t.IdRol)
                .Index(t => t.IdProyecto)
                .Index(t => t.IdSitioLaboral)
                .Index(t => t.IdHorarioLaboral)
                .Index(t => t.IdTurnoHorarioLaboral);

            CreateTable(
                "dbo.Rol",
                c => new
                {
                    IdRol = c.String(nullable: false, maxLength: 50, unicode: false),
                    Nombre = c.String(nullable: false, maxLength: 200, unicode: false),
                    Descripcion = c.String(nullable: false, maxLength: 500, unicode: false),
                    EsSupervisor = c.Boolean(nullable: false),
                })
                .PrimaryKey(t => t.IdRol);

            CreateTable(
                "dbo.PermisoEtapa",
                c => new
                {
                    IdPermisoEtapa = c.Int(nullable: false, identity: true),
                    IdEtapaProceso = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdEmpleado = c.String(maxLength: 50, unicode: false),
                    IdRol = c.String(maxLength: 50, unicode: false),
                    TipoAcceso = c.Short(nullable: false),
                    Lectura = c.Boolean(nullable: false),
                    Escritura = c.Boolean(nullable: false),
                    Eliminacion = c.Boolean(nullable: false),
                })
                .PrimaryKey(t => t.IdPermisoEtapa)
                .ForeignKey("dbo.Empleado", t => t.IdEmpleado)
                .ForeignKey("dbo.Rol", t => t.IdRol)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProceso)
                .Index(t => t.IdEtapaProceso)
                .Index(t => t.IdEmpleado)
                .Index(t => t.IdRol);

            CreateTable(
                "dbo.PermisoEtapaRol",
                c => new
                {
                    PermisoEtapaRol = c.Int(nullable: false, identity: true),
                    IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdRol = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdEtapaProceso = c.String(nullable: false, maxLength: 50, unicode: false),
                    Ver = c.Boolean(nullable: false),
                    Ejecutar = c.Boolean(nullable: false),
                    Crear = c.Boolean(nullable: false),
                    Eliminar = c.Boolean(nullable: false),
                    CambiarEstado = c.Boolean(nullable: false),
                })
                .PrimaryKey(t => t.PermisoEtapaRol)
                .ForeignKey("dbo.Rol", t => t.IdRol)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProceso)
                .Index(t => t.IdProyecto)
                .Index(t => t.IdRol)
                .Index(t => t.IdEtapaProceso);

            CreateTable(
                "dbo.PermisoModulo",
                c => new
                {
                    IdPermisoModulo = c.Int(nullable: false, identity: true),
                    IdEmpleado = c.String(maxLength: 50, unicode: false),
                    IdRol = c.String(maxLength: 50, unicode: false),
                    IdModuloSistema = c.String(nullable: false, maxLength: 50, unicode: false),
                    TipoAcceso = c.Short(nullable: false),
                    Lectura = c.Boolean(nullable: false),
                    Escritura = c.Boolean(nullable: false),
                    Eliminacion = c.Boolean(nullable: false),
                })
                .PrimaryKey(t => t.IdPermisoModulo)
                .ForeignKey("dbo.Empleado", t => t.IdEmpleado)
                .ForeignKey("dbo.ModuloSistema", t => t.IdModuloSistema)
                .ForeignKey("dbo.Rol", t => t.IdRol)
                .Index(t => t.IdEmpleado)
                .Index(t => t.IdRol)
                .Index(t => t.IdModuloSistema);

            CreateTable(
                "dbo.ModuloSistema",
                c => new
                {
                    IdModuloSistema = c.String(nullable: false, maxLength: 50, unicode: false),
                    NombreModulo = c.String(nullable: false, maxLength: 200, unicode: false),
                    DeSistema = c.Boolean(nullable: false),
                    GeneraMenu = c.Boolean(nullable: false),
                    Area = c.String(nullable: false, maxLength: 200, unicode: false),
                    Controlador = c.String(nullable: false, maxLength: 200, unicode: false),
                    Accion = c.String(nullable: false, maxLength: 200, unicode: false),
                    Icono = c.String(nullable: false, maxLength: 200, unicode: false),
                    Indice = c.Int(nullable: false),
                    Activo = c.Boolean(nullable: false),
                    IdModuloSistemaPadre = c.String(maxLength: 50, unicode: false),
                })
                .PrimaryKey(t => t.IdModuloSistema)
                .ForeignKey("dbo.ModuloSistema", t => t.IdModuloSistemaPadre)
                .Index(t => t.IdModuloSistemaPadre);

            CreateTable(
                "dbo.RolSupervisado",
                c => new
                {
                    IdRolSupervisado = c.Int(nullable: false, identity: true),
                    IdRolPadre = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdRolHijo = c.String(nullable: false, maxLength: 50, unicode: false),
                })
                .PrimaryKey(t => t.IdRolSupervisado)
                .ForeignKey("dbo.Rol", t => t.IdRolHijo)
                .ForeignKey("dbo.Rol", t => t.IdRolPadre)
                .Index(t => t.IdRolPadre)
                .Index(t => t.IdRolHijo);

            CreateTable(
                "dbo.LoteProyecto",
                c => new
                {
                    IdLoteProyecto = c.Int(nullable: false, identity: true),
                    IdProyecto = c.String(maxLength: 50, unicode: false),
                    IdTipoLote = c.String(maxLength: 50, unicode: false),
                })
                .PrimaryKey(t => t.IdLoteProyecto)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .ForeignKey("dbo.TipoLote", t => t.IdTipoLote)
                .Index(t => t.IdProyecto)
                .Index(t => t.IdTipoLote);

            CreateTable(
                "dbo.ProyectoPlantillaMetadatos",
                c => new
                {
                    IdProyectoPlantillaMetadatos = c.Int(nullable: false, identity: true),
                    IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdPlantillaMetadatos = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.IdProyectoPlantillaMetadatos)
                .ForeignKey("dbo.PlantillaMetadatos", t => t.IdPlantillaMetadatos)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .Index(t => t.IdProyecto)
                .Index(t => t.IdPlantillaMetadatos);

            CreateTable(
                "dbo.PlantillaMetadatos",
                c => new
                {
                    IdPlantillaMetadatos = c.Int(nullable: false, identity: true),
                    Nombre = c.String(nullable: false, maxLength: 200, unicode: false),
                })
                .PrimaryKey(t => t.IdPlantillaMetadatos);

            CreateTable(
                "dbo.CampoPlantillaMetadatos",
                c => new
                {
                    IdCampoPlantillaMetadatos = c.Int(nullable: false, identity: true),
                    IdPlantillaMetadatos = c.Int(nullable: false),
                    Nombre = c.String(nullable: false, maxLength: 200, unicode: false),
                    Indice = c.Int(nullable: false),
                    TipoDato = c.Int(nullable: false),
                    Default = c.String(unicode: false),
                })
                .PrimaryKey(t => t.IdCampoPlantillaMetadatos)
                .ForeignKey("dbo.PlantillaMetadatos", t => t.IdPlantillaMetadatos)
                .Index(t => t.IdPlantillaMetadatos);

            CreateTable(
                "dbo.ListaValoresCampoPlantillaMetadatos",
                c => new
                {
                    IdListaValoresCampoPlantillaMetadatos = c.Int(nullable: false, identity: true),
                    IdCampoPlantillaMetadatos = c.Int(nullable: false),
                    Valor = c.String(nullable: false, maxLength: 500, unicode: false),
                })
                .PrimaryKey(t => t.IdListaValoresCampoPlantillaMetadatos)
                .ForeignKey("dbo.CampoPlantillaMetadatos", t => t.IdCampoPlantillaMetadatos)
                .Index(t => t.IdCampoPlantillaMetadatos);

            CreateTable(
                "dbo.NotaCaja",
                c => new
                {
                    NotaId = c.Int(nullable: false, identity: true),
                    IdCaja = c.Int(nullable: false),
                    IdEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
                    TipoNota = c.String(nullable: false, maxLength: 40, unicode: false),
                    Fecha = c.DateTime(nullable: false),
                    Nota = c.String(nullable: false, unicode: false),
                })
                .PrimaryKey(t => t.NotaId)
                .ForeignKey("dbo.Empleado", t => t.IdEmpleado)
                .ForeignKey("dbo.Caja", t => t.IdCaja)
                .Index(t => t.IdCaja)
                .Index(t => t.IdEmpleado);

            CreateTable(
                "dbo.MuestreoEtapa",
                c => new
                {
                    MuestreoEtapaID = c.Int(nullable: false, identity: true),
                    IdEtapaProceso = c.String(nullable: false, maxLength: 50, unicode: false),
                    Porcentaje = c.Decimal(nullable: false, precision: 18, scale: 0),
                    TipoMuestreo = c.String(nullable: false, maxLength: 40, unicode: false),
                    ProcentajeLimiteDefectos = c.Decimal(nullable: false, precision: 18, scale: 0),
                    IdEtapaProcesoAprobado = c.String(maxLength: 50, unicode: false),
                    IdEtapaProcesoDeclinado = c.String(maxLength: 50, unicode: false),
                })
                .PrimaryKey(t => t.MuestreoEtapaID)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProcesoAprobado)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProcesoDeclinado)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProceso)
                .Index(t => t.IdEtapaProceso)
                .Index(t => t.IdEtapaProcesoAprobado)
                .Index(t => t.IdEtapaProcesoDeclinado);

            CreateTable(
                "dbo.RutaDocumento",
                c => new
                {
                    IdRutaDocumento = c.Int(nullable: false, identity: true),
                    IdRutaRed = c.String(nullable: false, maxLength: 50, unicode: false),
                    IdDocumento = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.IdRutaDocumento)
                .ForeignKey("dbo.RutaRed", t => t.IdRutaRed)
                .ForeignKey("dbo.Documento", t => t.IdDocumento)
                .Index(t => t.IdRutaRed)
                .Index(t => t.IdDocumento);

            CreateTable(
                "dbo.RutaRed",
                c => new
                {
                    IdRutaRed = c.String(nullable: false, maxLength: 50, unicode: false),
                    Nombre = c.String(nullable: false, maxLength: 200, unicode: false),
                    Ruta = c.String(nullable: false, maxLength: 500, unicode: false),
                    Usuario = c.String(nullable: false, maxLength: 200, unicode: false),
                    Contrasena = c.String(nullable: false, maxLength: 200, unicode: false),
                    Dominio = c.String(nullable: false, maxLength: 100, unicode: false),
                    TipoRuta = c.Short(nullable: false),
                })
                .PrimaryKey(t => t.IdRutaRed);

            CreateTable(
                "dbo.LogProcesoAgente",
                c => new
                {
                    IdLogProcesoAgente = c.Int(nullable: false, identity: true),
                    IdCaja = c.Int(nullable: false),
                    IdAgente = c.String(nullable: false, maxLength: 100, unicode: false),
                    Fecha = c.DateTime(nullable: false),
                    Bitacora = c.String(nullable: false, unicode: false),
                })
                .PrimaryKey(t => t.IdLogProcesoAgente)
                .ForeignKey("dbo.Caja", t => t.IdCaja)
                .Index(t => t.IdCaja);
            
            CreateTable(
                "dbo.FolderLF",
                c => new
                {
                    tocid = c.Int(nullable: false),
                    name = c.String(nullable: false, maxLength: 512, unicode: false),
                    Path = c.String(maxLength: 512, unicode: false),
                })
                .PrimaryKey(t => new { t.tocid, t.name });

            CreateTable(
                "dbo.IndiceDocumento",
                c => new
                {
                    IndiceDocumentoId = c.Int(nullable: false, identity: true),
                    IdExpediente = c.Int(nullable: false),
                    Titulo = c.String(nullable: false, unicode: false),
                    Pagina = c.Int(nullable: false),
                    IndiceDocumentoPadreId = c.Int(),
                })
                .PrimaryKey(t => t.IndiceDocumentoId);


            CreateTable(
                "dbo.SegEmpleados",
                c => new
                {
                    RFC = c.String(nullable: false, maxLength: 20, unicode: false),
                    ID_EMPLEADO = c.String(maxLength: 20, unicode: false),
                    CURP = c.String(maxLength: 20, unicode: false),
                    NOMBRE = c.String(maxLength: 100, unicode: false),
                    APP = c.String(maxLength: 100, unicode: false),
                    APM = c.String(maxLength: 100, unicode: false),
                    SECCION = c.String(maxLength: 20, unicode: false),
                })
                .PrimaryKey(t => t.RFC);
            
            CreateTable(
                "dbo.XReporteFiscalia",
                c => new
                {
                    ReporteFiscaliaId = c.Int(nullable: false),
                    Etapa = c.String(maxLength: 250, unicode: false),
                    Cajas = c.Int(),
                    Expedientes = c.Int(),
                    Paginas = c.Int(),
                    ExpedientesLF = c.Int(nullable: false),
                    PaginasLF = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.ReporteFiscaliaId);

        }

        public override void Down()
        {
            DropForeignKey("dbo.SeleccionExpediente", "IdCaja", "dbo.Caja");
            DropForeignKey("dbo.SeleccionCaja", "IdCaja", "dbo.Caja");
            DropForeignKey("dbo.NotaCaja", "IdCaja", "dbo.Caja");
            DropForeignKey("dbo.LogProcesoAgente", "IdCaja", "dbo.Caja");
            DropForeignKey("dbo.Expediente", "IdCaja", "dbo.Caja");
            DropForeignKey("dbo.Documento", "IdCaja", "dbo.Caja");
            DropForeignKey("dbo.RutaDocumento", "IdDocumento", "dbo.Documento");
            DropForeignKey("dbo.RutaDocumento", "IdRutaRed", "dbo.RutaRed");
            DropForeignKey("dbo.Lote", "IdTipoLote", "dbo.TipoLote");
            DropForeignKey("dbo.EtapaProceso", "IdTipoLote", "dbo.TipoLote");
            DropForeignKey("dbo.SeleccionExpediente", "IdEtapaProceso", "dbo.EtapaProceso");
            DropForeignKey("dbo.SeleccionCaja", "IdEtapaProceso", "dbo.EtapaProceso");
            DropForeignKey("dbo.PermisoEtapaRol", "IdEtapaProceso", "dbo.EtapaProceso");
            DropForeignKey("dbo.PermisoEtapa", "IdEtapaProceso", "dbo.EtapaProceso");
            DropForeignKey("dbo.MuestreoEtapa", "IdEtapaProceso", "dbo.EtapaProceso");
            DropForeignKey("dbo.MuestreoEtapa", "IdEtapaProcesoDeclinado", "dbo.EtapaProceso");
            DropForeignKey("dbo.MuestreoEtapa", "IdEtapaProcesoAprobado", "dbo.EtapaProceso");
            DropForeignKey("dbo.HistorialProceso", "IdEtapaProceso", "dbo.EtapaProceso");
            DropForeignKey("dbo.SeleccionExpediente", "IdExpediente", "dbo.Expediente");
            DropForeignKey("dbo.NotaExpediente", "IdExpediente", "dbo.Expediente");
            DropForeignKey("dbo.SeleccionExpediente", "IdEmpleado", "dbo.Empleado");
            DropForeignKey("dbo.SeleccionCaja", "IdEmpleado", "dbo.Empleado");
            DropForeignKey("dbo.RolEmpleado", "IdEmpleado", "dbo.Empleado");
            DropForeignKey("dbo.NotaExpediente", "IdEmpleado", "dbo.Empleado");
            DropForeignKey("dbo.NotaCaja", "IdEmpleado", "dbo.Empleado");
            DropForeignKey("dbo.JustificanteAsistencia", "IdEmpleadoJustificado", "dbo.Empleado");
            DropForeignKey("dbo.JustificanteAsistencia", "IdEmpleadoCreador", "dbo.Empleado");
            DropForeignKey("dbo.HistorialProceso", "IdEmpleado", "dbo.Empleado");
            DropForeignKey("dbo.EventoAsistencia", "IdEmpleado", "dbo.Empleado");
            DropForeignKey("dbo.SitioLaboral", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.ProyectoPlantillaMetadatos", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.ProyectoPlantillaMetadatos", "IdPlantillaMetadatos", "dbo.PlantillaMetadatos");
            DropForeignKey("dbo.CampoPlantillaMetadatos", "IdPlantillaMetadatos", "dbo.PlantillaMetadatos");
            DropForeignKey("dbo.ListaValoresCampoPlantillaMetadatos", "IdCampoPlantillaMetadatos", "dbo.CampoPlantillaMetadatos");
            DropForeignKey("dbo.PermisoEtapaRol", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.MetaProduccion", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.MetaDiariaProduccion", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.LoteProyecto", "IdTipoLote", "dbo.TipoLote");
            DropForeignKey("dbo.LoteProyecto", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.Lote", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.JustificanteAsistencia", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.IndicadorMetaProduccion", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.HorarioLaboral", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.HistorialProceso", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.Expediente", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.EventoAsistencia", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.EstadisticaLote", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.Lote", "IdSitioLaboral", "dbo.SitioLaboral");
            DropForeignKey("dbo.JustificanteAsistencia", "IdSitioLaboral", "dbo.SitioLaboral");
            DropForeignKey("dbo.TurnoHorarioLaboral", "IdHorarioLaboral", "dbo.HorarioLaboral");
            DropForeignKey("dbo.HorarioLaboral", "IdSitioLaboral", "dbo.SitioLaboral");
            DropForeignKey("dbo.RolEmpleado", "IdTurnoHorarioLaboral", "dbo.TurnoHorarioLaboral");
            DropForeignKey("dbo.RolEmpleado", "IdSitioLaboral", "dbo.SitioLaboral");
            DropForeignKey("dbo.RolSupervisado", "IdRolPadre", "dbo.Rol");
            DropForeignKey("dbo.RolSupervisado", "IdRolHijo", "dbo.Rol");
            DropForeignKey("dbo.RolEmpleado", "IdRol", "dbo.Rol");
            DropForeignKey("dbo.PermisoModulo", "IdRol", "dbo.Rol");
            DropForeignKey("dbo.PermisoModulo", "IdModuloSistema", "dbo.ModuloSistema");
            DropForeignKey("dbo.ModuloSistema", "IdModuloSistemaPadre", "dbo.ModuloSistema");
            DropForeignKey("dbo.PermisoModulo", "IdEmpleado", "dbo.Empleado");
            DropForeignKey("dbo.PermisoEtapaRol", "IdRol", "dbo.Rol");
            DropForeignKey("dbo.PermisoEtapa", "IdRol", "dbo.Rol");
            DropForeignKey("dbo.PermisoEtapa", "IdEmpleado", "dbo.Empleado");
            DropForeignKey("dbo.RolEmpleado", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.RolEmpleado", "IdHorarioLaboral", "dbo.HorarioLaboral");
            DropForeignKey("dbo.DiaHorarioLaboral", "IdTurnoHorarioLaboral", "dbo.TurnoHorarioLaboral");
            DropForeignKey("dbo.DiaHorarioLaboral", "IdHorarioLaboral", "dbo.HorarioLaboral");
            DropForeignKey("dbo.HistorialProceso", "IdSitioLaboral", "dbo.SitioLaboral");
            DropForeignKey("dbo.ResultadoMuestreo", "IdHistorialProceso", "dbo.HistorialProceso");
            DropForeignKey("dbo.HistorialMuestreo", "IdHistorialProceso", "dbo.HistorialProceso");
            DropForeignKey("dbo.HistorialMuestreo", "IdEmpleado", "dbo.Empleado");
            DropForeignKey("dbo.Expediente", "IdSitioLaboral", "dbo.SitioLaboral");
            DropForeignKey("dbo.EventoAsistencia", "IdSitioLaboral", "dbo.SitioLaboral");
            DropForeignKey("dbo.EstadisticaLote", "IdSitioLaboral", "dbo.SitioLaboral");
            DropForeignKey("dbo.Documento", "IdSitioLaboral", "dbo.SitioLaboral");
            DropForeignKey("dbo.Caja", "IdSitioLaboral", "dbo.SitioLaboral");
            DropForeignKey("dbo.SeleccionExpediente", "IdLote", "dbo.Lote");
            DropForeignKey("dbo.SeleccionCaja", "IdLote", "dbo.Lote");
            DropForeignKey("dbo.MetaDiariaProduccion", "IdMetaProduccion", "dbo.MetaProduccion");
            DropForeignKey("dbo.Lote", "IdMetaProduccion", "dbo.MetaProduccion");
            DropForeignKey("dbo.IndicadorMetaProduccion", "IdMetaProduccion", "dbo.MetaProduccion");
            DropForeignKey("dbo.ElementoMetaProdccion", "IdMetaProduccion", "dbo.MetaProduccion");
            DropForeignKey("dbo.IndicadorMetaProduccion", "IdElementoMetaProdccion", "dbo.ElementoMetaProdccion");
            DropForeignKey("dbo.ContribucionIndicadorMetaProduccion", "IdElementoMetaProdccion", "dbo.ElementoMetaProdccion");
            DropForeignKey("dbo.EstadisticaLote", "IdLote", "dbo.Lote");
            DropForeignKey("dbo.Caja", "IdLote", "dbo.Lote");
            DropForeignKey("dbo.Documento", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.Caja", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.EventoAsistencia", "IdJustificanteAsistencia", "dbo.JustificanteAsistencia");
            DropForeignKey("dbo.Caja", "IdEmpleado", "dbo.Empleado");
            DropForeignKey("dbo.Expediente", "IdEtapaProceso", "dbo.EtapaProceso");
            DropForeignKey("dbo.Documento", "IdExpediente", "dbo.Expediente");
            DropForeignKey("dbo.EtapaProceso", "IdEtapaProcesoPadre", "dbo.EtapaProceso");
            DropForeignKey("dbo.EstadoActualObjeto", "IdEtapaProceso", "dbo.EtapaProceso");
            DropForeignKey("dbo.Documento", "IdEtapaProceso", "dbo.EtapaProceso");
            DropForeignKey("dbo.DecisionEtapa", "IdEtapaProceso", "dbo.EtapaProceso");
            DropForeignKey("dbo.DecisionEtapa", "IdEtapaProcesoLink", "dbo.EtapaProceso");
            DropForeignKey("dbo.Caja", "IdEtapaProceso", "dbo.EtapaProceso");
            DropForeignKey("dbo.DocumentoTipoLote", "IdTipoLote", "dbo.TipoLote");
            DropForeignKey("dbo.Caja", "IdTipoLote", "dbo.TipoLote");
            DropForeignKey("dbo.Documento", "IdDocumentoTipoLote", "dbo.DocumentoTipoLote");
            DropForeignKey("dbo.ColaProcesamientoAgente", "IdCaja", "dbo.Caja");
            DropIndex("dbo.LogProcesoAgente", new[] { "IdCaja" });
            DropIndex("dbo.RutaDocumento", new[] { "IdDocumento" });
            DropIndex("dbo.RutaDocumento", new[] { "IdRutaRed" });
            DropIndex("dbo.MuestreoEtapa", new[] { "IdEtapaProcesoDeclinado" });
            DropIndex("dbo.MuestreoEtapa", new[] { "IdEtapaProcesoAprobado" });
            DropIndex("dbo.MuestreoEtapa", new[] { "IdEtapaProceso" });
            DropIndex("dbo.NotaCaja", new[] { "IdEmpleado" });
            DropIndex("dbo.NotaCaja", new[] { "IdCaja" });
            DropIndex("dbo.ListaValoresCampoPlantillaMetadatos", new[] { "IdCampoPlantillaMetadatos" });
            DropIndex("dbo.CampoPlantillaMetadatos", new[] { "IdPlantillaMetadatos" });
            DropIndex("dbo.ProyectoPlantillaMetadatos", new[] { "IdPlantillaMetadatos" });
            DropIndex("dbo.ProyectoPlantillaMetadatos", new[] { "IdProyecto" });
            DropIndex("dbo.LoteProyecto", new[] { "IdTipoLote" });
            DropIndex("dbo.LoteProyecto", new[] { "IdProyecto" });
            DropIndex("dbo.RolSupervisado", new[] { "IdRolHijo" });
            DropIndex("dbo.RolSupervisado", new[] { "IdRolPadre" });
            DropIndex("dbo.ModuloSistema", new[] { "IdModuloSistemaPadre" });
            DropIndex("dbo.PermisoModulo", new[] { "IdModuloSistema" });
            DropIndex("dbo.PermisoModulo", new[] { "IdRol" });
            DropIndex("dbo.PermisoModulo", new[] { "IdEmpleado" });
            DropIndex("dbo.PermisoEtapaRol", new[] { "IdEtapaProceso" });
            DropIndex("dbo.PermisoEtapaRol", new[] { "IdRol" });
            DropIndex("dbo.PermisoEtapaRol", new[] { "IdProyecto" });
            DropIndex("dbo.PermisoEtapa", new[] { "IdRol" });
            DropIndex("dbo.PermisoEtapa", new[] { "IdEmpleado" });
            DropIndex("dbo.PermisoEtapa", new[] { "IdEtapaProceso" });
            DropIndex("dbo.RolEmpleado", new[] { "IdTurnoHorarioLaboral" });
            DropIndex("dbo.RolEmpleado", new[] { "IdHorarioLaboral" });
            DropIndex("dbo.RolEmpleado", new[] { "IdSitioLaboral" });
            DropIndex("dbo.RolEmpleado", new[] { "IdProyecto" });
            DropIndex("dbo.RolEmpleado", new[] { "IdRol" });
            DropIndex("dbo.RolEmpleado", new[] { "IdEmpleado" });
            DropIndex("dbo.TurnoHorarioLaboral", new[] { "IdHorarioLaboral" });
            DropIndex("dbo.DiaHorarioLaboral", new[] { "IdTurnoHorarioLaboral" });
            DropIndex("dbo.DiaHorarioLaboral", new[] { "IdHorarioLaboral" });
            DropIndex("dbo.HorarioLaboral", new[] { "IdSitioLaboral" });
            DropIndex("dbo.HorarioLaboral", new[] { "IdProyecto" });
            DropIndex("dbo.ResultadoMuestreo", new[] { "IdHistorialProceso" });
            DropIndex("dbo.HistorialMuestreo", new[] { "IdEmpleado" });
            DropIndex("dbo.HistorialMuestreo", new[] { "IdHistorialProceso" });
            DropIndex("dbo.HistorialProceso", new[] { "IdEtapaProceso" });
            DropIndex("dbo.HistorialProceso", new[] { "IdEmpleado" });
            DropIndex("dbo.HistorialProceso", new[] { "IdSitioLaboral" });
            DropIndex("dbo.HistorialProceso", new[] { "IdProyecto" });
            DropIndex("dbo.SitioLaboral", new[] { "IdProyecto" });
            DropIndex("dbo.SeleccionExpediente", new[] { "IdEmpleado" });
            DropIndex("dbo.SeleccionExpediente", new[] { "IdLote" });
            DropIndex("dbo.SeleccionExpediente", new[] { "IdCaja" });
            DropIndex("dbo.SeleccionExpediente", new[] { "IdExpediente" });
            DropIndex("dbo.SeleccionExpediente", new[] { "IdEtapaProceso" });
            DropIndex("dbo.SeleccionCaja", new[] { "IdEmpleado" });
            DropIndex("dbo.SeleccionCaja", new[] { "IdLote" });
            DropIndex("dbo.SeleccionCaja", new[] { "IdCaja" });
            DropIndex("dbo.SeleccionCaja", new[] { "IdEtapaProceso" });
            DropIndex("dbo.MetaDiariaProduccion", new[] { "IdProyecto" });
            DropIndex("dbo.MetaDiariaProduccion", new[] { "IdMetaProduccion" });
            DropIndex("dbo.IndicadorMetaProduccion", new[] { "IdElementoMetaProdccion" });
            DropIndex("dbo.IndicadorMetaProduccion", new[] { "IdProyecto" });
            DropIndex("dbo.IndicadorMetaProduccion", new[] { "IdMetaProduccion" });
            DropIndex("dbo.ContribucionIndicadorMetaProduccion", new[] { "IdElementoMetaProdccion" });
            DropIndex("dbo.ElementoMetaProdccion", new[] { "IdMetaProduccion" });
            DropIndex("dbo.MetaProduccion", new[] { "IdProyecto" });
            DropIndex("dbo.Lote", new[] { "IdMetaProduccion" });
            DropIndex("dbo.Lote", new[] { "IdTipoLote" });
            DropIndex("dbo.Lote", new[] { "IdSitioLaboral" });
            DropIndex("dbo.Lote", new[] { "IdProyecto" });
            DropIndex("dbo.EstadisticaLote", new[] { "IdLote" });
            DropIndex("dbo.EstadisticaLote", new[] { "IdSitioLaboral" });
            DropIndex("dbo.EstadisticaLote", new[] { "IdProyecto" });
            DropIndex("dbo.JustificanteAsistencia", new[] { "IdEmpleadoCreador" });
            DropIndex("dbo.JustificanteAsistencia", new[] { "IdEmpleadoJustificado" });
            DropIndex("dbo.JustificanteAsistencia", new[] { "IdSitioLaboral" });
            DropIndex("dbo.JustificanteAsistencia", new[] { "IdProyecto" });
            DropIndex("dbo.EventoAsistencia", new[] { "IdJustificanteAsistencia" });
            DropIndex("dbo.EventoAsistencia", new[] { "IdProyecto" });
            DropIndex("dbo.EventoAsistencia", new[] { "IdSitioLaboral" });
            DropIndex("dbo.EventoAsistencia", new[] { "IdEmpleado" });
            DropIndex("dbo.NotaExpediente", new[] { "IdEmpleado" });
            DropIndex("dbo.NotaExpediente", new[] { "IdExpediente" });
            DropIndex("dbo.Expediente", new[] { "IdEtapaProceso" });
            DropIndex("dbo.Expediente", new[] { "IdCaja" });
            DropIndex("dbo.Expediente", new[] { "IdSitioLaboral" });
            DropIndex("dbo.Expediente", new[] { "IdProyecto" });
            DropIndex("dbo.EstadoActualObjeto", new[] { "IdEtapaProceso" });
            DropIndex("dbo.DecisionEtapa", new[] { "IdEtapaProcesoLink" });
            DropIndex("dbo.DecisionEtapa", new[] { "IdEtapaProceso" });
            DropIndex("dbo.EtapaProceso", new[] { "IdTipoLote" });
            DropIndex("dbo.EtapaProceso", new[] { "IdEtapaProcesoPadre" });
            DropIndex("dbo.DocumentoTipoLote", new[] { "IdTipoLote" });
            DropIndex("dbo.Documento", new[] { "IdEtapaProceso" });
            DropIndex("dbo.Documento", new[] { "IdDocumentoTipoLote" });
            DropIndex("dbo.Documento", new[] { "IdCaja" });
            DropIndex("dbo.Documento", new[] { "IdExpediente" });
            DropIndex("dbo.Documento", new[] { "IdSitioLaboral" });
            DropIndex("dbo.Documento", new[] { "IdProyecto" });
            DropIndex("dbo.ColaProcesamientoAgente", new[] { "IdCaja" });
            DropIndex("dbo.Caja", new[] { "IdTipoLote" });
            DropIndex("dbo.Caja", new[] { "IdEmpleado" });
            DropIndex("dbo.Caja", new[] { "IdEtapaProceso" });
            DropIndex("dbo.Caja", new[] { "IdLote" });
            DropIndex("dbo.Caja", new[] { "IdSitioLaboral" });
            DropIndex("dbo.Caja", new[] { "IdProyecto" });
            DropTable("dbo.XReporteFiscalia");
            DropTable("dbo.VistaResumenLote");
            DropTable("dbo.VistaResumenCajas");
            DropTable("dbo.VistaReporteHistorial");
            DropTable("dbo.VistaReporteEjecucionActual");
            DropTable("dbo.VistaProcesoActualCaja");
            DropTable("dbo.VistaHistorialCaja");
            DropTable("dbo.VistaExpedienteOrdenServicio");
            DropTable("dbo.VistaEstadoActualCaja");
            DropTable("dbo.VistaEstadisticaEmpleadoFinalizados");
            DropTable("dbo.VistaEstadisticaEmpleadoAbiertos");
            DropTable("dbo.VistaDetalleLote");
            DropTable("dbo.SegEmpleados");
            DropTable("dbo.LotesProyecto");
            DropTable("dbo.IndiceDocumento");
            DropTable("dbo.HistorialCaja");
            DropTable("dbo.FolderLF");
            DropTable("dbo.EstadisticaProcesoV1");
            DropTable("dbo.EstadisticaExpedientesV1");
            DropTable("dbo.LogProcesoAgente");
            DropTable("dbo.RutaRed");
            DropTable("dbo.RutaDocumento");
            DropTable("dbo.MuestreoEtapa");
            DropTable("dbo.NotaCaja");
            DropTable("dbo.ListaValoresCampoPlantillaMetadatos");
            DropTable("dbo.CampoPlantillaMetadatos");
            DropTable("dbo.PlantillaMetadatos");
            DropTable("dbo.ProyectoPlantillaMetadatos");
            DropTable("dbo.LoteProyecto");
            DropTable("dbo.RolSupervisado");
            DropTable("dbo.ModuloSistema");
            DropTable("dbo.PermisoModulo");
            DropTable("dbo.PermisoEtapaRol");
            DropTable("dbo.PermisoEtapa");
            DropTable("dbo.Rol");
            DropTable("dbo.RolEmpleado");
            DropTable("dbo.TurnoHorarioLaboral");
            DropTable("dbo.DiaHorarioLaboral");
            DropTable("dbo.HorarioLaboral");
            DropTable("dbo.ResultadoMuestreo");
            DropTable("dbo.HistorialMuestreo");
            DropTable("dbo.HistorialProceso");
            DropTable("dbo.SitioLaboral");
            DropTable("dbo.SeleccionExpediente");
            DropTable("dbo.SeleccionCaja");
            DropTable("dbo.MetaDiariaProduccion");
            DropTable("dbo.IndicadorMetaProduccion");
            DropTable("dbo.ContribucionIndicadorMetaProduccion");
            DropTable("dbo.ElementoMetaProdccion");
            DropTable("dbo.MetaProduccion");
            DropTable("dbo.Lote");
            DropTable("dbo.EstadisticaLote");
            DropTable("dbo.Proyecto");
            DropTable("dbo.JustificanteAsistencia");
            DropTable("dbo.EventoAsistencia");
            DropTable("dbo.Empleado");
            DropTable("dbo.NotaExpediente");
            DropTable("dbo.Expediente");
            DropTable("dbo.EstadoActualObjeto");
            DropTable("dbo.DecisionEtapa");
            DropTable("dbo.EtapaProceso");
            DropTable("dbo.TipoLote");
            DropTable("dbo.DocumentoTipoLote");
            DropTable("dbo.Documento");
            DropTable("dbo.ColaProcesamientoAgente");
            DropTable("dbo.Caja");
        }
    }
}
