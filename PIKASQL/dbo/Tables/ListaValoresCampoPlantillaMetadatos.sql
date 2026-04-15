CREATE TABLE [dbo].[ListaValoresCampoPlantillaMetadatos] (
    [IdListaValoresCampoPlantillaMetadatos] [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdCampoPlantillaMetadatos]             INT                 NOT NULL,
    [Valor]                                 [dbo].[tTextoLargo] NOT NULL,
    CONSTRAINT [PK_ListaValoresCampoPlantillaMetadatos] PRIMARY KEY CLUSTERED ([IdListaValoresCampoPlantillaMetadatos] ASC),
    CONSTRAINT [CampoPlantillaMetadatos_ListaValoresCampoPlantillaMetadatos] FOREIGN KEY ([IdCampoPlantillaMetadatos]) REFERENCES [dbo].[CampoPlantillaMetadatos] ([IdCampoPlantillaMetadatos])
);


GO
CREATE NONCLUSTERED INDEX [IDX_ListaValoresCampoPlantillaMetadatos_CampoPlantilla]
    ON [dbo].[ListaValoresCampoPlantillaMetadatos]([IdCampoPlantillaMetadatos] ASC);

