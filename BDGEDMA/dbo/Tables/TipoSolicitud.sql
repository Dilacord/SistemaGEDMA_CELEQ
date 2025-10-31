CREATE TABLE [dbo].[TipoSolicitud] (
    [TipoSoliID]   INT           IDENTITY (1, 1) NOT NULL,
    [NomTipoSoli]  VARCHAR (50)  NOT NULL,
    [DescSoli]     VARCHAR (100) NOT NULL,
    [CatTiqueteID] INT           NOT NULL,
    CONSTRAINT [PKTipoSolicitud] PRIMARY KEY CLUSTERED ([TipoSoliID] ASC),
    CONSTRAINT [FKCategoriaTiquete] FOREIGN KEY ([CatTiqueteID]) REFERENCES [dbo].[CategoriaTiquete] ([CatTiqueteID])
);

