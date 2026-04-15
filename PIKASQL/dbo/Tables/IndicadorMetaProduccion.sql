CREATE TABLE [dbo].[IndicadorMetaProduccion] (
    [IdIndicadorMetaProduccion] [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdMetaProduccion]          INT                 NOT NULL,
    [IdProyecto]                VARCHAR (50)        NOT NULL,
    [IdElementoMetaProdccion]   INT                 NOT NULL,
    [ValorMeta]                 FLOAT (53)          NOT NULL,
    [ValorActual]               FLOAT (53)          NOT NULL,
    CONSTRAINT [PK_IndicadorMetaProduccion] PRIMARY KEY CLUSTERED ([IdIndicadorMetaProduccion] ASC),
    CONSTRAINT [ElementoMetaProdccion_IndicadorMetaProduccion] FOREIGN KEY ([IdElementoMetaProdccion]) REFERENCES [dbo].[ElementoMetaProdccion] ([IdElementoMetaProdccion]),
    CONSTRAINT [MetaProduccion_IndicadorMetaProduccion] FOREIGN KEY ([IdMetaProduccion]) REFERENCES [dbo].[MetaProduccion] ([IdMetaProduccion]),
    CONSTRAINT [Proyecto_IndicadorMetaProduccion] FOREIGN KEY ([IdProyecto]) REFERENCES [dbo].[Proyecto] ([IdProyecto])
);

