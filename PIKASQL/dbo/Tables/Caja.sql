CREATE TABLE [dbo].[Caja] (
    [IdCaja]            [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdProyecto]        VARCHAR (50)        NOT NULL,
    [IdSitioLaboral]    VARCHAR (50)        NOT NULL,
    [IdLote]            INT                 NOT NULL,
    [IdEtapaProceso]    VARCHAR (50)        NULL,
    [CodigoInterno]     [dbo].[tTextoCorto] NOT NULL,
    [CodigoExterno]     [dbo].[tTextoCorto] NOT NULL,
    [Indice]            INT                 NOT NULL,
    [IdEmpleado]        VARCHAR (50)        NULL,
    [FechaAsignacion]   DATETIME            NULL,
    [ProcesoFinalizado] BIT                 NOT NULL,
    [ConteoExpedientes] INT                 DEFAULT ((0)) NOT NULL,
    [EstadoCaja]        [dbo].[tEnum]       DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_Caja] PRIMARY KEY CLUSTERED ([IdCaja] ASC),
    CONSTRAINT [Empleado_Caja] FOREIGN KEY ([IdEmpleado]) REFERENCES [dbo].[Empleado] ([IdEmpleado]),
    CONSTRAINT [EtapaProceso_Caja] FOREIGN KEY ([IdEtapaProceso]) REFERENCES [dbo].[EtapaProceso] ([IdEtapaProceso]),
    CONSTRAINT [Lote_Caja] FOREIGN KEY ([IdLote]) REFERENCES [dbo].[Lote] ([IdLote]),
    CONSTRAINT [Proyecto_Caja] FOREIGN KEY ([IdProyecto]) REFERENCES [dbo].[Proyecto] ([IdProyecto]),
    CONSTRAINT [SitioLaboral_Caja] FOREIGN KEY ([IdSitioLaboral]) REFERENCES [dbo].[SitioLaboral] ([IdSitioLaboral])
);


GO
CREATE NONCLUSTERED INDEX [IDX_Caja_Lote]
    ON [dbo].[Caja]([IdLote] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_Caja_Proyecto]
    ON [dbo].[Caja]([IdProyecto] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_Caja_Sitio]
    ON [dbo].[Caja]([IdSitioLaboral] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_Caja_Cinterno]
    ON [dbo].[Caja]([CodigoInterno] ASC);

