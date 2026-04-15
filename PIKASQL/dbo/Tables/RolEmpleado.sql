CREATE TABLE [dbo].[RolEmpleado] (
    [IdRolEmpleado]         [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdEmpleado]            VARCHAR (50)        NOT NULL,
    [IdRol]                 VARCHAR (50)        NOT NULL,
    [IdProyecto]            VARCHAR (50)        NULL,
    [IdSitioLaboral]        VARCHAR (50)        NULL,
    [IdHorarioLaboral]      INT                 NULL,
    [IdTurnoHorarioLaboral] INT                 NULL,
    CONSTRAINT [PK_RolEmpleado] PRIMARY KEY CLUSTERED ([IdRolEmpleado] ASC),
    CONSTRAINT [Empleado_RolEmpleado] FOREIGN KEY ([IdEmpleado]) REFERENCES [dbo].[Empleado] ([IdEmpleado]),
    CONSTRAINT [HorarioLaboral_RolEmpleado] FOREIGN KEY ([IdHorarioLaboral]) REFERENCES [dbo].[HorarioLaboral] ([IdHorarioLaboral]),
    CONSTRAINT [Proyecto_RolEmpleado] FOREIGN KEY ([IdProyecto]) REFERENCES [dbo].[Proyecto] ([IdProyecto]),
    CONSTRAINT [Rol_RolEmpleado] FOREIGN KEY ([IdRol]) REFERENCES [dbo].[Rol] ([IdRol]),
    CONSTRAINT [SitioLaboral_RolEmpleado] FOREIGN KEY ([IdSitioLaboral]) REFERENCES [dbo].[SitioLaboral] ([IdSitioLaboral]),
    CONSTRAINT [TurnoHorarioLaboral_RolEmpleado] FOREIGN KEY ([IdTurnoHorarioLaboral]) REFERENCES [dbo].[TurnoHorarioLaboral] ([IdTurnoHorarioLaboral])
);


GO
CREATE NONCLUSTERED INDEX [IDX_RolEmpleado_Empleado]
    ON [dbo].[RolEmpleado]([IdEmpleado] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_RolEmpleado_Rol]
    ON [dbo].[RolEmpleado]([IdRol] ASC);

