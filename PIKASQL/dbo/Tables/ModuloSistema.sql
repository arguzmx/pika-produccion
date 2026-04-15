CREATE TABLE [dbo].[ModuloSistema] (
    [IdModuloSistema]      [dbo].[tGUID]       NOT NULL,
    [NombreModulo]         [dbo].[tTextoCorto] NOT NULL,
    [DeSistema]            BIT                 NOT NULL,
    [GeneraMenu]           BIT                 NOT NULL,
    [Area]                 [dbo].[tTextoCorto] NOT NULL,
    [Controlador]          [dbo].[tTextoCorto] NOT NULL,
    [Accion]               [dbo].[tTextoCorto] NOT NULL,
    [Icono]                [dbo].[tTextoCorto] NOT NULL,
    [Indice]               INT                 NOT NULL,
    [Activo]               BIT                 NOT NULL,
    [IdModuloSistemaPadre] VARCHAR (50)        NULL,
    CONSTRAINT [PK_ModuloSistema] PRIMARY KEY CLUSTERED ([IdModuloSistema] ASC),
    CONSTRAINT [ModuloSistema_ModuloSistema] FOREIGN KEY ([IdModuloSistemaPadre]) REFERENCES [dbo].[ModuloSistema] ([IdModuloSistema])
);

