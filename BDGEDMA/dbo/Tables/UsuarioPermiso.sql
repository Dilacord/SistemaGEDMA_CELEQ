CREATE TABLE [dbo].[UsuarioPermiso] (
    [UsuarioPermisoID] INT IDENTITY (1, 1) NOT NULL,
    [UsuarioID]        INT NOT NULL,
    [PermisoID]        INT NOT NULL,
    CONSTRAINT [PKUsuarioPermiso] PRIMARY KEY CLUSTERED ([UsuarioID] ASC, [PermisoID] ASC),
    CONSTRAINT [FKUsuarioPermisoPermiso] FOREIGN KEY ([PermisoID]) REFERENCES [dbo].[Permiso] ([PermisoID]),
    CONSTRAINT [FKUsuarioPermisoUsuario] FOREIGN KEY ([UsuarioID]) REFERENCES [dbo].[Usuario] ([UsuarioID])
);

