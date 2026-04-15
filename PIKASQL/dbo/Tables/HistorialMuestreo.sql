CREATE TABLE [dbo].[HistorialMuestreo] (
    [IdHistorialMuestreo]    [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdHistorialProceso]     INT                 NOT NULL,
    [IdObjetoAsociado]       INT                 NOT NULL,
    [TipoObjetoAplicable]    INT                 NOT NULL,
    [PorcentajeCumplimiento] INT                 NOT NULL,
    [EstadoEvaluacion]       [dbo].[tEnum]       NOT NULL,
    [Defectos]               VARCHAR (MAX)       NOT NULL,
    [FechaRevision]          DATETIME            NOT NULL,
    [IdEmpleado]             VARCHAR (50)        NULL,
    CONSTRAINT [PK_HistorialMuestreo] PRIMARY KEY CLUSTERED ([IdHistorialMuestreo] ASC),
    CONSTRAINT [Empleado_HistorialMuestreo] FOREIGN KEY ([IdEmpleado]) REFERENCES [dbo].[Empleado] ([IdEmpleado]),
    CONSTRAINT [HistorialProceso_HistorialMuestreo] FOREIGN KEY ([IdHistorialProceso]) REFERENCES [dbo].[HistorialProceso] ([IdHistorialProceso])
);


GO
CREATE NONCLUSTERED INDEX [IDX_HistorialMuestreo_HistorialProceso]
    ON [dbo].[HistorialMuestreo]([IdHistorialProceso] ASC);

