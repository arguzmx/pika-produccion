CREATE TABLE [dbo].[PermisoEtapaRol] (
    [PermisoEtapaRol] [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdProyecto]      VARCHAR (50)        NOT NULL,
    [IdRol]           VARCHAR (50)        NOT NULL,
    [IdEtapaProceso]  VARCHAR (50)        NOT NULL,
    [Ver]             BIT                 NOT NULL,
    [Ejecutar]        BIT                 NOT NULL,
    [Crear]           BIT                 NOT NULL,
    [Eliminar]        BIT                 NOT NULL,
    [CambiarEstado]   BIT                 NOT NULL,
    CONSTRAINT [PK_PermisoEtapaRol] PRIMARY KEY CLUSTERED ([PermisoEtapaRol] ASC),
    CONSTRAINT [EtapaProceso_PermisoEtapaRol] FOREIGN KEY ([IdEtapaProceso]) REFERENCES [dbo].[EtapaProceso] ([IdEtapaProceso]),
    CONSTRAINT [Proyecto_PermisoEtapaRol] FOREIGN KEY ([IdProyecto]) REFERENCES [dbo].[Proyecto] ([IdProyecto]),
    CONSTRAINT [Rol_PermisoEtapaRol] FOREIGN KEY ([IdRol]) REFERENCES [dbo].[Rol] ([IdRol])
);


GO
CREATE NONCLUSTERED INDEX [IDX_PermisoEtapaRol_Proyecto]
    ON [dbo].[PermisoEtapaRol]([IdProyecto] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_PermisoEtapaRol_Rol]
    ON [dbo].[PermisoEtapaRol]([IdRol] ASC);

