CREATE TABLE [dbo].[Documento] (
    [IdDocumento]         [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdProyecto]          VARCHAR (50)        NULL,
    [IdSitioLaboral]      VARCHAR (50)        NULL,
    [IdExpediente]        INT                 NOT NULL,
    [IdCaja]              INT                 NOT NULL,
    [IdDocumentoTipoLote] VARCHAR (50)        NOT NULL,
    [CodigoInterno]       [dbo].[tTextoCorto] NOT NULL,
    [CodigoExterno]       [dbo].[tTextoCorto] NOT NULL,
    [IdEtapaProceso]      VARCHAR (50)        NULL,
    [Indice]              INT                 NOT NULL,
    CONSTRAINT [PK_Documento] PRIMARY KEY CLUSTERED ([IdDocumento] ASC),
    CONSTRAINT [Caja_Documento] FOREIGN KEY ([IdCaja]) REFERENCES [dbo].[Caja] ([IdCaja]),
    CONSTRAINT [DocumentoTipoLote_Documento] FOREIGN KEY ([IdDocumentoTipoLote]) REFERENCES [dbo].[DocumentoTipoLote] ([IdDocumentoTipoLote]),
    CONSTRAINT [EtapaProceso_Documento] FOREIGN KEY ([IdEtapaProceso]) REFERENCES [dbo].[EtapaProceso] ([IdEtapaProceso]),
    CONSTRAINT [Expediente_Documento] FOREIGN KEY ([IdExpediente]) REFERENCES [dbo].[Expediente] ([IdExpediente]),
    CONSTRAINT [Proyecto_Documento] FOREIGN KEY ([IdProyecto]) REFERENCES [dbo].[Proyecto] ([IdProyecto]),
    CONSTRAINT [SitioLaboral_Documento] FOREIGN KEY ([IdSitioLaboral]) REFERENCES [dbo].[SitioLaboral] ([IdSitioLaboral])
);


GO
CREATE NONCLUSTERED INDEX [IDX_Documento_Expediente]
    ON [dbo].[Documento]([IdExpediente] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_Documento_Caja]
    ON [dbo].[Documento]([IdCaja] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_Documento_TipoDoc]
    ON [dbo].[Documento]([IdDocumentoTipoLote] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_Documento_Proyecto]
    ON [dbo].[Documento]([IdProyecto] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_Documento_Sitio]
    ON [dbo].[Documento]([IdSitioLaboral] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_Documento_CodigoInterno]
    ON [dbo].[Documento]([CodigoInterno] ASC);

