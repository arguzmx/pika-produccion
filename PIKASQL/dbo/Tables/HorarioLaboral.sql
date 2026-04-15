CREATE TABLE [dbo].[HorarioLaboral] (
    [IdHorarioLaboral] [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [Nombre]           [dbo].[tTextoCorto] NOT NULL,
    [IdProyecto]       VARCHAR (50)        NOT NULL,
    [IdSitioLaboral]   VARCHAR (50)        NULL,
    PRIMARY KEY CLUSTERED ([IdHorarioLaboral] ASC),
    CONSTRAINT [Proyecto_HorarioLaboral] FOREIGN KEY ([IdProyecto]) REFERENCES [dbo].[Proyecto] ([IdProyecto]),
    CONSTRAINT [SitioLaboral_HorarioLaboral] FOREIGN KEY ([IdSitioLaboral]) REFERENCES [dbo].[SitioLaboral] ([IdSitioLaboral])
);

