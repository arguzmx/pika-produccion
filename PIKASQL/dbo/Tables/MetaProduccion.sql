CREATE TABLE [dbo].[MetaProduccion] (
    [IdMetaProduccion] [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdProyecto]       VARCHAR (50)        NOT NULL,
    [Nombre]           [dbo].[tTextoCorto] NOT NULL,
    [FechaMeta]        DATETIME            NOT NULL,
    [InicioMeta]       DATETIME            DEFAULT (getdate()) NOT NULL,
    CONSTRAINT [PK_MetaProduccion] PRIMARY KEY CLUSTERED ([IdMetaProduccion] ASC),
    CONSTRAINT [Proyecto_MetaProduccion] FOREIGN KEY ([IdProyecto]) REFERENCES [dbo].[Proyecto] ([IdProyecto])
);

