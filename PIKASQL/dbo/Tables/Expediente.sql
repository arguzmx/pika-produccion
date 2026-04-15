CREATE TABLE [dbo].[Expediente] (
    [IdExpediente]   [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdProyecto]     VARCHAR (50)        NOT NULL,
    [IdSitioLaboral] VARCHAR (50)        NOT NULL,
    [IdCaja]         INT                 NOT NULL,
    [CodigoInterno]  [dbo].[tTextoCorto] NOT NULL,
    [CodigoExterno]  [dbo].[tTextoCorto] NOT NULL,
    [IdEtapaProceso] VARCHAR (50)        NULL,
    [Indice]         INT                 NOT NULL,
    CONSTRAINT [PK_Expediente] PRIMARY KEY CLUSTERED ([IdExpediente] ASC),
    CONSTRAINT [Caja_Expediente] FOREIGN KEY ([IdCaja]) REFERENCES [dbo].[Caja] ([IdCaja]),
    CONSTRAINT [EtapaProceso_Expediente] FOREIGN KEY ([IdEtapaProceso]) REFERENCES [dbo].[EtapaProceso] ([IdEtapaProceso]),
    CONSTRAINT [Proyecto_Expediente] FOREIGN KEY ([IdProyecto]) REFERENCES [dbo].[Proyecto] ([IdProyecto]),
    CONSTRAINT [SitioLaboral_Expediente] FOREIGN KEY ([IdSitioLaboral]) REFERENCES [dbo].[SitioLaboral] ([IdSitioLaboral])
);


GO
CREATE NONCLUSTERED INDEX [IDX_Expediente_Caja]
    ON [dbo].[Expediente]([IdCaja] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_Expediente_Proyecto]
    ON [dbo].[Expediente]([IdProyecto] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_Expediente_Sitio]
    ON [dbo].[Expediente]([IdSitioLaboral] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_Expediente_CodigoInterno]
    ON [dbo].[Expediente]([CodigoInterno] ASC);

