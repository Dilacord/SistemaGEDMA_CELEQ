CREATE TABLE [dbo].[Usuario] (
    [UsuarioID]          INT            IDENTITY (1, 1) NOT NULL,
    [NomCompleto]        VARCHAR (100)  NOT NULL,
    [Cedula]             VARCHAR (20)   NULL,
    [Correo]             VARCHAR (100)  NOT NULL,
    [Telefono]           INT            NULL,
    [Direccion]          VARCHAR (100)  NULL,
    [RolID]              INT            NOT NULL,
    [PuestoID]           INT            NOT NULL,
    [EstadoUsuario]      VARCHAR (100)  NOT NULL,
    [DobleFactorActivo]  BIT            NULL,
    [UltimoDobleFactor]  DATETIME       NOT NULL,
    [ContraseniaHash]    VARCHAR (8000) NOT NULL,
    [RequiereCamContra]  BIT            NULL,
    [FechaUltiCamContra] DATETIME       NOT NULL,
    [TipoEntidad]        VARCHAR (100)  NOT NULL,
    [TipoUsuario]        VARCHAR (100)  NOT NULL,
    [CorreoMostrar]      VARCHAR (100)  NOT NULL,
    CONSTRAINT [PKUsuario] PRIMARY KEY CLUSTERED ([UsuarioID] ASC),
    CONSTRAINT [FKUsuarioPuesto] FOREIGN KEY ([PuestoID]) REFERENCES [dbo].[Puesto] ([PuestoID]),
    CONSTRAINT [FKUsuarioRol] FOREIGN KEY ([RolID]) REFERENCES [dbo].[Rol] ([RolID]),
    UNIQUE NONCLUSTERED ([Correo] ASC)
);

