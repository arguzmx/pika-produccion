CREATE TABLE [dbo].[Proyecto] (
    [IdProyecto]       [dbo].[tGUID]       NOT NULL,
    [Nombre]           [dbo].[tTextoLargo] NOT NULL,
    [FechaCreacion]    DATETIME            NOT NULL,
    [NombreSupervisor] VARCHAR (100)       DEFAULT ('') NOT NULL,
    [Telefono]         VARCHAR (20)        DEFAULT ('') NOT NULL,
    [Email]            VARCHAR (250)       DEFAULT ('') NOT NULL,
    [Direccion]        VARCHAR (500)       DEFAULT ('') NOT NULL,
    CONSTRAINT [PK_Proyecto] PRIMARY KEY CLUSTERED ([IdProyecto] ASC)
);

