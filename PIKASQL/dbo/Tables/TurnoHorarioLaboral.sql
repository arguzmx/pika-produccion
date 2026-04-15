CREATE TABLE [dbo].[TurnoHorarioLaboral] (
    [IdTurnoHorarioLaboral] [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [Nombre]                VARCHAR (40)        NOT NULL,
    [IdHorarioLaboral]      INT                 NOT NULL,
    CONSTRAINT [PK_TurnoHorarioLaboral] PRIMARY KEY CLUSTERED ([IdTurnoHorarioLaboral] ASC),
    CONSTRAINT [HorarioLaboral_TurnoHorarioLaboral] FOREIGN KEY ([IdHorarioLaboral]) REFERENCES [dbo].[HorarioLaboral] ([IdHorarioLaboral])
);

