CREATE TABLE [dbo].[SitioLaboral] (
    [IdSitioLaboral] [dbo].[tGUID]       NOT NULL,
    [IdProyecto]     VARCHAR (50)        NOT NULL,
    [Nombre]         VARCHAR (40)        NOT NULL,
    [Direccion]      [dbo].[tTextoLargo] NOT NULL,
    CONSTRAINT [PK_SitioLaboral] PRIMARY KEY CLUSTERED ([IdSitioLaboral] ASC),
    CONSTRAINT [Proyecto_SitioLaboral] FOREIGN KEY ([IdProyecto]) REFERENCES [dbo].[Proyecto] ([IdProyecto])
);


GO
CREATE NONCLUSTERED INDEX [IDX_SitioLaboral_Proyecto]
    ON [dbo].[SitioLaboral]([IdProyecto] ASC);

