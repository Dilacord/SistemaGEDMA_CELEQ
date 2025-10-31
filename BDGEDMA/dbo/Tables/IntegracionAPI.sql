CREATE TABLE [dbo].[IntegracionAPI] (
    [IntegracionID]       INT           IDENTITY (1, 1) NOT NULL,
    [UsuarioID]           INT           NOT NULL,
    [TipoAPI]             VARCHAR (50)  NOT NULL,
    [CedulaConsultada]    VARCHAR (20)  NOT NULL,
    [Nombre]              VARCHAR (200) NULL,
    [Correo]              VARCHAR (100) NOT NULL,
    [Telefono]            VARCHAR (20)  NULL,
    [Direccion]           VARCHAR (100) NULL,
    [RespuestaAPI]        VARCHAR (MAX) NULL,
    [FechaHoraConsultada] DATETIME      NOT NULL,
    [TipoPersona]         VARCHAR (30)  NULL,
    CONSTRAINT [PKIntegracioAPI] PRIMARY KEY CLUSTERED ([IntegracionID] ASC),
    CONSTRAINT [FKIntegracionAPIUsuario] FOREIGN KEY ([UsuarioID]) REFERENCES [dbo].[Usuario] ([UsuarioID])
);

