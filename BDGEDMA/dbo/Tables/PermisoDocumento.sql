CREATE TABLE [dbo].[PermisoDocumento] (
    [PermisoDocID]    INT      IDENTITY (1, 1) NOT NULL,
    [UsuarioID]       INT      NOT NULL,
    [DocumentoID]     INT      NOT NULL,
    [PermisoID]       INT      NOT NULL,
    [FechaAsignacion] DATETIME NOT NULL,
    [AsignadoPor]     INT      NOT NULL,
    CONSTRAINT [PKPermisoDocumento] PRIMARY KEY CLUSTERED ([PermisoDocID] ASC),
    CONSTRAINT [FKPermisoDocumentoAsignadoPor] FOREIGN KEY ([AsignadoPor]) REFERENCES [dbo].[Usuario] ([UsuarioID]),
    CONSTRAINT [FKPermisoDocumentoDocumento] FOREIGN KEY ([DocumentoID]) REFERENCES [dbo].[Documento] ([DocumentoID]),
    CONSTRAINT [FKPermisoDocumentoPermiso] FOREIGN KEY ([PermisoID]) REFERENCES [dbo].[Permiso] ([PermisoID]),
    CONSTRAINT [FKPermisoDocumentoUsuario] FOREIGN KEY ([UsuarioID]) REFERENCES [dbo].[Usuario] ([UsuarioID])
);

