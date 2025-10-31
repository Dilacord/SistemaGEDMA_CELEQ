CREATE TABLE [dbo].[CodigoDobleFactor] (
    [CodDobleFactID] INT           IDENTITY (1, 1) NOT NULL,
    [UsuarioID]      INT           NOT NULL,
    [CodigoHash]     VARCHAR (255) NOT NULL,
    [FechaEnvio]     DATETIME      NOT NULL,
    [FechaUso]       DATETIME      NULL,
    [Usado]          BIT           NOT NULL,
    CONSTRAINT [PKCodigoDobleFactor] PRIMARY KEY CLUSTERED ([CodDobleFactID] ASC),
    CONSTRAINT [FKCodigoDobleFactorUsuario] FOREIGN KEY ([UsuarioID]) REFERENCES [dbo].[Usuario] ([UsuarioID])
);

