CREATE TABLE [dbo].[Unidad] (
    [UnidadID]  INT          IDENTITY (1, 1) NOT NULL,
    [NomUnidad] VARCHAR (30) NOT NULL,
    CONSTRAINT [PKUnidad] PRIMARY KEY CLUSTERED ([UnidadID] ASC)
);

