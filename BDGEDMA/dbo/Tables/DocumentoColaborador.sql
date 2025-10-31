CREATE TABLE [dbo].[DocumentoColaborador] (
    [DocColabID]    INT IDENTITY (1, 1) NOT NULL,
    [UsuarioID]     INT NOT NULL,
    [DocumentoID]   INT NOT NULL,
    [PuedeComentar] BIT NULL,
    [PuedeEditar]   BIT NULL,
    CONSTRAINT [PKDocumentoColaborador] PRIMARY KEY CLUSTERED ([DocColabID] ASC),
    CONSTRAINT [FKDocumentoColaboradorDocumento] FOREIGN KEY ([DocumentoID]) REFERENCES [dbo].[Documento] ([DocumentoID]),
    CONSTRAINT [FKDocumentoColaboradorUsuario] FOREIGN KEY ([UsuarioID]) REFERENCES [dbo].[Usuario] ([UsuarioID])
);

