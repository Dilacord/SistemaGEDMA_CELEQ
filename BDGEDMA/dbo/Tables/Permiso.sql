CREATE TABLE [dbo].[Permiso] (
    [PermisoID]   INT           IDENTITY (1, 1) NOT NULL,
    [NomPermiso]  VARCHAR (50)  NOT NULL,
    [DescPermiso] VARCHAR (150) NOT NULL,
    CONSTRAINT [PKPermiso] PRIMARY KEY CLUSTERED ([PermisoID] ASC)
);

