CREATE TABLE [dbo].[Prioridad] (
    [PrioridadID]         INT          IDENTITY (1, 1) NOT NULL,
    [NomPrioridad]        VARCHAR (10) NOT NULL,
    [TiempoAtencionHoras] INT          NOT NULL,
    CONSTRAINT [PKPrioridad] PRIMARY KEY CLUSTERED ([PrioridadID] ASC)
);

