CREATE TABLE [dbo].[Notificacion] (
    [NotificacionID]        INT           IDENTITY (1, 1) NOT NULL,
    [FechaEnvio]            DATETIME      NOT NULL,
    [Mensaje]               VARCHAR (100) NULL,
    [TiqueteID]             INT           NOT NULL,
    [UsuarioDestinatarioID] INT           NOT NULL,
    CONSTRAINT [PKNotificacion] PRIMARY KEY CLUSTERED ([NotificacionID] ASC),
    CONSTRAINT [FKNotificacionTiquete] FOREIGN KEY ([TiqueteID]) REFERENCES [dbo].[Tiquete] ([TiqueteID]),
    CONSTRAINT [FKNotificacionUsuario] FOREIGN KEY ([UsuarioDestinatarioID]) REFERENCES [dbo].[Usuario] ([UsuarioID])
);

