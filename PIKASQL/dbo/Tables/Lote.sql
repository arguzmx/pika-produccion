CREATE TABLE [dbo].[Lote] (
    [IdLote]           [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdProyecto]       VARCHAR (50)        NOT NULL,
    [IdSitioLaboral]   VARCHAR (50)        NOT NULL,
    [IdTipoLote]       VARCHAR (50)        NOT NULL,
    [Nombre]           [dbo].[tTextoCorto] NOT NULL,
    [FechaCreacion]    DATETIME            CONSTRAINT [DEF_Lote_FechaCreacion] DEFAULT (getdate()) NOT NULL,
    [Estado]           [dbo].[tEnum]       CONSTRAINT [DEF_Lote_Estado] DEFAULT ((0)) NOT NULL,
    [Indice]           INT                 NOT NULL,
    [IdMetaProduccion] INT                 NULL,
    CONSTRAINT [PK_Lote] PRIMARY KEY CLUSTERED ([IdLote] ASC),
    CONSTRAINT [MetaProduccion_Lote] FOREIGN KEY ([IdMetaProduccion]) REFERENCES [dbo].[MetaProduccion] ([IdMetaProduccion]),
    CONSTRAINT [Proyecto_Lote] FOREIGN KEY ([IdProyecto]) REFERENCES [dbo].[Proyecto] ([IdProyecto]),
    CONSTRAINT [SitioLaboral_Lote] FOREIGN KEY ([IdSitioLaboral]) REFERENCES [dbo].[SitioLaboral] ([IdSitioLaboral]),
    CONSTRAINT [TipoLote_Lote] FOREIGN KEY ([IdTipoLote]) REFERENCES [dbo].[TipoLote] ([IdTipoLote])
);


GO
CREATE NONCLUSTERED INDEX [IDX_Lote_Proyecto]
    ON [dbo].[Lote]([IdProyecto] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_Lote_Sitio]
    ON [dbo].[Lote]([IdSitioLaboral] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_Lote_FechaC]
    ON [dbo].[Lote]([FechaCreacion] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_Lote_TipoLote]
    ON [dbo].[Lote]([IdTipoLote] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_Lote_Estado]
    ON [dbo].[Lote]([Estado] ASC);

