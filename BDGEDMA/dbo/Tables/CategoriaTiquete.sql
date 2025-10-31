CREATE TABLE [dbo].[CategoriaTiquete] (
    [CatTiqueteID]  INT           IDENTITY (1, 1) NOT NULL,
    [NomCategoria]  VARCHAR (50)  NOT NULL,
    [DescCategoria] VARCHAR (100) NOT NULL,
    [FechaCreacion] DATETIME      NOT NULL,
    CONSTRAINT [PKCategoria] PRIMARY KEY CLUSTERED ([CatTiqueteID] ASC)
);

