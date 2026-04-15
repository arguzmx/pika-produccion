CREATE TABLE [dbo].[EventoAsistencia] (
    [IdEventoAsistencia]       [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdEmpleado]               VARCHAR (50)        NOT NULL,
    [IdSitioLaboral]           VARCHAR (50)        NOT NULL,
    [IdProyecto]               VARCHAR (50)        NOT NULL,
    [Fecha]                    DATETIME            CONSTRAINT [DEF_EventoAsistencia_Fecha] DEFAULT (getdate()) NOT NULL,
    [Tipo]                     [dbo].[tEnum]       NOT NULL,
    [Retardo]                  BIT                 NOT NULL,
    [IndiceDia]                INT                 NOT NULL,
    [Justificado]              BIT                 NOT NULL,
    [IdJustificanteAsistencia] INT                 NULL,
    CONSTRAINT [PK_EventoAsistencia] PRIMARY KEY CLUSTERED ([IdEventoAsistencia] ASC),
    CONSTRAINT [Empleado_EventoAsistencia] FOREIGN KEY ([IdEmpleado]) REFERENCES [dbo].[Empleado] ([IdEmpleado]),
    CONSTRAINT [JustificanteAsistencia_EventoAsistencia] FOREIGN KEY ([IdJustificanteAsistencia]) REFERENCES [dbo].[JustificanteAsistencia] ([IdJustificanteAsistencia]),
    CONSTRAINT [Proyecto_EventoAsistencia] FOREIGN KEY ([IdProyecto]) REFERENCES [dbo].[Proyecto] ([IdProyecto]),
    CONSTRAINT [SitioLaboral_EventoAsistencia] FOREIGN KEY ([IdSitioLaboral]) REFERENCES [dbo].[SitioLaboral] ([IdSitioLaboral])
);


GO
CREATE NONCLUSTERED INDEX [IDX_EventoAsistencia_Empleado]
    ON [dbo].[EventoAsistencia]([IdEmpleado] ASC);

