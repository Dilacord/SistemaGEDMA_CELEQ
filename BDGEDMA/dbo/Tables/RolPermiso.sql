CREATE TABLE [dbo].[RolPermiso] (
    [RolPermisoID] INT IDENTITY (1, 1) NOT NULL,
    [RolID]        INT NOT NULL,
    [PermisoID]    INT NOT NULL,
    CONSTRAINT [PKRolPermiso] PRIMARY KEY CLUSTERED ([RolPermisoID] ASC),
    CONSTRAINT [FKRolPermisoPermiso] FOREIGN KEY ([PermisoID]) REFERENCES [dbo].[Permiso] ([PermisoID]),
    CONSTRAINT [FKRolPermisoRol] FOREIGN KEY ([RolID]) REFERENCES [dbo].[Rol] ([RolID])
);

