CREATE TABLE [dbo].[PermisoDocumento] (
    [PermisoDocID]     INT          IDENTITY (1, 1) NOT NULL,
    [NombrePermisoDoc] VARCHAR (30) NOT NULL,
    CONSTRAINT [PKPermisoDocumento] PRIMARY KEY CLUSTERED ([PermisoDocID] ASC)
);

