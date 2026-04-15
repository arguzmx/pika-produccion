CREATE TABLE [dbo].[LoteProyecto] (
    [IdLoteProyecto] [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdProyecto]     VARCHAR (50)        NULL,
    [IdTipoLote]     VARCHAR (50)        NULL,
    CONSTRAINT [PK_LoteProyecto] PRIMARY KEY CLUSTERED ([IdLoteProyecto] ASC),
    CONSTRAINT [Proyecto_LoteProyecto] FOREIGN KEY ([IdProyecto]) REFERENCES [dbo].[Proyecto] ([IdProyecto]),
    CONSTRAINT [TipoLote_LoteProyecto] FOREIGN KEY ([IdTipoLote]) REFERENCES [dbo].[TipoLote] ([IdTipoLote])
);

