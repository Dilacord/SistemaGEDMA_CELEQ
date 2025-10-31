CREATE TABLE [dbo].[HistorialTiquete] (
    [HistorialTiqueteID] INT           IDENTITY (1, 1) NOT NULL,
    [TiqueteID]          INT           NOT NULL,
    [EstTiqueteID]       INT           NOT NULL,
    [Comentario]         VARCHAR (100) NULL,
    [FechaCambio]        DATETIME      NOT NULL,
    [HoraCambio]         DATETIME      NOT NULL,
    [ResponsableID]      INT           NOT NULL,
    CONSTRAINT [PKHistorialTiquete] PRIMARY KEY CLUSTERED ([HistorialTiqueteID] ASC),
    CONSTRAINT [FKHistorialTiqueteEstadoTiquete] FOREIGN KEY ([EstTiqueteID]) REFERENCES [dbo].[EstadoTiquete] ([EstTiqueteID]),
    CONSTRAINT [FKHistorialTiqueteTiquete] FOREIGN KEY ([TiqueteID]) REFERENCES [dbo].[Tiquete] ([TiqueteID]),
    CONSTRAINT [FKHistorialTiqueteUsuaario] FOREIGN KEY ([ResponsableID]) REFERENCES [dbo].[Usuario] ([UsuarioID])
);

