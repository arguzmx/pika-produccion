CREATE TABLE [dbo].[SeleccionCaja] (
    [IdSeleccionCaja]  [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdEtapaProceso]   VARCHAR (50)        NOT NULL,
    [IdCaja]           INT                 NOT NULL,
    [IdLote]           INT                 NOT NULL,
    [IdEmpleado]       VARCHAR (50)        NOT NULL,
    [IdGrupoSeleccion] [dbo].[tGUID]       NOT NULL,
    CONSTRAINT [PK_SeleccionCaja] PRIMARY KEY CLUSTERED ([IdSeleccionCaja] ASC),
    CONSTRAINT [Caja_SeleccionCaja] FOREIGN KEY ([IdCaja]) REFERENCES [dbo].[Caja] ([IdCaja]),
    CONSTRAINT [Empleado_SeleccionCaja] FOREIGN KEY ([IdEmpleado]) REFERENCES [dbo].[Empleado] ([IdEmpleado]),
    CONSTRAINT [EtapaProceso_SeleccionCaja] FOREIGN KEY ([IdEtapaProceso]) REFERENCES [dbo].[EtapaProceso] ([IdEtapaProceso]),
    CONSTRAINT [Lote_SeleccionCaja] FOREIGN KEY ([IdLote]) REFERENCES [dbo].[Lote] ([IdLote])
);


GO
CREATE NONCLUSTERED INDEX [IDX_SeleccionCaja_GrupoSeleccion]
    ON [dbo].[SeleccionCaja]([IdGrupoSeleccion] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_SeleccionCaja_IdEtapa]
    ON [dbo].[SeleccionCaja]([IdEtapaProceso] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_SeleccionCaja_Lote]
    ON [dbo].[SeleccionCaja]([IdLote] ASC);

