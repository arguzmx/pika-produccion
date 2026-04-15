CREATE TABLE [dbo].[DocumentoTipoLote] (
    [IdDocumentoTipoLote] [dbo].[tGUID]       NOT NULL,
    [IdTipoLote]          VARCHAR (50)        NOT NULL,
    [Nombre]              [dbo].[tTextoCorto] NOT NULL,
    [Obligatorio]         BIT                 NOT NULL,
    [CSVFormatoSalida]    VARCHAR (200)       NOT NULL,
    [CSVResolucion]       VARCHAR (200)       NOT NULL,
    [CSVColor]            VARCHAR (200)       NOT NULL,
    [Indice]              INT                 NOT NULL,
    CONSTRAINT [PK_DocumentoTipoLote] PRIMARY KEY CLUSTERED ([IdDocumentoTipoLote] ASC),
    CONSTRAINT [TipoLote_DocumentoTipoLote] FOREIGN KEY ([IdTipoLote]) REFERENCES [dbo].[TipoLote] ([IdTipoLote])
);


GO
CREATE NONCLUSTERED INDEX [IDX_DocumentoTipoLote_TipoLote]
    ON [dbo].[DocumentoTipoLote]([IdTipoLote] ASC);

