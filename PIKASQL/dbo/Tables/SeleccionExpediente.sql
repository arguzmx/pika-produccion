CREATE TABLE [dbo].[SeleccionExpediente] (
    [IdSeleccionExpediente] [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdEtapaProceso]        VARCHAR (50)        NOT NULL,
    [IdExpediente]          INT                 NOT NULL,
    [IdCaja]                INT                 NOT NULL,
    [IdLote]                INT                 NOT NULL,
    [IdEmpleado]            VARCHAR (50)        NOT NULL,
    [IdGrupoSeleccion]      [dbo].[tGUID]       NOT NULL,
    CONSTRAINT [PK_SeleccionExpediente] PRIMARY KEY CLUSTERED ([IdSeleccionExpediente] ASC),
    CONSTRAINT [Caja_SeleccionExpediente] FOREIGN KEY ([IdCaja]) REFERENCES [dbo].[Caja] ([IdCaja]),
    CONSTRAINT [Empleado_SeleccionExpediente] FOREIGN KEY ([IdEmpleado]) REFERENCES [dbo].[Empleado] ([IdEmpleado]),
    CONSTRAINT [EtapaProceso_SeleccionExpediente] FOREIGN KEY ([IdEtapaProceso]) REFERENCES [dbo].[EtapaProceso] ([IdEtapaProceso]),
    CONSTRAINT [Expediente_SeleccionExpediente] FOREIGN KEY ([IdExpediente]) REFERENCES [dbo].[Expediente] ([IdExpediente]),
    CONSTRAINT [Lote_SeleccionExpediente] FOREIGN KEY ([IdLote]) REFERENCES [dbo].[Lote] ([IdLote])
);


GO
CREATE NONCLUSTERED INDEX [IDX_SeleccionExpediente_Caja]
    ON [dbo].[SeleccionExpediente]([IdCaja] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_SeleccionExpediente_Etapa]
    ON [dbo].[SeleccionExpediente]([IdEtapaProceso] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_SeleccionExpediente_GrupoSeleccion]
    ON [dbo].[SeleccionExpediente]([IdGrupoSeleccion] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_SeleccionExpediente_Lote]
    ON [dbo].[SeleccionExpediente]([IdLote] ASC);

