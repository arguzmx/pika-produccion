CREATE TABLE [dbo].[Rol] (
    [IdRol]        [dbo].[tGUID]       NOT NULL,
    [Nombre]       [dbo].[tTextoCorto] NOT NULL,
    [Descripcion]  [dbo].[tTextoLargo] NOT NULL,
    [EsSupervisor] BIT                 NOT NULL,
    CONSTRAINT [PK_Rol] PRIMARY KEY CLUSTERED ([IdRol] ASC)
);

