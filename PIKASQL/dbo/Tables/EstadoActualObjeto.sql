CREATE TABLE [dbo].[EstadoActualObjeto] (
    [EstadoActualObjetoId]  [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [TipoObjetoAplicable]   INT                 NOT NULL,
    [IdObjetoAsociado]      INT                 NOT NULL,
    [IdEtapaProceso]        VARCHAR (50)        NOT NULL,
    [FechaAsignacionEstado] DATETIME            DEFAULT (getdate()) NOT NULL,
    [EstadoProceso]         SMALLINT            DEFAULT ((0)) NOT NULL,
    [IdEmpleado]            VARCHAR (50)        NULL,
    CONSTRAINT [PK_EstadoActualObjeto] PRIMARY KEY CLUSTERED ([EstadoActualObjetoId] ASC),
    CONSTRAINT [EtapaProceso_EstadoActualObjeto] FOREIGN KEY ([IdEtapaProceso]) REFERENCES [dbo].[EtapaProceso] ([IdEtapaProceso])
);


GO
CREATE NONCLUSTERED INDEX [IDX_EstadoActualObjeto_EstadoProceso]
    ON [dbo].[EstadoActualObjeto]([EstadoProceso] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_EstadoActualObjeto_EtapaProceso]
    ON [dbo].[EstadoActualObjeto]([IdEtapaProceso] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_EstadoActualObjeto_ObjetoAsociado]
    ON [dbo].[EstadoActualObjeto]([TipoObjetoAplicable] ASC, [IdObjetoAsociado] ASC);

