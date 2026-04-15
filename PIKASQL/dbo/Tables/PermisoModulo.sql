CREATE TABLE [dbo].[PermisoModulo] (
    [IdPermisoModulo] [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdEmpleado]      VARCHAR (50)        NULL,
    [IdRol]           VARCHAR (50)        NULL,
    [IdModuloSistema] VARCHAR (50)        NOT NULL,
    [TipoAcceso]      [dbo].[tEnum]       NOT NULL,
    [Lectura]         BIT                 NOT NULL,
    [Escritura]       BIT                 NOT NULL,
    [Eliminacion]     BIT                 NOT NULL,
    CONSTRAINT [PK_PermisoModulo] PRIMARY KEY CLUSTERED ([IdPermisoModulo] ASC),
    CONSTRAINT [Empleado_PermisoModulo] FOREIGN KEY ([IdEmpleado]) REFERENCES [dbo].[Empleado] ([IdEmpleado]),
    CONSTRAINT [ModuloSistema_PermisoModulo] FOREIGN KEY ([IdModuloSistema]) REFERENCES [dbo].[ModuloSistema] ([IdModuloSistema]),
    CONSTRAINT [Rol_PermisoModulo] FOREIGN KEY ([IdRol]) REFERENCES [dbo].[Rol] ([IdRol])
);


GO
CREATE NONCLUSTERED INDEX [IDX_PermisoModulo_Empleado]
    ON [dbo].[PermisoModulo]([IdEmpleado] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_PermisoModulo_Rol]
    ON [dbo].[PermisoModulo]([IdRol] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_PermisoModulo_Tipo]
    ON [dbo].[PermisoModulo]([TipoAcceso] ASC);

