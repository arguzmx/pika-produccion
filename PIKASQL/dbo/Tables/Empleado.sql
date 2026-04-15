CREATE TABLE [dbo].[Empleado] (
    [IdEmpleado]           [dbo].[tGUID]       NOT NULL,
    [IdUnico]              [dbo].[tGUID]       NOT NULL,
    [Nombre]               [dbo].[tTextoCorto] NOT NULL,
    [Apellidos]            [dbo].[tTextoLargo] NOT NULL,
    [Genero]               [dbo].[tEnum]       NOT NULL,
    [FechaNamiento]        DATETIME            NOT NULL,
    [Contrasena]           [dbo].[tTextoCorto] NOT NULL,
    [DeSistema]            BIT                 NOT NULL,
    [Estado]               [dbo].[tEnum]       NOT NULL,
    [Email]                VARCHAR (250)       NOT NULL,
    [AdministradorSistema] BIT                 NOT NULL,
    CONSTRAINT [PK_Empleado] PRIMARY KEY CLUSTERED ([IdEmpleado] ASC),
    CONSTRAINT [TUC_Empleado_IdUnico] UNIQUE NONCLUSTERED ([IdUnico] ASC)
);

