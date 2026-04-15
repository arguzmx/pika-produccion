CREATE TABLE [dbo].[ElementoMetaProdccion] (
    [IdElementoMetaProdccion] [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [Tipo]                    [dbo].[tEnum]       NOT NULL,
    [Cantidad]                FLOAT (53)          NOT NULL,
    [IdMetaProduccion]        INT                 NULL,
    CONSTRAINT [PK_ElementoMetaProdccion] PRIMARY KEY CLUSTERED ([IdElementoMetaProdccion] ASC),
    CONSTRAINT [MetaProduccion_ElementoMetaProdccion] FOREIGN KEY ([IdMetaProduccion]) REFERENCES [dbo].[MetaProduccion] ([IdMetaProduccion])
);

