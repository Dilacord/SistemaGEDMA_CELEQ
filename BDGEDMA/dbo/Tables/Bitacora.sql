CREATE TABLE [dbo].[Bitacora] (
    [BitacoraID]  INT           IDENTITY (1, 1) NOT NULL,
    [UsuarioID]   INT           NOT NULL,
    [Modulo]      VARCHAR (30)  NOT NULL,
    [TipoAccion]  VARCHAR (50)  NOT NULL,
    [Descripcion] VARCHAR (100) NOT NULL,
    [FechaHora]   DATETIME      NOT NULL,
    CONSTRAINT [PKBitacora] PRIMARY KEY CLUSTERED ([BitacoraID] ASC)
);

