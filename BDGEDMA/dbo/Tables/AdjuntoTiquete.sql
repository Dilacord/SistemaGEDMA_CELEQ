CREATE TABLE [dbo].[AdjuntoTiquete] (
    [AdjuntoID]      INT           IDENTITY (1, 1) NOT NULL,
    [NomAdjunto]     VARCHAR (100) NOT NULL,
    [TipoAdjunto]    VARCHAR (100) NOT NULL,
    [TamanioAdjunto] INT           NULL,
    [RutaAdjunto]    VARCHAR (100) NOT NULL,
    [TiqueteID]      INT           NOT NULL,
    CONSTRAINT [PKAdjuntoTiquete] PRIMARY KEY CLUSTERED ([AdjuntoID] ASC),
    CONSTRAINT [FKAdjuntoTiqueteTiquete] FOREIGN KEY ([TiqueteID]) REFERENCES [dbo].[Tiquete] ([TiqueteID])
);

