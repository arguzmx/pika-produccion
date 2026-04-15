CREATE TABLE [dbo].[CampoPlantillaMetadatos] (
    [IdCampoPlantillaMetadatos] [dbo].[tIdNumerico]  IDENTITY (1, 1) NOT NULL,
    [IdPlantillaMetadatos]      INT                  NOT NULL,
    [Nombre]                    [dbo].[tTextoCorto]  NOT NULL,
    [Indice]                    INT                  NOT NULL,
    [TipoDato]                  INT                  NOT NULL,
    [Default]                   [dbo].[tTextoMaximo] NULL,
    CONSTRAINT [PK_CampoPlantillaMetadatos] PRIMARY KEY CLUSTERED ([IdCampoPlantillaMetadatos] ASC),
    CONSTRAINT [PlantillaMetadatos_CampoPlantillaMetadatos] FOREIGN KEY ([IdPlantillaMetadatos]) REFERENCES [dbo].[PlantillaMetadatos] ([IdPlantillaMetadatos])
);


GO
CREATE NONCLUSTERED INDEX [IDX_CampoPlantillaMetadatos_Plantilla]
    ON [dbo].[CampoPlantillaMetadatos]([IdPlantillaMetadatos] ASC);

