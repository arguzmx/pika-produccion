CREATE TABLE [dbo].[JustificanteAsistencia] (
    [IdJustificanteAsistencia] [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdProyecto]               VARCHAR (50)        NOT NULL,
    [IdSitioLaboral]           VARCHAR (50)        NOT NULL,
    [FechaCreacion]            DATETIME            NOT NULL,
    [Motivo]                   VARCHAR (500)       NOT NULL,
    [FechaInicio]              DATETIME            NOT NULL,
    [FechaFin]                 DATETIME            NOT NULL,
    [IdEmpleadoJustificado]    VARCHAR (50)        NOT NULL,
    [IdEmpleadoCreador]        VARCHAR (50)        NULL,
    CONSTRAINT [PK_JustificanteAsistencia] PRIMARY KEY CLUSTERED ([IdJustificanteAsistencia] ASC),
    CONSTRAINT [Empleado_JustificanteAsistencia_creador] FOREIGN KEY ([IdEmpleadoCreador]) REFERENCES [dbo].[Empleado] ([IdEmpleado]),
    CONSTRAINT [Empleado_JustificanteAsistencia_empleado] FOREIGN KEY ([IdEmpleadoJustificado]) REFERENCES [dbo].[Empleado] ([IdEmpleado]),
    CONSTRAINT [Proyecto_JustificanteAsistencia] FOREIGN KEY ([IdProyecto]) REFERENCES [dbo].[Proyecto] ([IdProyecto]),
    CONSTRAINT [SitioLaboral_JustificanteAsistencia] FOREIGN KEY ([IdSitioLaboral]) REFERENCES [dbo].[SitioLaboral] ([IdSitioLaboral])
);

