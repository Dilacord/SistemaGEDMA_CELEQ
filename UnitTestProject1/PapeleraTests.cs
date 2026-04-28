using GEDMA.Controllers;
using GEDMA.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace UnitTestProject1
{
    [TestClass]
    public class PapeleraTests
    {
        private Mock<IUsuarioDbContext> mockContext;
        private TestDbSet<Documento> documentos;
        private TestDbSet<EstadoDocumento> estados;
        private Usuario usuarioPrueba;
        private EstadoDocumento estadoBorrador;
        private EstadoDocumento estadoEliminadoDefinitivo;
        private EstadoDocumento estadoActivo;

        [TestInitialize]
        public void Setup()
        {
            mockContext = new Mock<IUsuarioDbContext>();
            documentos = new TestDbSet<Documento>();
            estados = new TestDbSet<EstadoDocumento>();

            // Configurar estados
            estadoBorrador = new EstadoDocumento { EstadoDocID = 1, NomEstado = "Borrador" };
            estadoActivo = new EstadoDocumento { EstadoDocID = 2, NomEstado = "Activo" };
            estadoEliminadoDefinitivo = new EstadoDocumento { EstadoDocID = 3, NomEstado = "EliminadoDefinitivo" };

            estados.Add(estadoBorrador);
            estados.Add(estadoActivo);
            estados.Add(estadoEliminadoDefinitivo);

            // Configurar usuario de prueba
            usuarioPrueba = new Usuario
            {
                UsuarioID = 1,
                NomCompleto = "Usuario Prueba",
                Correo = "prueba@test.com",
                EstadoUsuario = "Habilitado"
            };

            mockContext.Setup(c => c.Documento).Returns(documentos);
            mockContext.Setup(c => c.EstadoDocumento).Returns(estados);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);
        }

        private PapeleraController CrearControllerConSesion(Usuario usuario)
        {
            var controller = new PapeleraController(mockContext.Object);

            var fakeSession = new FakeSession();
            if (usuario != null)
            {
                fakeSession["Usuario"] = usuario;
            }

            var httpContext = new Mock<HttpContextBase>();
            httpContext.Setup(ctx => ctx.Session).Returns(fakeSession);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext.Object
            };

            return controller;
        }

        private Documento CrearDocumentoEnPapelera(int documentoId, string titulo, DateTime fechaCreacion, DateTime? fechaEliminacion = null)
        {
            var doc = new Documento
            {
                DocumentoID = documentoId,
                TituloDoc = titulo,
                CuerpoDoc = "Contenido del documento",
                FormatoDoc = "texto",
                EstadoDocID = estadoBorrador.EstadoDocID,
                EstadoDocumento = estadoBorrador,
                Eliminado = true,
                FechaCreacion = fechaCreacion,
                FechaEliminacion = fechaEliminacion ?? DateTime.Now,
                UsuarioAutorID = usuarioPrueba.UsuarioID,
                MotivoEliminacion = "Eliminado por prueba",
                TipoDocID = 1
            };
            documentos.Add(doc);
            return doc;
        }

        private Documento CrearDocumentoActivo(int documentoId, string titulo)
        {
            var doc = new Documento
            {
                DocumentoID = documentoId,
                TituloDoc = titulo,
                CuerpoDoc = "Contenido del documento",
                FormatoDoc = "texto",
                EstadoDocID = estadoActivo.EstadoDocID,
                EstadoDocumento = estadoActivo,
                Eliminado = false,
                FechaCreacion = DateTime.Now.AddDays(-10),
                UsuarioAutorID = usuarioPrueba.UsuarioID,
                TipoDocID = 1
            };
            documentos.Add(doc);
            return doc;
        }

      
        // =====================================================================
        // Test 2: Index sin sesion redirige a Login
        // =====================================================================
        [TestMethod]
        public void Index_SinSesion_RedirigeALogin()
        {
            // Arrange
            var controller = CrearControllerConSesion(null);

            // Act
            var result = controller.Index();

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            var redirect = (RedirectToRouteResult)result;
            Assert.AreEqual("Login", redirect.RouteValues["action"]);
            Assert.AreEqual("Autenticacion", redirect.RouteValues["controller"]);
        }

        // =====================================================================
        // Test 3: ObtenerDocumentosEliminados retorna documentos en papelera
        // =====================================================================
        [TestMethod]
        public void ObtenerDocumentosEliminados_ConDocumentos_RetornaLista()
        {
            // Arrange
            var fechaCreacion = DateTime.Now.AddYears(-2);
            CrearDocumentoEnPapelera(1, "Doc Papelera 1", fechaCreacion);
            CrearDocumentoEnPapelera(2, "Doc Papelera 2", fechaCreacion);

            var controller = CrearControllerConSesion(usuarioPrueba);

            // Act
            var result = controller.ObtenerDocumentosEliminados() as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            var documentosLista = result.Data as List<DocumentoPapeleraListar>;
            Assert.IsNotNull(documentosLista);
            Assert.AreEqual(2, documentosLista.Count);
            Assert.AreEqual("Doc Papelera 1", documentosLista[0].TituloDoc);
            Assert.IsTrue(documentosLista[0].DiasRestantesRetencion >= 0);
        }

        // =====================================================================
        // Test 4: ObtenerDocumentosEliminados sin sesion retorna lista vacia
        // =====================================================================
        [TestMethod]
        public void ObtenerDocumentosEliminados_SinSesion_RetornaListaVacia()
        {
            // Arrange
            var controller = CrearControllerConSesion(null);

            // Act
            var result = controller.ObtenerDocumentosEliminados() as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            var documentosLista = result.Data as List<DocumentoPapeleraListar>;
            Assert.IsNotNull(documentosLista);
            Assert.AreEqual(0, documentosLista.Count);
        }

        // =====================================================================
        // Test 5: ObtenerDocumentosEliminados no incluye eliminados definitivos
        // =====================================================================
        [TestMethod]
        public void ObtenerDocumentosEliminados_NoIncluyeEliminadosDefinitivos()
        {
            // Arrange
            var fechaCreacion = DateTime.Now.AddYears(-2);
            var docPapelera = CrearDocumentoEnPapelera(1, "Doc Papelera", fechaCreacion);

            var docEliminadoDefinitivo = new Documento
            {
                DocumentoID = 2,
                TituloDoc = "Doc Eliminado Definitivo",
                EstadoDocID = estadoEliminadoDefinitivo.EstadoDocID,
                EstadoDocumento = estadoEliminadoDefinitivo,
                Eliminado = true,
                FechaCreacion = fechaCreacion,
                UsuarioAutorID = usuarioPrueba.UsuarioID
            };
            documentos.Add(docEliminadoDefinitivo);

            var controller = CrearControllerConSesion(usuarioPrueba);

            // Act
            var result = controller.ObtenerDocumentosEliminados() as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            var documentosLista = result.Data as List<DocumentoPapeleraListar>;
            Assert.IsNotNull(documentosLista);
            Assert.AreEqual(1, documentosLista.Count);
            Assert.AreEqual("Doc Papelera", documentosLista[0].TituloDoc);
        }

        // =====================================================================
        // Test 6: RestaurarDocumento con documento valido restaura exitosamente
        // =====================================================================
        //[TestMethod]
        //public void RestaurarDocumento_DocumentoValido_RestauraExitosamente()
        //{
        //    // Arrange
        //    var fechaCreacion = DateTime.Now.AddYears(-2);
        //    var documento = CrearDocumentoEnPapelera(1, "Doc a Restaurar", fechaCreacion);

        //    var controller = CrearControllerConSesion(usuarioPrueba);

        //    // Act
        //    var result = controller.RestaurarDocumento(1) as RedirectToRouteResult;

        //    // Assert
        //    Assert.IsNotNull(result);
        //    Assert.AreEqual("Index", result.RouteValues["action"]);

        //    // Verificar que el documento fue restaurado
        //    var docRestaurado = documentos.FirstOrDefault(d => d.DocumentoID == 1);
        //    Assert.IsNotNull(docRestaurado);
        //    Assert.IsFalse(docRestaurado.Eliminado);
        //    Assert.IsNull(docRestaurado.FechaEliminacion);
        //    Assert.AreEqual(estadoBorrador.EstadoDocID, docRestaurado.EstadoDocID);

        //    mockContext.Verify(c => c.SaveChanges(), Times.AtLeastOnce());
        //}

        // =====================================================================
        // Test 7: RestaurarDocumento con documento no existente retorna error
        // =====================================================================
        [TestMethod]
        public void RestaurarDocumento_DocumentoNoExistente_RetornaError()
        {
            // Arrange
            var controller = CrearControllerConSesion(usuarioPrueba);

            // Act
            var result = controller.RestaurarDocumento(999) as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.RouteValues["action"]);

            // Verificar TempData
            var tempData = controller.TempData;
            Assert.AreEqual("El documento no existe o no está en la papelera.", tempData["Mensaje"]);
        }

        // =====================================================================
        // Test 8: RestaurarDocumento con documento eliminado definitivo no restaura
        // =====================================================================
        [TestMethod]
        public void RestaurarDocumento_DocumentoEliminadoDefinitivo_NoRestaura()
        {
            // Arrange
            var fechaCreacion = DateTime.Now.AddYears(-2);
            var documento = CrearDocumentoEnPapelera(1, "Doc Eliminado Definitivo", fechaCreacion);
            documento.EstadoDocID = estadoEliminadoDefinitivo.EstadoDocID;

            var controller = CrearControllerConSesion(usuarioPrueba);

            // Act
            var result = controller.RestaurarDocumento(1) as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.RouteValues["action"]);

            // Verificar que el documento NO fue restaurado
            var docNoRestaurado = documentos.FirstOrDefault(d => d.DocumentoID == 1);
            Assert.IsTrue(docNoRestaurado.Eliminado);

            // Verificar mensaje de error
            Assert.AreEqual("No se puede restaurar un documento eliminado definitivamente.", controller.TempData["Mensaje"]);
        }

        // =====================================================================
        // Test 9: EliminarDefinitivamente con documento valido y periodo cumplido
        // =====================================================================
        //[TestMethod]
        //public void EliminarDefinitivamente_DocumentoValidoPeriodoCumplido_Elimina()
        //{
        //    // Arrange
        //    var fechaCreacion = DateTime.Now.AddYears(-6); // Más de 5 años
        //    var documento = CrearDocumentoEnPapelera(1, "Doc Antiguo", fechaCreacion);

        //    var controller = CrearControllerConSesion(usuarioPrueba);

        //    // Act
        //    var result = controller.EliminarDefinitivamente(1) as RedirectToRouteResult;

        //    // Assert
        //    Assert.IsNotNull(result);
        //    Assert.AreEqual("Index", result.RouteValues["action"]);

        //    // Verificar que el documento cambio a estado EliminadoDefinitivo
        //    var docEliminado = documentos.FirstOrDefault(d => d.DocumentoID == 1);
        //    Assert.IsNotNull(docEliminado);
        //    Assert.AreEqual(estadoEliminadoDefinitivo.EstadoDocID, docEliminado.EstadoDocID);

        //    mockContext.Verify(c => c.SaveChanges(), Times.AtLeastOnce());
        //}

        // =====================================================================
        // Test 10: EliminarDefinitivamente con periodo no cumplido no elimina
        // =====================================================================
        [TestMethod]
        public void EliminarDefinitivamente_PeriodoNoCumplido_NoElimina()
        {
            // Arrange
            var fechaCreacion = DateTime.Now.AddYears(-3); // Solo 3 años
            var documento = CrearDocumentoEnPapelera(1, "Doc Reciente", fechaCreacion);
            var estadoOriginal = documento.EstadoDocID;

            var controller = CrearControllerConSesion(usuarioPrueba);

            // Act
            var result = controller.EliminarDefinitivamente(1) as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.RouteValues["action"]);

            // Verificar que el documento NO cambio de estado
            var docNoEliminado = documentos.FirstOrDefault(d => d.DocumentoID == 1);
            Assert.AreEqual(estadoOriginal, docNoEliminado.EstadoDocID);

            // Verificar mensaje sobre días restantes
            var mensaje = controller.TempData["Mensaje"] as string;
            Assert.IsTrue(mensaje.Contains("No se puede eliminar definitivamente"));
            Assert.IsTrue(mensaje.Contains("días más"));
        }

        // =====================================================================
        // Test 11: EliminarDefinitivamente con documento no existente retorna error
        // =====================================================================
        [TestMethod]
        public void EliminarDefinitivamente_DocumentoNoExistente_RetornaError()
        {
            // Arrange
            var controller = CrearControllerConSesion(usuarioPrueba);

            // Act
            var result = controller.EliminarDefinitivamente(999) as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.RouteValues["action"]);
            Assert.AreEqual("El documento no existe o no está en la papelera.", controller.TempData["Mensaje"]);
        }

        // =====================================================================
        // Test 12: VaciarPapelera elimina documentos con periodo cumplido
        // =====================================================================
        //[TestMethod]
        //public void VaciarPapelera_DocumentosAntiguos_LosElimina()
        //{
        //    // Arrange
        //    var fechaCreacionAntigua = DateTime.Now.AddYears(-6);
        //    var fechaCreacionReciente = DateTime.Now.AddYears(-2);

        //    CrearDocumentoEnPapelera(1, "Doc Antiguo 1", fechaCreacionAntigua);
        //    CrearDocumentoEnPapelera(2, "Doc Antiguo 2", fechaCreacionAntigua);
        //    CrearDocumentoEnPapelera(3, "Doc Reciente", fechaCreacionReciente);

        //    var controller = CrearControllerConSesion(usuarioPrueba);

        //    // Act
        //    var result = controller.VaciarPapelera() as JsonResult;

        //    // Assert
        //    Assert.IsNotNull(result);
        //    var exito = (bool)result.Data;
        //    Assert.IsTrue(exito);

        //    // Verificar que los documentos antiguos cambiaron a EliminadoDefinitivo
        //    var docAntiguo1 = documentos.FirstOrDefault(d => d.DocumentoID == 1);
        //    var docAntiguo2 = documentos.FirstOrDefault(d => d.DocumentoID == 2);
        //    var docReciente = documentos.FirstOrDefault(d => d.DocumentoID == 3);

        //    Assert.AreEqual(estadoEliminadoDefinitivo.EstadoDocID, docAntiguo1.EstadoDocID);
        //    Assert.AreEqual(estadoEliminadoDefinitivo.EstadoDocID, docAntiguo2.EstadoDocID);
        //    Assert.AreNotEqual(estadoEliminadoDefinitivo.EstadoDocID, docReciente.EstadoDocID);

        //    mockContext.Verify(c => c.SaveChanges(), Times.AtLeastOnce());
        //}

        // =====================================================================
        // Test 13: VaciarPapelera sin documentos retorna mensaje informativo
        // =====================================================================
        [TestMethod]
        public void VaciarPapelera_SinDocumentos_RetornaMensaje()
        {
            // Arrange
            var controller = CrearControllerConSesion(usuarioPrueba);

            // Act
            var result = controller.VaciarPapelera() as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            var exito = (bool)result.Data;
            Assert.IsTrue(exito);
            Assert.AreEqual("No hay documentos que cumplan el período de retención para eliminar.", controller.TempData["Mensaje"]);
        }

        // =====================================================================
        // Test 14: VerificarDocumentosEnPapelera retorna true si hay documentos
        // =====================================================================
        [TestMethod]
        public void VerificarDocumentosEnPapelera_ConDocumentos_RetornaTrue()
        {
            // Arrange
            var fechaCreacion = DateTime.Now.AddYears(-2);
            CrearDocumentoEnPapelera(1, "Doc Papelera", fechaCreacion);

            var controller = CrearControllerConSesion(usuarioPrueba);

            // Act
            var result = controller.VerificarDocumentosEnPapelera() as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            var data = result.Data;
            var tieneDocumentosProp = data.GetType().GetProperty("tieneDocumentos");
            var cantidadProp = data.GetType().GetProperty("cantidad");

            Assert.IsNotNull(tieneDocumentosProp);
            Assert.IsNotNull(cantidadProp);
            Assert.IsTrue((bool)tieneDocumentosProp.GetValue(data));
            Assert.AreEqual(1, (int)cantidadProp.GetValue(data));
        }

        // =====================================================================
        // Test 15: VerificarDocumentosEnPapelera sin sesion retorna false
        // =====================================================================
        [TestMethod]
        public void VerificarDocumentosEnPapelera_SinSesion_RetornaFalse()
        {
            // Arrange
            var controller = CrearControllerConSesion(null);

            // Act
            var result = controller.VerificarDocumentosEnPapelera() as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            var data = result.Data;
            var tieneDocumentosProp = data.GetType().GetProperty("tieneDocumentos");

            Assert.IsNotNull(tieneDocumentosProp);
            Assert.IsFalse((bool)tieneDocumentosProp.GetValue(data));
        }

        // =====================================================================
        // Test 16: CalcularDiasRestantesRetencion retorna valor correcto
        // =====================================================================
        [TestMethod]
        public void CalcularDiasRestantesRetencion_DocumentoReciente_RetornaDiasCorrectos()
        {
            // Arrange
            var fechaCreacion = DateTime.Now.AddYears(-4); // Faltan ~365 días
            var controller = CrearControllerConSesion(usuarioPrueba);

            // Usar reflexión para acceder al método privado
            var metodoPrivado = typeof(PapeleraController).GetMethod("CalcularDiasRestantesRetencion",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            // Act
            var dias = (int)metodoPrivado.Invoke(controller, new object[] { fechaCreacion });

            // Assert
            Assert.IsTrue(dias > 300 && dias < 400);
        }

        // =====================================================================
        // Test 17: CalcularDiasRestantesRetencion retorna 0 si ya paso el periodo
        // =====================================================================
        [TestMethod]
        public void CalcularDiasRestantesRetencion_PeriodoExcedido_RetornaCero()
        {
            // Arrange
            var fechaCreacion = DateTime.Now.AddYears(-6);
            var controller = CrearControllerConSesion(usuarioPrueba);

            var metodoPrivado = typeof(PapeleraController).GetMethod("CalcularDiasRestantesRetencion",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            // Act
            var dias = (int)metodoPrivado.Invoke(controller, new object[] { fechaCreacion });

            // Assert
            Assert.AreEqual(0, dias);
        }
    }
}