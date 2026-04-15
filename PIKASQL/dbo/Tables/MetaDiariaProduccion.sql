CREATE TABLE [dbo].[MetaDiariaProduccion] (
    [IdMetaDiariaProduccion] [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdMetaProduccion]       INT                 NOT NULL,
    [IdProyecto]             VARCHAR (50)        NOT NULL,
    [Fecha]                  DATETIME            NOT NULL,
    [TipoObjetoAsociado]     [dbo].[tEnum]       NOT NULL,
    [Cantidad]               FLOAT (53)          NOT NULL,
    [Etapa]                  [dbo].[tTextoCorto] NOT NULL,
    [EsControl]              BIT                 NOT NULL,
    CONSTRAINT [PK_MetaDiariaProduccion] PRIMARY KEY CLUSTERED ([IdMetaDiariaProduccion] ASC),
    CONSTRAINT [MetaProduccion_MetaDiariaProduccion] FOREIGN KEY ([IdMetaProduccion]) REFERENCES [dbo].[MetaProduccion] ([IdMetaProduccion]),
    CONSTRAINT [Proyecto_MetaDiariaProduccion] FOREIGN KEY ([IdProyecto]) REFERENCES [dbo].[Proyecto] ([IdProyecto])
);

