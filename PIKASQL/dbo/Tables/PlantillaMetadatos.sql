CREATE TABLE [dbo].[PlantillaMetadatos] (
    [IdPlantillaMetadatos] [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [Nombre]               [dbo].[tTextoCorto] NOT NULL,
    CONSTRAINT [PK_PlantillaMetadatos] PRIMARY KEY CLUSTERED ([IdPlantillaMetadatos] ASC)
);

