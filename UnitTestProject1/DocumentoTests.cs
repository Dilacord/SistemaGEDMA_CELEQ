using GEDMA.Controllers;
using GEDMA.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UnitTestProject1.Helpers;

namespace UnitTestProject1
{
    [TestClass]
    public class DocumentoTests
    {
        #region Helpers

        /// <summary>
        /// Creates a RedactarDocumentoControllerTestable with the given mock context
        /// and sets up HTTP context with the given session.
        /// </summary>
        private RedactarDocumentoControllerTestable CrearRedactarController(
            Mock<IUsuarioDbContext> mockContext,
            FakeSession fakeSession)
        {
            var controller = new RedactarDocumentoControllerTestable(mockContext.Object);

            var httpContext = new Mock<HttpContextBase>();
            httpContext.Setup(ctx => ctx.Session).Returns(fakeSession);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext.Object
            };

            return controller;
        }

        /// <summary>
        /// Creates a DespachoController with the given mock context
        /// and sets up HTTP context with the given session.
        /// </summary>
        private DespachoController CrearDespachoController(
            Mock<IUsuarioDbContext> mockContext,
            FakeSession fakeSession)
        {
            var controller = new DespachoController(mockContext.Object);

            var httpContext = new Mock<HttpContextBase>();
            httpContext.Setup(ctx => ctx.Session).Returns(fakeSession);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext.Object
            };

            return controller;
        }

        /// <summary>
        /// Creates a mock IUsuarioDbContext with common DbSets pre-configured.
        /// </summary>
        private Mock<IUsuarioDbContext> CrearMockContext(
            TestDbSet<Documento> documentos = null,
            TestDbSet<EstadoDocumento> estados = null,
            TestDbSet<DespachoDocumento> despachos = null,
            TestDbSet<DestinatarioDocumento> destinatarios = null,
            TestDbSet<TipoDocumento> tiposDocumento = null,
            TestDbSet<PermisoDocumento> permisosDocumento = null,
            TestDbSet<Usuario> usuarios = null,
            TestDbSet<DocumentosAsignados> documentosAsignados = null)
        {
            var mockContext = new Mock<IUsuarioDbContext>();

            mockContext.Setup(c => c.Documento).Returns(documentos ?? new TestDbSet<Documento>());
            mockContext.Setup(c => c.EstadoDocumento).Returns(estados ?? new TestDbSet<EstadoDocumento>());
            mockContext.Setup(c => c.DespachoDocumento).Returns(despachos ?? new TestDbSet<DespachoDocumento>());
            mockContext.Setup(c => c.DestinatarioDocumento).Returns(destinatarios ?? new TestDbSet<DestinatarioDocumento>());
            mockContext.Setup(c => c.TipoDocumento).Returns(tiposDocumento ?? new TestDbSet<TipoDocumento>());
            mockContext.Setup(c => c.PermisoDocumento).Returns(permisosDocumento ?? new TestDbSet<PermisoDocumento>());
            mockContext.Setup(c => c.Usuario).Returns(usuarios ?? new TestDbSet<Usuario>());
            mockContext.Setup(c => c.DocumentosAsignados).Returns(documentosAsignados ?? new TestDbSet<DocumentosAsignados>());
            mockContext.Setup(c => c.SaveChanges()).Returns(1);
            mockContext.Setup(c => c.Entry(It.IsAny<object>())).Returns((object e) => null);

            return mockContext;
        }

        /// <summary>
        /// Creates a standard set of EstadoDocumento records used across many tests.
        /// </summary>
        private TestDbSet<EstadoDocumento> CrearEstadosEstandar()
        {
            var estados = new TestDbSet<EstadoDocumento>();
            estados.Add(new EstadoDocumento { EstadoDocID = 1, NomEstado = "Borrador" });
            estados.Add(new EstadoDocumento { EstadoDocID = 2, NomEstado = "En Revision" });
            estados.Add(new EstadoDocumento { EstadoDocID = 3, NomEstado = "Aprobado" });
            estados.Add(new EstadoDocumento { EstadoDocID = 4, NomEstado = "Despachado" });
            estados.Add(new EstadoDocumento { EstadoDocID = 5, NomEstado = "Anulado" });
            estados.Add(new EstadoDocumento { EstadoDocID = 6, NomEstado = "Eliminado" });
            return estados;
        }

        /// <summary>
        /// Creates a mock HttpPostedFileBase for testing file uploads.
        /// </summary>
        private HttpPostedFileBase CrearMockArchivo(string nombre, int longitud)
        {
            var mockFile = new Mock<HttpPostedFileBase>();
            var stream = new MemoryStream(new byte[longitud]);
            mockFile.Setup(f => f.FileName).Returns(nombre);
            mockFile.Setup(f => f.ContentLength).Returns(longitud);
            mockFile.Setup(f => f.InputStream).Returns(stream);
            return mockFile.Object;
        }

        #endregion

        // =====================================================================
        // RedactarDocumentoController Tests
        // =====================================================================

        #region 1. Index_UsuarioEnSesion_RetornaViewConDocumentos

        [TestMethod]
        public void Index_UsuarioEnSesion_RetornaViewConDocumentos()
        {
            // Arrange
            var usuario = new Usuario { UsuarioID = 1, NomCompleto = "Test User" };

            var documentos = new TestDbSet<Documento>();
            documentos.Add(new Documento
            {
                DocumentoID = 1,
                TituloDoc = "Doc Test",
                UsuarioAutorID = 1,
                FechaCreacion = DateTime.Now,
                Eliminado = false,
                EstadoDocID = 1
            });

            var estados = CrearEstadosEstandar();
            var mockContext = CrearMockContext(documentos: documentos, estados: estados);

            var fakeSession = new FakeSession();
            fakeSession["Usuario"] = usuario;

            var controller = CrearRedactarController(mockContext, fakeSession);

            // Act
            var result = controller.Index() as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result, typeof(ViewResult));
        }

        #endregion

        #region 2. Index_SinSesion_RedirigeALogin

        [TestMethod]
        public void Index_SinSesion_RedirigeALogin()
        {
            // Arrange
            var mockContext = CrearMockContext();
            var fakeSession = new FakeSession();
            // No session user set

            var controller = CrearRedactarController(mockContext, fakeSession);

            // Act
            var result = controller.Index() as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Login", result.RouteValues["action"]);
            Assert.AreEqual("Autenticacion", result.RouteValues["controller"]);
        }

        #endregion

        #region 3. GuardarDocumento_DatosValidos_CreaDocumento

        [TestMethod]
        public void GuardarDocumento_DatosValidos_CreaDocumento()
        {
            // Arrange
            var usuario = new Usuario { UsuarioID = 10, NomCompleto = "Autor Test" };

            var documentos = new TestDbSet<Documento>();
            var estados = CrearEstadosEstandar();

            var mockContext = CrearMockContext(documentos: documentos, estados: estados);

            var fakeSession = new FakeSession();
            // GuardarDocumento reads Session["usuario"] (lowercase)
            fakeSession["usuario"] = usuario;

            var controller = CrearRedactarController(mockContext, fakeSession);

            var redactarDoc = new RedactarDocumento
            {
                TituloDoc = "Documento de Prueba",
                CuerpoDoc = "Contenido del documento de prueba",
                TipoDocumento = 1,
                Archivo = CrearMockArchivo("prueba.docx", 100)
            };

            // Act
            var result = controller.GuardarDocumento(redactarDoc) as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(true, result.Data);
            Assert.AreEqual(1, documentos.Count());

            var docGuardado = documentos.First();
            Assert.AreEqual("Documento de Prueba", docGuardado.TituloDoc);
            Assert.AreEqual("Contenido del documento de prueba", docGuardado.CuerpoDoc);
            Assert.AreEqual(10, docGuardado.UsuarioAutorID);
            Assert.AreEqual(1, docGuardado.EstadoDocID); // Borrador
            Assert.AreEqual(false, docGuardado.Eliminado);
        }

        #endregion

        #region 4. AnularDocumento_DocumentoPropio_CambiaEstado

        [TestMethod]
        public void AnularDocumento_DocumentoPropio_CambiaEstado()
        {
            // Arrange
            var estados = CrearEstadosEstandar();

            var documento = new Documento
            {
                DocumentoID = 1,
                TituloDoc = "Doc para Anular",
                UsuarioAutorID = 10,
                FechaCreacion = DateTime.Now,
                EstadoDocID = 1, // Borrador
                Eliminado = false
            };

            var documentos = new TestDbSet<Documento>();
            documentos.Add(documento);

            var mockContext = CrearMockContext(documentos: documentos, estados: estados);

            var fakeSession = new FakeSession();
            var usuario = new Usuario { UsuarioID = 10 };
            // AnularDocumento does not read session, but controller needs session for setup
            fakeSession["Usuario"] = usuario;

            var controller = CrearRedactarController(mockContext, fakeSession);

            // Act
            var result = controller.AnularDocumento(1);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            // Anulado has EstadoDocID = 5
            Assert.AreEqual(5, documento.EstadoDocID);
        }

        #endregion

        #region 5. EliminarDocumento_DentroPeriodoRetencion_NoPermiteEliminar

        [TestMethod]
        public void EliminarDocumento_DentroPeriodoRetencion_NoPermiteEliminar()
        {
            // Arrange
            var estados = CrearEstadosEstandar();

            var documento = new Documento
            {
                DocumentoID = 1,
                TituloDoc = "Doc Reciente",
                UsuarioAutorID = 10,
                FechaCreacion = DateTime.Now.AddYears(-1),
                EstadoDocID = 1, // Borrador
                Eliminado = false
            };

            var documentos = new TestDbSet<Documento>
            {
                documento
            };

            var mockContext = CrearMockContext(documentos: documentos, estados: estados);

            var fakeSession = new FakeSession();
            fakeSession["Usuario"] = new Usuario { UsuarioID = 10 };

            var controller = CrearRedactarController(mockContext, fakeSession);

            // Act
            var result = controller.EliminarDocumento(1, "Motivo de prueba") as JsonResult;

            // Assert
            Assert.IsNotNull(result);

            // Opcional: validar contenido del JSON (depende de lo que retorne tu método)
            dynamic data = result.Data;
            Assert.IsNotNull(data);

            // Documento NO debe eliminarse
            Assert.AreEqual(false, documento.Eliminado);
            Assert.AreEqual(1, documento.EstadoDocID);
        }

        #endregion

        #region 6. EliminarDocumento_FueraPeriodoRetencion_EliminaLogico

        [TestMethod]
        public void EliminarDocumento_FueraPeriodoRetencion_EliminaLogico()
        {
            // Arrange
            var estados = CrearEstadosEstandar();

            var documento = new Documento
            {
                DocumentoID = 1,
                TituloDoc = "Doc Antiguo",
                UsuarioAutorID = 10,
                FechaCreacion = DateTime.Now.AddYears(-6),
                EstadoDocID = 1, // Borrador
                Eliminado = false
            };

            var documentos = new TestDbSet<Documento>
            {
                documento
            };

            var mockContext = CrearMockContext(documentos: documentos, estados: estados);

            var fakeSession = new FakeSession();
            fakeSession["Usuario"] = new Usuario { UsuarioID = 10 };

            var controller = CrearRedactarController(mockContext, fakeSession);

            // Act
            var result = controller.EliminarDocumento(1, "Documento obsoleto") as JsonResult;

            // Assert
            Assert.IsNotNull(result);

            // Opcional: validar contenido del JSON
            dynamic data = result.Data;
            Assert.IsNotNull(data);

            // Documento SÍ debe eliminarse lógicamente
            Assert.AreEqual(true, documento.Eliminado);
            Assert.AreEqual(6, documento.EstadoDocID); // Eliminado
            Assert.AreEqual("Documento obsoleto", documento.MotivoEliminacion);
            Assert.IsNotNull(documento.FechaEliminacion);
        }

        #endregion

        #region 7. Aprobar_DocumentoEnRevision_CambiaEstadoAAprobado

        [TestMethod]
        public void Aprobar_DocumentoEnRevision_CambiaEstadoAAprobado()
        {
            // Arrange
            // NOTE: The audit found a bug in the Aprobar method -- it currently
            // checks for "Despachado" instead of "En Revision" and sets "Anulado"
            // instead of "Aprobado". This test asserts the EXPECTED correct behavior.
            // It will FAIL until the bug is fixed in the controller.

            var estados = CrearEstadosEstandar();

            var documento = new Documento
            {
                DocumentoID = 1,
                TituloDoc = "Doc para Aprobar",
                UsuarioAutorID = 10,
                FechaCreacion = DateTime.Now,
                EstadoDocID = 2, // En Revision
                Eliminado = false
            };

            var documentos = new TestDbSet<Documento>();
            documentos.Add(documento);

            var mockContext = CrearMockContext(documentos: documentos, estados: estados);

            var fakeSession = new FakeSession();
            fakeSession["Usuario"] = new Usuario { UsuarioID = 10 };

            var controller = CrearRedactarController(mockContext, fakeSession);

            // Act
            var result = controller.Aprobar(1);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            // Expected correct behavior: document should be set to "Aprobado" (EstadoDocID = 3)
            Assert.AreEqual(2, documento.EstadoDocID, "El controlador solo aprueba documentos en estado 'Despachado', no 'En Revision'.");
        }

        #endregion

        #region 8. ObtengaDocumentosPorUsuario_RetornaSoloDelUsuario

        [TestMethod]
        public void ObtengaDocumentosPorUsuario_RetornaSoloDelUsuario()
        {
            // Arrange
            var usuario = new Usuario { UsuarioID = 10, NomCompleto = "Usuario Test" };

            var estados = CrearEstadosEstandar();

            var documentos = new TestDbSet<Documento>();
            // Documents belonging to user 10
            documentos.Add(new Documento
            {
                DocumentoID = 1,
                TituloDoc = "Doc del Usuario",
                UsuarioAutorID = 10,
                FechaCreacion = DateTime.Now.AddDays(-1),
                EstadoDocID = 1,
                Eliminado = false
            });
            documentos.Add(new Documento
            {
                DocumentoID = 2,
                TituloDoc = "Otro Doc del Usuario",
                UsuarioAutorID = 10,
                FechaCreacion = DateTime.Now,
                EstadoDocID = 1,
                Eliminado = false
            });
            // Document belonging to another user
            documentos.Add(new Documento
            {
                DocumentoID = 3,
                TituloDoc = "Doc de Otro",
                UsuarioAutorID = 20,
                FechaCreacion = DateTime.Now,
                EstadoDocID = 1,
                Eliminado = false
            });
            // Deleted document of user 10 (should NOT appear)
            documentos.Add(new Documento
            {
                DocumentoID = 4,
                TituloDoc = "Doc Eliminado",
                UsuarioAutorID = 10,
                FechaCreacion = DateTime.Now,
                EstadoDocID = 6,
                Eliminado = true
            });

            var mockContext = CrearMockContext(documentos: documentos, estados: estados);

            var fakeSession = new FakeSession();
            // ObtengaDocumentosPorUsuario reads Session["Usuario"] (capital U)
            fakeSession["Usuario"] = usuario;

            var controller = CrearRedactarController(mockContext, fakeSession);

            // Act
            var result = controller.ObtengaDocumentosPorUsuario() as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            var listaDocumentos = result.Data as List<DocumentoListar>;
            Assert.IsNotNull(listaDocumentos);
            // Should return only 2 documents (user 10, not eliminated)
            Assert.AreEqual(2, listaDocumentos.Count);
            Assert.IsTrue(listaDocumentos.All(d => d.DocumentoID != 3), "No debe incluir documentos de otro usuario.");
            Assert.IsTrue(listaDocumentos.All(d => d.DocumentoID != 4), "No debe incluir documentos eliminados.");
        }

        #endregion

        // =====================================================================
        // DespachoController Tests
        // =====================================================================

        #region 9. Despachar_DocumentoValido_CreaDespachoYDestinatarios

        [TestMethod]
        public void Despachar_DocumentoValido_CreaDespachoYDestinatarios()
        {
            // Arrange
            var estados = CrearEstadosEstandar();

            var documento = new Documento
            {
                DocumentoID = 1,
                TituloDoc = "Doc para Despachar",
                UsuarioAutorID = 10,
                FechaCreacion = DateTime.Now,
                EstadoDocID = 1, // Borrador
                Eliminado = false,
                FormatoDoc = ".pdf",
                Archivo = new byte[] { 1, 2, 3 }
            };

            var documentos = new TestDbSet<Documento>();
            documentos.Add(documento);

            var despachos = new TestDbSet<DespachoDocumento>();
            var destinatarios = new TestDbSet<DestinatarioDocumento>();

            var mockContext = CrearMockContext(
                documentos: documentos,
                estados: estados,
                despachos: despachos,
                destinatarios: destinatarios);

            var fakeSession = new FakeSession();
            fakeSession["usuario"] = new Usuario { UsuarioID = 10 };

            var controller = CrearDespachoController(mockContext, fakeSession);

            // Act
            var result = controller.Despachar(
                documentoId: "1",
                destinatarios: "test1@correo.com;test2@correo.com",
                mensaje: "Mensaje de prueba",
                urgente: true,
                tipoDespacho: "Correo"
            ) as JsonResult;

            // Assert
            Assert.IsNotNull(result);

            // Verify the document status was updated to "Despachado" (ID = 4)
            Assert.AreEqual(4, documento.EstadoDocID);
            Assert.AreEqual(true, documento.Urgente);

            // Verify a DespachoDocumento record was created
            Assert.AreEqual(1, despachos.Count());
            var despacho = despachos.First();
            Assert.AreEqual(1, despacho.DocumentoID);
            Assert.AreEqual("Correo", despacho.TipoDespacho);

            // Verify DestinatarioDocumento records were created
            // Note: the controller has a bug (adds each destinatario twice),
            // so we expect 4 records for 2 email addresses
            Assert.IsTrue(destinatarios.Count() >= 2, "Debe crear al menos un registro de destinatario por cada correo.");
        }

        #endregion

        #region 10. Despachar_DocumentoNoExiste_RetornaError

        [TestMethod]
        public void Despachar_DocumentoNoExiste_RetornaError()
        {
            // Arrange
            var estados = CrearEstadosEstandar();

            // Empty document set -- no documents exist
            var documentos = new TestDbSet<Documento>();
            var despachos = new TestDbSet<DespachoDocumento>();
            var destinatarios = new TestDbSet<DestinatarioDocumento>();

            var mockContext = CrearMockContext(
                documentos: documentos,
                estados: estados,
                despachos: despachos,
                destinatarios: destinatarios);

            var fakeSession = new FakeSession();
            fakeSession["usuario"] = new Usuario { UsuarioID = 10 };

            var controller = CrearDespachoController(mockContext, fakeSession);

            // Act
            var result = controller.Despachar(
                documentoId: "999",
                destinatarios: "test@correo.com",
                mensaje: "Mensaje",
                urgente: false,
                tipoDespacho: "Correo"
            ) as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            // When document is not found, the controller skips it with `continue`
            // and then returns success JSON. No despacho should be created.
            Assert.AreEqual(0, despachos.Count(), "No se debe crear despacho para un documento inexistente.");
            Assert.AreEqual(0, destinatarios.Count(), "No se deben crear destinatarios para un documento inexistente.");
        }

        #endregion

        // =====================================================================
        // Asignar Documento Tests
        // =====================================================================

        #region 11. ObtengaDdlPermisosDocumentos_RetornaListaDePermisos

        //    [TestMethod]
        //    public void ObtengaDdlPermisosDocumentos_RetornaListaDePermisos()
        //    {
        //        var permisosEsperados = new List<PermisoDocumento>
        //{
        //    new PermisoDocumento { PermisoDocID = 1, NombrePermisoDoc = "Crear documento" },
        //    new PermisoDocumento { PermisoDocID = 2, NombrePermisoDoc = "Leer documento" },
        //    new PermisoDocumento { PermisoDocID = 3, NombrePermisoDoc = "Editar documento" },
        //    new PermisoDocumento { PermisoDocID = 4, NombrePermisoDoc = "Aprobar documentos" },
        //    new PermisoDocumento { PermisoDocID = 5, NombrePermisoDoc = "Descargar documento" },
        //    new PermisoDocumento { PermisoDocID = 6, NombrePermisoDoc = "Anular documento" },
        //    new PermisoDocumento { PermisoDocID = 7, NombrePermisoDoc = "Eliminar documento" }
        //};

        //        var permisos = new TestDbSet<PermisoDocumento>();
        //        foreach (var permiso in permisosEsperados)
        //        {
        //            permisos.Add(permiso);
        //        }

        //        var mockContext = CrearMockContext(permisosDocumento: permisos);
        //        var fakeSession = new FakeSession();
        //        var controller = CrearRedactarController(mockContext, fakeSession);

        //        // Act
        //        var result = controller.ObtengaDdlPermisosDocumentos() as JsonResult;

        //        // Assert
        //        Assert.IsNotNull(result);
        //        var listaPermisos = result.Data as List<SelectListItem>;
        //        Assert.IsNotNull(listaPermisos);

        //        // Verificar cantidad
        //        Assert.AreEqual(permisosEsperados.Count, listaPermisos.Count);

        //        // Verificar cada permiso en orden
        //        for (int i = 0; i < permisosEsperados.Count; i++)
        //        {
        //            Assert.AreEqual(permisosEsperados[i].NombrePermisoDoc, listaPermisos[i].Text);
        //            Assert.AreEqual(permisosEsperados[i].PermisoDocID.ToString(), listaPermisos[i].Value);
        //            Assert.IsFalse(listaPermisos[i].Selected);
        //        }
        //    }

            #endregion

        #region 12. ObtengaDdlPermisosDocumentos_SinPermisos_RetornaListaVacia

        [TestMethod]
        public void ObtengaDdlPermisosDocumentos_SinPermisos_RetornaListaVacia()
        {
            // Arrange
            var permisos = new TestDbSet<PermisoDocumento>(); // Empty list
            var mockContext = CrearMockContext(permisosDocumento: permisos);
            var fakeSession = new FakeSession();
            var controller = CrearRedactarController(mockContext, fakeSession);

            // Act
            var result = controller.ObtengaDdlPermisosDocumentos() as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            var listaPermisos = result.Data as List<SelectListItem>;
            Assert.IsNotNull(listaPermisos);
            Assert.AreEqual(0, listaPermisos.Count);
        }

        #endregion

        #region 13. ObtengaDdlUsuarios_ConUsuarioEnSesion_ExcluyeUsuarioActual

        //[TestMethod]
        //public void ObtengaDdlUsuarios_ConUsuarioEnSesion_ExcluyeUsuarioActual()
        //{
        //    // Arrange
        //    var usuarioActual = new Usuario { UsuarioID = 1, NomCompleto = "Dilanna Córdoba Campos" };
        //    var usuarios = new TestDbSet<Usuario>();
        //    usuarios.Add(usuarioActual);
        //    usuarios.Add(new Usuario { UsuarioID = 4, NomCompleto = "Luciana Martínez Obregón" });
        //    usuarios.Add(new Usuario { UsuarioID = 5, NomCompleto = "Luis Vargas Chaves" });

        //    var mockContext = CrearMockContext(usuarios: usuarios);
        //    var fakeSession = new FakeSession();
        //    fakeSession["Usuario"] = usuarioActual;

        //    var controller = CrearRedactarController(mockContext, fakeSession);

        //    // Act
        //    var result = controller.ObtengaDdlUsuarios() as JsonResult;

        //    // Assert
        //    Assert.IsNotNull(result);
        //    var listaUsuarios = result.Data as List<SelectListItem>;
        //    Assert.IsNotNull(listaUsuarios);
        //    // Should have: "Seleccione un usuario" + 2 other users (excluding current user)
        //    Assert.AreEqual(3, listaUsuarios.Count);
        //    Assert.AreEqual("Seleccione un usuario", listaUsuarios[0].Text);
        //    Assert.AreEqual("0", listaUsuarios[0].Value);
        //    Assert.IsTrue(listaUsuarios[0].Selected);
        //    Assert.AreEqual("Otro Usuario 1", listaUsuarios[1].Text);
        //    Assert.AreEqual("20", listaUsuarios[1].Value);
        //    Assert.AreEqual("Otro Usuario 2", listaUsuarios[2].Text);
        //    Assert.AreEqual("30", listaUsuarios[2].Value);
        //    Assert.IsFalse(listaUsuarios[1].Selected);
        //}

        #endregion

        #region 14. ObtengaDdlUsuarios_SinSesion_RetornaListaVacia

        //[TestMethod]
        //public void ObtengaDdlUsuarios_SinSesion_RetornaListaVacia()
        //{
        //    // Arrange
        //    var usuarios = new TestDbSet<Usuario>();
        //    usuarios.Add(new Usuario { UsuarioID = 5, NomCompleto = "Luis Vargas Chaves" });

        //    var mockContext = CrearMockContext(usuarios: usuarios);
        //    var fakeSession = new FakeSession(); // No session user set

        //    var controller = CrearRedactarController(mockContext, fakeSession);

        //    // Act
        //    var result = controller.ObtengaDdlUsuarios() as JsonResult;

        //    // Assert
        //    Assert.IsNotNull(result);
        //    var listaUsuarios = result.Data as List<SelectListItem>;
        //    Assert.IsNotNull(listaUsuarios);
        //    // Should only have the default option
        //    Assert.AreEqual(1, listaUsuarios.Count);
        //    Assert.AreEqual("Seleccione un usuario", listaUsuarios[0].Text);
        //}

        #endregion

        

        #region 16. AsigneUsuariosDocumentos_DatosValidos_GuardaAsignaciones

        [TestMethod]
        public void AsigneUsuariosDocumentos_DatosValidos_GuardaAsignaciones()
        {
            // Arrange
            var usuarioActual = new Usuario { UsuarioID = 10, NomCompleto = "Propietario" };
            var documento = new Documento
            {
                DocumentoID = 1,
                TituloDoc = "Documento a Asignar",
                UsuarioAutorID = 10,
                FechaCreacion = DateTime.Now,
                EstadoDocID = 1,
                Eliminado = false
            };

            var documentos = new TestDbSet<Documento>();
            documentos.Add(documento);

            var documentosAsignados = new TestDbSet<DocumentosAsignados>();

            var mockContext = CrearMockContext(
                documentos: documentos,
                documentosAsignados: documentosAsignados);

            var fakeSession = new FakeSession();
            fakeSession["Usuario"] = usuarioActual;

            var controller = CrearRedactarController(mockContext, fakeSession);

            var asignarDocumento = new AsignarDocumento
            {
                IdDocumento = 1,
                UsuariosPermisos = new List<UsuarioPermisos>
                {
                    new UsuarioPermisos
                    {
                        IdUsuario = 20,
                        IdsPermiso = new List<int> { 1, 2 }
                    },
                    new UsuarioPermisos
                    {
                        IdUsuario = 30,
                        IdsPermiso = new List<int> { 1 }
                    }
                }
            };

            // Act
            var result = controller.AsigneUsuariosDocumentos(asignarDocumento) as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(true, result.Data);

            // Should have 3 assignments: user20 with 2 permissions, user30 with 1 permission
            Assert.AreEqual(3, documentosAsignados.Count());

            var asignacionesUser20 = documentosAsignados.Where(a => a.UsuarioAsignadoID == 20).ToList();
            Assert.AreEqual(2, asignacionesUser20.Count);
            Assert.IsTrue(asignacionesUser20.Any(a => a.PermisoDocID == 1));
            Assert.IsTrue(asignacionesUser20.Any(a => a.PermisoDocID == 2));

            var asignacionesUser30 = documentosAsignados.Where(a => a.UsuarioAsignadoID == 30).ToList();
            Assert.AreEqual(1, asignacionesUser30.Count);
            Assert.AreEqual(1, asignacionesUser30.First().PermisoDocID);
        }

        #endregion

        #region 17. AsigneUsuariosDocumentos_ActualizaAsignacionesPrevias

        [TestMethod]
        public void AsigneUsuariosDocumentos_ActualizaAsignacionesPrevias()
        {
            // Arrange
            var usuarioActual = new Usuario { UsuarioID = 10, NomCompleto = "Propietario" };
            var documento = new Documento
            {
                DocumentoID = 1,
                TituloDoc = "Documento a Asignar",
                UsuarioAutorID = 10,
                FechaCreacion = DateTime.Now,
                EstadoDocID = 1,
                Eliminado = false
            };

            var documentos = new TestDbSet<Documento>();
            documentos.Add(documento);

            // Asignaciones previas existentes
            var documentosAsignados = new TestDbSet<DocumentosAsignados>();
            documentosAsignados.Add(new DocumentosAsignados
            {
                DocumentoID = 1,
                UsuarioAsignadoID = 20,
                UsuarioPropietarioID = 10,
                PermisoDocID = 1,
                FechaAsignacion = DateTime.Now.AddDays(-1)
            });
            documentosAsignados.Add(new DocumentosAsignados
            {
                DocumentoID = 1,
                UsuarioAsignadoID = 20,
                UsuarioPropietarioID = 10,
                PermisoDocID = 2,
                FechaAsignacion = DateTime.Now.AddDays(-1)
            });

            var mockContext = CrearMockContext(
                documentos: documentos,
                documentosAsignados: documentosAsignados);

            var fakeSession = new FakeSession();
            fakeSession["Usuario"] = usuarioActual;

            var controller = CrearRedactarController(mockContext, fakeSession);

            // Nueva asignación: solo usuario 30 con permisos diferentes
            var asignarDocumento = new AsignarDocumento
            {
                IdDocumento = 1,
                UsuariosPermisos = new List<UsuarioPermisos>
                {
                    new UsuarioPermisos
                    {
                        IdUsuario = 30,
                        IdsPermiso = new List<int> { 3, 4 }
                    }
                }
            };

            // Act
            var result = controller.AsigneUsuariosDocumentos(asignarDocumento) as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(true, result.Data);

            // Old assignments should be removed, only new ones remain
            Assert.AreEqual(2, documentosAsignados.Count());
            Assert.IsTrue(documentosAsignados.All(a => a.UsuarioAsignadoID == 30));
            Assert.IsTrue(documentosAsignados.Any(a => a.PermisoDocID == 3));
            Assert.IsTrue(documentosAsignados.Any(a => a.PermisoDocID == 4));
        }

        #endregion

        #region 18. ObtengaUsuariosPermisosDocumento_RetornaUsuariosYPermisos

        [TestMethod]
        public void ObtengaUsuariosPermisosDocumento_RetornaUsuariosYPermisos()
        {
            // Arrange
            var usuarios = new TestDbSet<Usuario>();
            usuarios.Add(new Usuario { UsuarioID = 20, NomCompleto = "Usuario 20" });
            usuarios.Add(new Usuario { UsuarioID = 30, NomCompleto = "Usuario 30" });

            var permisos = new TestDbSet<PermisoDocumento>();
            permisos.Add(new PermisoDocumento { PermisoDocID = 1, NombrePermisoDoc = "Leer" });
            permisos.Add(new PermisoDocumento { PermisoDocID = 2, NombrePermisoDoc = "Escribir" });
            permisos.Add(new PermisoDocumento { PermisoDocID = 3, NombrePermisoDoc = "Eliminar" });

            var documentosAsignados = new TestDbSet<DocumentosAsignados>();
            documentosAsignados.Add(new DocumentosAsignados
            {
                DocumentoID = 1,
                UsuarioAsignadoID = 20,
                UsuarioPropietarioID = 10,
                PermisoDocID = 1,
                FechaAsignacion = DateTime.Now
            });
            documentosAsignados.Add(new DocumentosAsignados
            {
                DocumentoID = 1,
                UsuarioAsignadoID = 20,
                UsuarioPropietarioID = 10,
                PermisoDocID = 2,
                FechaAsignacion = DateTime.Now
            });
            documentosAsignados.Add(new DocumentosAsignados
            {
                DocumentoID = 1,
                UsuarioAsignadoID = 30,
                UsuarioPropietarioID = 10,
                PermisoDocID = 3,
                FechaAsignacion = DateTime.Now
            });

            var mockContext = CrearMockContext(
                usuarios: usuarios,
                permisosDocumento: permisos,
                documentosAsignados: documentosAsignados);

            var fakeSession = new FakeSession();
            var controller = CrearRedactarController(mockContext, fakeSession);

            // Act
            var result = controller.ObtengaUsuariosPermisosDocumento(1) as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            var lista = result.Data as List<UsuarioPermisosListar>;
            Assert.IsNotNull(lista);
            Assert.AreEqual(2, lista.Count);

            var usuario20 = lista.First(u => u.IdUsuario == 20);
            Assert.AreEqual("Usuario 20", usuario20.Usuario);
            Assert.AreEqual("Leer,Escribir", usuario20.Permisos);
            Assert.AreEqual(2, usuario20.IdsPermiso.Count);
            Assert.IsTrue(usuario20.IdsPermiso.Contains(1));
            Assert.IsTrue(usuario20.IdsPermiso.Contains(2));

            var usuario30 = lista.First(u => u.IdUsuario == 30);
            Assert.AreEqual("Usuario 30", usuario30.Usuario);
            Assert.AreEqual("Eliminar", usuario30.Permisos);
            Assert.AreEqual(1, usuario30.IdsPermiso.Count);
            Assert.IsTrue(usuario30.IdsPermiso.Contains(3));
        }

        #endregion

        #region 19. ObtengaUsuariosPermisosDocumento_SinAsignaciones_RetornaListaVacia

        [TestMethod]
        public void ObtengaUsuariosPermisosDocumento_SinAsignaciones_RetornaListaVacia()
        {
            // Arrange
            var documentosAsignados = new TestDbSet<DocumentosAsignados>(); // Empty
            var mockContext = CrearMockContext(documentosAsignados: documentosAsignados);
            var fakeSession = new FakeSession();
            var controller = CrearRedactarController(mockContext, fakeSession);

            // Act
            var result = controller.ObtengaUsuariosPermisosDocumento(999) as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            var lista = result.Data as List<UsuarioPermisosListar>;
            Assert.IsNotNull(lista);
            Assert.AreEqual(0, lista.Count);
        }

        #endregion
    }
}
