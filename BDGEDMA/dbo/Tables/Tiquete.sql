CREATE TABLE [dbo].[Tiquete] (
    [TiqueteID]           INT           IDENTITY (1, 1) NOT NULL,
    [Tipo]                VARCHAR (100) NOT NULL,
    [NumSeguimiento]      INT           NOT NULL,
    [Descripcion]         VARCHAR (100) NULL,
    [FechaCreacion]       DATETIME      NOT NULL,
    [FechaCierre]         DATETIME      NOT NULL,
    [EstTiqueteID]        INT           NOT NULL,
    [PrioridadID]         INT           NOT NULL,
    [UsuarioID]           INT           NOT NULL,
    [CatTiqueteID]        INT           NOT NULL,
    [TipoSoliID]          INT           NOT NULL,
    [FechaEstiResolucion] DATETIME      NOT NULL,
    CONSTRAINT [PKTiquete] PRIMARY KEY CLUSTERED ([TiqueteID] ASC),
    CONSTRAINT [FKTiqueteCategoria] FOREIGN KEY ([CatTiqueteID]) REFERENCES [dbo].[CategoriaTiquete] ([CatTiqueteID]),
    CONSTRAINT [FKTiqueteEstadoTiquete] FOREIGN KEY ([EstTiqueteID]) REFERENCES [dbo].[EstadoTiquete] ([EstTiqueteID]),
    CONSTRAINT [FKTiquetePrioridad] FOREIGN KEY ([PrioridadID]) REFERENCES [dbo].[Prioridad] ([PrioridadID]),
    CONSTRAINT [FKTiqueteTipoSolicitud] FOREIGN KEY ([TipoSoliID]) REFERENCES [dbo].[TipoSolicitud] ([TipoSoliID]),
    CONSTRAINT [FKTiqueteUsuario] FOREIGN KEY ([UsuarioID]) REFERENCES [dbo].[Usuario] ([UsuarioID])
);

