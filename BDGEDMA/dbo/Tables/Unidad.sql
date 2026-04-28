CREATE TABLE [dbo].[Unidad] (
    [UnidadID]  INT           IDENTITY (1, 1) NOT NULL,
    [NomUnidad] VARCHAR (150) NULL,
    CONSTRAINT [PKUnidad] PRIMARY KEY CLUSTERED ([UnidadID] ASC)
);

