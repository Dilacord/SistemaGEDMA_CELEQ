CREATE TABLE [dbo].[EstadoDocumento] (
    [EstadoDocID] INT           IDENTITY (1, 1) NOT NULL,
    [NomEstado]   VARCHAR (30)  NOT NULL,
    [DescEstado]  VARCHAR (100) NOT NULL,
    [EsFinal]     BIT           NULL,
    CONSTRAINT [PKEstadoDocumento] PRIMARY KEY CLUSTERED ([EstadoDocID] ASC)
);

