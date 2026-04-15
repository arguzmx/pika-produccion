CREATE TABLE [dbo].[ResultadoMuestreo] (
    [ResultadoMuestreoId] [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [Total]               INT                 NOT NULL,
    [Errores]             INT                 NOT NULL,
    [IdHistorialProceso]  INT                 NOT NULL,
    [Estado]              [dbo].[tEnum]       NOT NULL,
    CONSTRAINT [PK_ResultadoMuestreo] PRIMARY KEY CLUSTERED ([ResultadoMuestreoId] ASC),
    CONSTRAINT [HistorialProceso_ResultadoMuestreo] FOREIGN KEY ([IdHistorialProceso]) REFERENCES [dbo].[HistorialProceso] ([IdHistorialProceso])
);

