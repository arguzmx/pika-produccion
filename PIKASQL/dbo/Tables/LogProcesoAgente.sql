CREATE TABLE [dbo].[LogProcesoAgente] (
    [IdLogProcesoAgente] INT           IDENTITY (1, 1) NOT NULL,
    [IdCaja]             INT           NOT NULL,
    [IdAgente]           VARCHAR (100) NOT NULL,
    [Fecha]              DATETIME      NOT NULL,
    [Bitacora]           VARCHAR (MAX) NOT NULL,
    CONSTRAINT [PK_LogProcesoAgente] PRIMARY KEY CLUSTERED ([IdLogProcesoAgente] ASC),
    CONSTRAINT [Caja_LogProcesoAgente] FOREIGN KEY ([IdCaja]) REFERENCES [dbo].[Caja] ([IdCaja])
);

