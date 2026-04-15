CREATE TABLE [dbo].[RutaDocumento] (
    [IdRutaDocumento] [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdRutaRed]       VARCHAR (50)        NOT NULL,
    [IdDocumento]     INT                 NOT NULL,
    CONSTRAINT [PK_RutaDocumento] PRIMARY KEY CLUSTERED ([IdRutaDocumento] ASC),
    CONSTRAINT [Documento_RutaDocumento] FOREIGN KEY ([IdDocumento]) REFERENCES [dbo].[Documento] ([IdDocumento]),
    CONSTRAINT [RutaRed_RutaDocumento] FOREIGN KEY ([IdRutaRed]) REFERENCES [dbo].[RutaRed] ([IdRutaRed])
);


GO
CREATE NONCLUSTERED INDEX [IDX_RutaDocumento_Documento]
    ON [dbo].[RutaDocumento]([IdDocumento] ASC);

