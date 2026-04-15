CREATE TABLE [dbo].[PermisoEtapa] (
    [IdPermisoEtapa] [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdEtapaProceso] VARCHAR (50)        NOT NULL,
    [IdEmpleado]     VARCHAR (50)        NULL,
    [IdRol]          VARCHAR (50)        NULL,
    [TipoAcceso]     [dbo].[tEnum]       NOT NULL,
    [Lectura]        BIT                 NOT NULL,
    [Escritura]      BIT                 NOT NULL,
    [Eliminacion]    BIT                 NOT NULL,
    CONSTRAINT [PK_PermisoEtapa] PRIMARY KEY CLUSTERED ([IdPermisoEtapa] ASC),
    CONSTRAINT [Empleado_PermisoEtapa] FOREIGN KEY ([IdEmpleado]) REFERENCES [dbo].[Empleado] ([IdEmpleado]),
    CONSTRAINT [EtapaProceso_PermisoEtapa] FOREIGN KEY ([IdEtapaProceso]) REFERENCES [dbo].[EtapaProceso] ([IdEtapaProceso]),
    CONSTRAINT [Rol_PermisoEtapa] FOREIGN KEY ([IdRol]) REFERENCES [dbo].[Rol] ([IdRol])
);


GO
CREATE NONCLUSTERED INDEX [IDX_PermisoEtapa_Empleado]
    ON [dbo].[PermisoEtapa]([IdEmpleado] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_PermisoEtapa_Rol]
    ON [dbo].[PermisoEtapa]([IdRol] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_PermisoEtapa_Topo]
    ON [dbo].[PermisoEtapa]([TipoAcceso] ASC);

