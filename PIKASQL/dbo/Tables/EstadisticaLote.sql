CREATE TABLE [dbo].[EstadisticaLote] (
    [IdEstadisticaLote]   [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdProyecto]          VARCHAR (50)        NOT NULL,
    [IdSitioLaboral]      VARCHAR (50)        NOT NULL,
    [IdLote]              INT                 NOT NULL,
    [Tipo]                [dbo].[tTextoCorto] NOT NULL,
    [Estado]              [dbo].[tTextoCorto] NOT NULL,
    [Conteo]              INT                 NOT NULL,
    [UltimaActualizacion] DATETIME            NOT NULL,
    CONSTRAINT [PK_EstadisticaLote] PRIMARY KEY CLUSTERED ([IdEstadisticaLote] ASC),
    CONSTRAINT [Lote_EstadisticaLote] FOREIGN KEY ([IdLote]) REFERENCES [dbo].[Lote] ([IdLote]),
    CONSTRAINT [Proyecto_EstadisticaLote] FOREIGN KEY ([IdProyecto]) REFERENCES [dbo].[Proyecto] ([IdProyecto]),
    CONSTRAINT [SitioLaboral_EstadisticaLote] FOREIGN KEY ([IdSitioLaboral]) REFERENCES [dbo].[SitioLaboral] ([IdSitioLaboral])
);


GO
CREATE NONCLUSTERED INDEX [IDX_EstadisticaLote_Proyecto]
    ON [dbo].[EstadisticaLote]([IdProyecto] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_EstadisticaLote_Sitio]
    ON [dbo].[EstadisticaLote]([IdSitioLaboral] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_EstadisticaLote_Lote]
    ON [dbo].[EstadisticaLote]([IdLote] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_EstadisticaLote_Tipo]
    ON [dbo].[EstadisticaLote]([Tipo] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_EstadisticaLote_Estado]
    ON [dbo].[EstadisticaLote]([Estado] ASC);

