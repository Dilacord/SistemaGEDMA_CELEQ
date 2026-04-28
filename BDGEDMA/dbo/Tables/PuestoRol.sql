CREATE TABLE [dbo].[PuestoRol] (
    [PuestoRolID] INT IDENTITY (1, 1) NOT NULL,
    [PuestoID]    INT NOT NULL,
    [RolID]       INT NOT NULL,
    CONSTRAINT [PKPuestoRolID] PRIMARY KEY CLUSTERED ([PuestoRolID] ASC),
    CONSTRAINT [FKPuesto] FOREIGN KEY ([PuestoID]) REFERENCES [dbo].[Puesto] ([PuestoID]),
    CONSTRAINT [FKRol] FOREIGN KEY ([RolID]) REFERENCES [dbo].[Rol] ([RolID])
);

