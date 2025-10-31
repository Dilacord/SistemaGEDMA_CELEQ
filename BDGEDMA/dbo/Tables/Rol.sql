CREATE TABLE [dbo].[Rol] (
    [RolID]     INT           IDENTITY (1, 1) NOT NULL,
    [NombreRol] VARCHAR (30)  NOT NULL,
    [DescRol]   VARCHAR (100) NOT NULL,
    [UnidadID]  INT           NOT NULL,
    CONSTRAINT [PKRol] PRIMARY KEY CLUSTERED ([RolID] ASC),
    CONSTRAINT [FKRolUnidad] FOREIGN KEY ([UnidadID]) REFERENCES [dbo].[Unidad] ([UnidadID])
);

