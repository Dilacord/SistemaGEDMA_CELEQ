CREATE TABLE [dbo].[EncuestaSatisfactoria] (
    [EncuestaID]    INT           IDENTITY (1, 1) NOT NULL,
    [TiqueteID]     INT           NOT NULL,
    [Puntuacion]    INT           NOT NULL,
    [Comentario]    VARCHAR (100) NULL,
    [FechaRepuesta] DATETIME      NOT NULL,
    CONSTRAINT [PKEncuestaSatisfactoria] PRIMARY KEY CLUSTERED ([EncuestaID] ASC),
    CONSTRAINT [FKEncuestaSatisfactoriaTiquete] FOREIGN KEY ([TiqueteID]) REFERENCES [dbo].[Tiquete] ([TiqueteID])
);

