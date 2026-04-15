CREATE TABLE [dbo].[ColaProcesamientoAgente] (
    [IdColaProcesamientoAgente] INT           IDENTITY (1, 1) NOT NULL,
    [IdCaja]                    INT           NOT NULL,
    [IdAgente]                  VARCHAR (100) NOT NULL,
    [Estado]                    [dbo].[tEnum] NOT NULL,
    CONSTRAINT [PK_ColaProcesamientoAgente] PRIMARY KEY CLUSTERED ([IdColaProcesamientoAgente] ASC),
    CONSTRAINT [Caja_ColaProcesamientoAgente] FOREIGN KEY ([IdCaja]) REFERENCES [dbo].[Caja] ([IdCaja])
);

