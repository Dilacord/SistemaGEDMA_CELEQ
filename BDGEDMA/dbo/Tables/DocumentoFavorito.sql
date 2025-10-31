CREATE TABLE [dbo].[DocumentoFavorito] (
    [DocFavoritoID] INT IDENTITY (1, 1) NOT NULL,
    [UsuarioID]     INT NOT NULL,
    [DocumentoID]   INT NOT NULL,
    [MarcadoFav]    BIT NULL,
    CONSTRAINT [PKDocumentoFavorito] PRIMARY KEY CLUSTERED ([DocFavoritoID] ASC),
    CONSTRAINT [FKDocumentoFavoritoDocumento] FOREIGN KEY ([DocumentoID]) REFERENCES [dbo].[Documento] ([DocumentoID]),
    CONSTRAINT [FKDocumentoFavoritoUsuario] FOREIGN KEY ([UsuarioID]) REFERENCES [dbo].[Usuario] ([UsuarioID])
);

