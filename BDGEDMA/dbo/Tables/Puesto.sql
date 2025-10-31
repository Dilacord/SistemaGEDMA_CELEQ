CREATE TABLE [dbo].[Puesto] (
    [PuestoID]    INT           IDENTITY (1, 1) NOT NULL,
    [NomPuesto]   VARCHAR (100) NOT NULL,
    [DescrPuesto] VARCHAR (200) NULL,
    CONSTRAINT [PKPuesto] PRIMARY KEY CLUSTERED ([PuestoID] ASC)
);

