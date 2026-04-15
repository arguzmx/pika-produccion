CREATE TABLE [dbo].[TipoLote] (
    [IdTipoLote]  [dbo].[tGUID]       NOT NULL,
    [Nombre]      [dbo].[tTextoCorto] NOT NULL,
    [Descripcion] [dbo].[tTextoLargo] NOT NULL,
    CONSTRAINT [PK_TipoLote] PRIMARY KEY CLUSTERED ([IdTipoLote] ASC)
);

