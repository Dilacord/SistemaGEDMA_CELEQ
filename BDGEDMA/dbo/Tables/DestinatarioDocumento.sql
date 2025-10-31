CREATE TABLE [dbo].[DestinatarioDocumento] (
    [DestinatarioDocID] INT IDENTITY (1, 1) NOT NULL,
    [DespachoDocID]     INT NOT NULL,
    [UsuarioID]         INT NOT NULL,
    [DocumentoID]       INT NOT NULL,
    CONSTRAINT [PKDestinatarioDocumento] PRIMARY KEY CLUSTERED ([DestinatarioDocID] ASC),
    CONSTRAINT [FKDestDocDespachoDocumento] FOREIGN KEY ([DespachoDocID]) REFERENCES [dbo].[DespachoDocumento] ([DespachoDocID]),
    CONSTRAINT [FKDestDocDocumento] FOREIGN KEY ([DocumentoID]) REFERENCES [dbo].[Documento] ([DocumentoID])
);

