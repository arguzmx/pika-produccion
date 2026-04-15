CREATE TABLE [dbo].[DiaHorarioLaboral] (
    [IdDiaHorarioLaboral]   [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [Dia]                   [dbo].[tEnum]       NOT NULL,
    [HoraInicio]            DATETIME            NOT NULL,
    [HoraFinal]             DATETIME            NOT NULL,
    [Transdia]              BIT                 NOT NULL,
    [IdHorarioLaboral]      INT                 NULL,
    [IdTurnoHorarioLaboral] INT                 NULL,
    CONSTRAINT [PK_DiaHorarioLaboral] PRIMARY KEY CLUSTERED ([IdDiaHorarioLaboral] ASC),
    CONSTRAINT [HorarioLaboral_DiaHorarioLaboral] FOREIGN KEY ([IdHorarioLaboral]) REFERENCES [dbo].[HorarioLaboral] ([IdHorarioLaboral]),
    CONSTRAINT [TurnoHorarioLaboral_DiaHorarioLaboral] FOREIGN KEY ([IdTurnoHorarioLaboral]) REFERENCES [dbo].[TurnoHorarioLaboral] ([IdTurnoHorarioLaboral])
);

