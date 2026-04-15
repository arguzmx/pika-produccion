CREATE TABLE [dbo].[RolSupervisado] (
    [IdRolSupervisado] [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdRolPadre]       VARCHAR (50)        NOT NULL,
    [IdRolHijo]        VARCHAR (50)        NOT NULL,
    CONSTRAINT [PK_RolSupervisado] PRIMARY KEY CLUSTERED ([IdRolSupervisado] ASC),
    CONSTRAINT [Rol_RolSupervisado_Hijo] FOREIGN KEY ([IdRolHijo]) REFERENCES [dbo].[Rol] ([IdRol]),
    CONSTRAINT [Rol_RolSupervisado_Padre] FOREIGN KEY ([IdRolPadre]) REFERENCES [dbo].[Rol] ([IdRol])
);


GO
CREATE NONCLUSTERED INDEX [IDX_RolSupervisado_RolPadre]
    ON [dbo].[RolSupervisado]([IdRolPadre] ASC);

