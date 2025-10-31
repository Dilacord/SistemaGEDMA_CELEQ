CREATE TABLE [dbo].[Documento] (
    [DocumentoID]       INT             IDENTITY (1, 1) NOT NULL,
    [TituloDoc]         VARCHAR (100)   NULL,
    [EstadoDocID]       INT             NOT NULL,
    [FormatoDoc]        VARCHAR (30)    NOT NULL,
    [FechaCreacion]     DATETIME        NOT NULL,
    [UsuarioAutorID]    INT             NOT NULL,
    [FechaModificacion] DATETIME        NULL,
    [Urgente]           BIT             NULL,
    [TipoDocID]         INT             NOT NULL,
    [FechaEliminacion]  DATETIME        NULL,
    [FechaAprobacion]   DATETIME        NULL,
    [CuerpoDoc]         VARCHAR (100)   NOT NULL,
    [MotivoEliminacion] VARCHAR (5000)  NULL,
    [MotivoRechazo]     VARCHAR (5000)  NULL,
    [Editable]          BIT             NULL,
    [Eliminado]         BIT             NULL,
    [Archivo]           VARBINARY (MAX) NULL,
    CONSTRAINT [PKDocumento] PRIMARY KEY CLUSTERED ([DocumentoID] ASC),
    CONSTRAINT [FKEstadoDoc] FOREIGN KEY ([EstadoDocID]) REFERENCES [dbo].[EstadoDocumento] ([EstadoDocID]),
    CONSTRAINT [FKTipoDocumento] FOREIGN KEY ([TipoDocID]) REFERENCES [dbo].[TipoDocumento] ([TipoDocID]),
    CONSTRAINT [FKUsuarioAutor] FOREIGN KEY ([UsuarioAutorID]) REFERENCES [dbo].[Usuario] ([UsuarioID])
);

