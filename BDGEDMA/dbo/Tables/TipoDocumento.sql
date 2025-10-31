CREATE TABLE [dbo].[TipoDocumento] (
    [TipoDocID]   INT           IDENTITY (1, 1) NOT NULL,
    [NomTipo]     VARCHAR (30)  NOT NULL,
    [Activo]      BIT           NOT NULL,
    [DescTipoDoc] VARCHAR (100) NULL,
    CONSTRAINT [PKTipoDocumento] PRIMARY KEY CLUSTERED ([TipoDocID] ASC)
);

