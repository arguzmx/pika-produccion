CREATE TABLE [dbo].[HistorialProceso] (
    [IdHistorialProceso]     [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdProyecto]             VARCHAR (50)        NOT NULL,
    [IdSitioLaboral]         VARCHAR (50)        NOT NULL,
    [IdEmpleado]             VARCHAR (50)        NOT NULL,
    [IdEtapaProceso]         VARCHAR (50)        NOT NULL,
    [FechaRegistro]          DATETIME            NOT NULL,
    [FechaInicio]            DATETIME            NOT NULL,
    [FechaFinalizacion]      DATETIME            NULL,
    [TipoObjetoAplicable]    INT                 NOT NULL,
    [IdEmpleadosAdicionales] VARCHAR (MAX)       NOT NULL,
    [IdObjetoAsociado]       INT                 NOT NULL,
    [EstadoProceso]          SMALLINT            DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_HistorialProceso] PRIMARY KEY CLUSTERED ([IdHistorialProceso] ASC),
    CONSTRAINT [Empleado_HistorialProceso] FOREIGN KEY ([IdEmpleado]) REFERENCES [dbo].[Empleado] ([IdEmpleado]),
    CONSTRAINT [EtapaProceso_HistorialProceso] FOREIGN KEY ([IdEtapaProceso]) REFERENCES [dbo].[EtapaProceso] ([IdEtapaProceso]),
    CONSTRAINT [Proyecto_HistorialProceso] FOREIGN KEY ([IdProyecto]) REFERENCES [dbo].[Proyecto] ([IdProyecto]),
    CONSTRAINT [SitioLaboral_HistorialProceso] FOREIGN KEY ([IdSitioLaboral]) REFERENCES [dbo].[SitioLaboral] ([IdSitioLaboral])
);


GO
CREATE NONCLUSTERED INDEX [IDX_HistorialProceso_Proyecto]
    ON [dbo].[HistorialProceso]([IdProyecto] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_HistorialProceso_Sitio]
    ON [dbo].[HistorialProceso]([IdSitioLaboral] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_HistorialProceso_Empleado]
    ON [dbo].[HistorialProceso]([IdEmpleado] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_HistorialProceso_FechaInicio]
    ON [dbo].[HistorialProceso]([FechaInicio] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_HistorialProceso_TipoObjeto]
    ON [dbo].[HistorialProceso]([TipoObjetoAplicable] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_HistorialProceso_FechaFin]
    ON [dbo].[HistorialProceso]([FechaFinalizacion] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_HistorialProceso_IdObjetoAsociado]
    ON [dbo].[HistorialProceso]([IdObjetoAsociado] ASC);

