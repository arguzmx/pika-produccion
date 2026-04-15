CREATE TABLE [dbo].[RutaRed] (
    [IdRutaRed]  [dbo].[tGUID]       NOT NULL,
    [Nombre]     [dbo].[tTextoCorto] NOT NULL,
    [Ruta]       [dbo].[tTextoLargo] NOT NULL,
    [Usuario]    [dbo].[tTextoCorto] NOT NULL,
    [Contrasena] [dbo].[tTextoCorto] NOT NULL,
    [Dominio]    VARCHAR (100)       NOT NULL,
    [TipoRuta]   [dbo].[tEnum]       DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_RutaRed] PRIMARY KEY CLUSTERED ([IdRutaRed] ASC)
);

