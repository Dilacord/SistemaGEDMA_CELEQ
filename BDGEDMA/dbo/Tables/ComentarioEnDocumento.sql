CREATE TABLE [dbo].[ComentarioEnDocumento] (
    [ComentarioID] INT           IDENTITY (1, 1) NOT NULL,
    [DocumentoID]  INT           NOT NULL,
    [UsuarioID]    INT           NOT NULL,
    [Comentario]   VARCHAR (100) NULL,
    CONSTRAINT [PKComentarioEnDocumento] PRIMARY KEY CLUSTERED ([ComentarioID] ASC),
    CONSTRAINT [FKDocumento] FOREIGN KEY ([DocumentoID]) REFERENCES [dbo].[Documento] ([DocumentoID]),
    CONSTRAINT [FKUsuario] FOREIGN KEY ([UsuarioID]) REFERENCES [dbo].[Usuario] ([UsuarioID])
);

