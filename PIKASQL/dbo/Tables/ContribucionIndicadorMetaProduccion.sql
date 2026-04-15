CREATE TABLE [dbo].[ContribucionIndicadorMetaProduccion] (
    [IdContribucionIndicadorMetaProduccion] [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [TipoObjeto]                            INT                 NOT NULL,
    [IdObjeto]                              INT                 NOT NULL,
    [IdElementoMetaProdccion]               INT                 NULL,
    CONSTRAINT [PK_ContribucionIndicadorMetaProduccion] PRIMARY KEY CLUSTERED ([IdContribucionIndicadorMetaProduccion] ASC),
    CONSTRAINT [ElementoMetaProdccion_ContribucionIndicadorMetaProduccion] FOREIGN KEY ([IdElementoMetaProdccion]) REFERENCES [dbo].[ElementoMetaProdccion] ([IdElementoMetaProdccion])
);


GO
CREATE NONCLUSTERED INDEX [IDX_ContribucionIndicadorMetaProduccion_Objeto]
    ON [dbo].[ContribucionIndicadorMetaProduccion]([TipoObjeto] ASC, [IdObjeto] ASC);

