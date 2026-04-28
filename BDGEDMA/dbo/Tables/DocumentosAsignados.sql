CREATE TABLE [dbo].[DocumentosAsignados] (
    [DocAsignadosID]       INT      IDENTITY (1, 1) NOT NULL,
    [UsuarioAsignadoID]    INT      NOT NULL,
    [UsuarioPropietarioID] INT      NOT NULL,
    [DocumentoID]          INT      NOT NULL,
    [PermisoDocID]         INT      NOT NULL,
    [FechaAsignacion]      DATETIME NOT NULL,
    CONSTRAINT [PKDocumentosAsignados] PRIMARY KEY CLUSTERED ([DocAsignadosID] ASC),
    CONSTRAINT [FKDocumentoAsignado] FOREIGN KEY ([DocumentoID]) REFERENCES [dbo].[Documento] ([DocumentoID]),
    CONSTRAINT [FKPermisoDocumento] FOREIGN KEY ([PermisoDocID]) REFERENCES [dbo].[PermisoDocumento] ([PermisoDocID]),
    CONSTRAINT [FKUsuarioAsignado] FOREIGN KEY ([UsuarioAsignadoID]) REFERENCES [dbo].[Usuario] ([UsuarioID]),
    CONSTRAINT [FKUsuarioPropietario] FOREIGN KEY ([UsuarioPropietarioID]) REFERENCES [dbo].[Usuario] ([UsuarioID])
);

