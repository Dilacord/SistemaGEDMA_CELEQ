CREATE TABLE [dbo].[EstadoTiquete] (
    [EstTiqueteID] INT           IDENTITY (1, 1) NOT NULL,
    [NomEstado]    VARCHAR (50)  NOT NULL,
    [DescEstado]   VARCHAR (100) NOT NULL,
    CONSTRAINT [PKEstadoTiquete] PRIMARY KEY CLUSTERED ([EstTiqueteID] ASC)
);

