CREATE TABLE [dbo].[DespachoDocumento] (
    [DespachoDocID]     INT          IDENTITY (1, 1) NOT NULL,
    [FechaDespacho]     DATETIME     NOT NULL,
    [TipoDespacho]      VARCHAR (30) NOT NULL,
    [Urgente]           BIT          NULL,
    [ConfirmacionEnvio] BIT          NULL,
    [DocumentoID]       INT          NOT NULL,
    CONSTRAINT [PKDespachoDocumento] PRIMARY KEY CLUSTERED ([DespachoDocID] ASC),
    CONSTRAINT [FKDespachoDocumentoDocumento] FOREIGN KEY ([DocumentoID]) REFERENCES [dbo].[Documento] ([DocumentoID])
);

