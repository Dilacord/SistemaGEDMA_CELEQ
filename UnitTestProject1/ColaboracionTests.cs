using GEDMA.Controllers;
using GEDMA.Models;
using GEDMA.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace UnitTestProject1
{
    [TestClass]
    public class ColaboracionTests
    {
        private Mock<IUsuarioDbContext> mockContext;
        private TestDbSet<Documento> documentos;
        private TestDbSet<DocumentoColaborador> colaboradores;
        private TestDbSet<EstadoDocumento> estados;
        private TestDbSet<Bitacora> bitacoras;
        private Usuario usuarioPrueba;
        private EstadoDocumento estadoBorrador;
        private EstadoDocumento estadoDespachado;

        [TestInitialize]
        public void Setup()
        {
            mockContext = new Mock<IUsuarioDbContext>();
            documentos = new TestDbSet<Documento>();
            colaboradores = new TestDbSet<DocumentoColaborador>();
            estados = new TestDbSet<EstadoDocumento>();
            bitacoras = new TestDbSet<Bitacora>();

            estadoBorrador = new EstadoDocumento { EstadoDocID = 1, NomEstado = "Borrador" };
            estadoDespachado = new EstadoDocumento { EstadoDocID = 2, NomEstado = "Despachado" };
            estados.Add(estadoBorrador);
            estados.Add(estadoDespachado);

            usuarioPrueba = new Usuario
            {
                UsuarioID = 1,
                NomCompleto = "Usuario Prueba",
                Correo = "prueba@test.com",
                EstadoUsuario = "Habilitado"
            };

            mockContext.Setup(c => c.Documento).Returns(documentos);
            mockContext.Setup(c => c.DocumentoColaborador).Returns(colaboradores);
            mockContext.Setup(c => c.EstadoDocumento).Returns(estados);
            mockContext.Setup(c => c.Bitacora).Returns(bitacoras);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);
        }

        private ColaboracionController CrearControllerConSesion(Usuario usuario)
        {
            var controller = new ColaboracionController(mockContext.Object);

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

        private Documento CrearDocumentoBorrador(int documentoId, string titulo)
        {
            var doc = new Documento
            {
                DocumentoID = documentoId,
                TituloDoc = titulo,
                CuerpoDoc = "Contenido inicial",
                EstadoDocID = estadoBorrador.EstadoDocID,
                EstadoDocumento = estadoBorrador,
                Eliminado = false,
                FechaCreacion = DateTime.Now.AddDays(-5),
                UsuarioAutorID = 99,
                TipoDocID = 1
            };
            documentos.Add(doc);
            return doc;
        }

        private void AgregarColaborador(int usuarioId, int documentoId, bool puedeComentar, bool puedeEditar)
        {
            colaboradores.Add(new DocumentoColaborador
            {
                DocColabID = colaboradores.Count() + 1,
                UsuarioID = usuarioId,
                DocumentoID = documentoId,
                PuedeComentar = puedeComentar,
                PuedeEditar = puedeEditar
            });
        }

        // =====================================================================
        // Test 1: Index con usuario en sesion retorna borradores
        // =====================================================================
        [TestMethod]
        public void Index_UsuarioEnSesion_RetornaBorradores()
        {
            // Arrange
            var doc = CrearDocumentoBorrador(1, "Doc Borrador");
            AgregarColaborador(usuarioPrueba.UsuarioID, 1, true, false);

            var controller = CrearControllerConSesion(usuarioPrueba);

            // Act
            var result = controller.Index() as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            var modelo = result.Model as List<Documento>;
            Assert.IsNotNull(modelo);
            Assert.AreEqual(1, modelo.Count);
            Assert.AreEqual("Doc Borrador", modelo[0].TituloDoc);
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
        // Test 3: Colaborar con usuario designado retorna View
        // =====================================================================
        [TestMethod]
        public void Colaborar_UsuarioDesignado_RetornaView()
        {
            // Arrange
            var doc = CrearDocumentoBorrador(10, "Doc Colaborar");
            AgregarColaborador(usuarioPrueba.UsuarioID, 10, true, true);

            // Agregar una entrada de bitacora para el historial
            bitacoras.Add(new Bitacora
            {
                BitacoraID = 1,
                UsuarioID = usuarioPrueba.UsuarioID,
                Modulo = "Colaboración",
                TipoAccion = "Comentario",
                Descripcion = "Doc #10 - Doc Colaborar: comentario de prueba",
                FechaHora = DateTime.Now
            });

            var controller = CrearControllerConSesion(usuarioPrueba);

            // Act
            var result = controller.Colaborar(10) as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            var modelo = result.Model as Documento;
            Assert.IsNotNull(modelo);
            Assert.AreEqual(10, modelo.DocumentoID);
            Assert.AreEqual("Doc Colaborar", modelo.TituloDoc);
        }

        // =====================================================================
        // Test 4: Colaborar con usuario no designado redirige a Index
        // =====================================================================
        [TestMethod]
        public void Colaborar_UsuarioNoDesignado_RedirigeAIndex()
        {
            // Arrange
            var doc = CrearDocumentoBorrador(10, "Doc Restringido");
            // No se agrega colaborador para el usuario de prueba

            var controller = CrearControllerConSesion(usuarioPrueba);

            // Act
            var result = controller.Colaborar(10);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            var redirect = (RedirectToRouteResult)result;
            Assert.AreEqual("Index", redirect.RouteValues["action"]);
        }

        // =====================================================================
        // Test 5: GuardarComentario con permiso retorna ok
        // =====================================================================
        [TestMethod]
        public void GuardarComentario_ConPermiso_RetornaOk()
        {
            // Arrange
            var doc = CrearDocumentoBorrador(20, "Doc Comentario");
            AgregarColaborador(usuarioPrueba.UsuarioID, 20, true, false);

            var controller = CrearControllerConSesion(usuarioPrueba);

            // Act
            var result = controller.GuardarComentario(20, "Este es un comentario") as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            var data = result.Data;
            var okProp = data.GetType().GetProperty("ok");
            Assert.IsNotNull(okProp);
            Assert.IsTrue((bool)okProp.GetValue(data));
        }

        // =====================================================================
        // Test 6: GuardarComentario sin permiso retorna false
        // =====================================================================
        [TestMethod]
        public void GuardarComentario_SinPermiso_RetornaFalse()
        {
            // Arrange
            var doc = CrearDocumentoBorrador(20, "Doc Sin Permiso Comentar");
            AgregarColaborador(usuarioPrueba.UsuarioID, 20, false, false);

            var controller = CrearControllerConSesion(usuarioPrueba);

            // Act
            var result = controller.GuardarComentario(20, "Intento de comentario") as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            var data = result.Data;
            var okProp = data.GetType().GetProperty("ok");
            Assert.IsNotNull(okProp);
            Assert.IsFalse((bool)okProp.GetValue(data));
        }

        // =====================================================================
        // Test 7: GuardarComentario con comentario vacio retorna error
        // =====================================================================
        [TestMethod]
        public void GuardarComentario_ComentarioVacio_RetornaError()
        {
            // Arrange
            var doc = CrearDocumentoBorrador(20, "Doc Vacio");
            AgregarColaborador(usuarioPrueba.UsuarioID, 20, true, false);

            var controller = CrearControllerConSesion(usuarioPrueba);

            // Act
            var result = controller.GuardarComentario(20, "") as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            var data = result.Data;
            var okProp = data.GetType().GetProperty("ok");
            Assert.IsNotNull(okProp);
            Assert.IsFalse((bool)okProp.GetValue(data));

            var mensajeProp = data.GetType().GetProperty("mensaje");
            Assert.IsNotNull(mensajeProp);
            var mensaje = (string)mensajeProp.GetValue(data);
            Assert.IsTrue(mensaje.Contains("vac"));
        }

        // =====================================================================
        // Test 8: GuardarEdicion con permiso actualiza documento
        // =====================================================================
        [TestMethod]
        public void GuardarEdicion_ConPermiso_ActualizaDocumento()
        {
            // Arrange
            var doc = CrearDocumentoBorrador(30, "Doc Editable");
            AgregarColaborador(usuarioPrueba.UsuarioID, 30, false, true);

            var controller = CrearControllerConSesion(usuarioPrueba);

            // Act
            var result = controller.GuardarEdicion(30, "Nuevo contenido editado") as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            var data = result.Data;
            var okProp = data.GetType().GetProperty("ok");
            Assert.IsNotNull(okProp);
            Assert.IsTrue((bool)okProp.GetValue(data));

            // Verificar que el documento fue actualizado
            var docActualizado = documentos.FirstOrDefault(d => d.DocumentoID == 30);
            Assert.IsNotNull(docActualizado);
            Assert.AreEqual("Nuevo contenido editado", docActualizado.CuerpoDoc);
            Assert.IsNotNull(docActualizado.FechaModificacion);

            // Verificar que SaveChanges fue invocado
            mockContext.Verify(c => c.SaveChanges(), Times.AtLeastOnce());
        }

        // =====================================================================
        // Test 9: GuardarEdicion sin permiso retorna false
        // =====================================================================
        [TestMethod]
        public void GuardarEdicion_SinPermiso_RetornaFalse()
        {
            // Arrange
            var doc = CrearDocumentoBorrador(30, "Doc No Editable");
            AgregarColaborador(usuarioPrueba.UsuarioID, 30, true, false); // PuedeEditar = false

            var controller = CrearControllerConSesion(usuarioPrueba);

            // Act
            var result = controller.GuardarEdicion(30, "Intento de edicion") as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            var data = result.Data;
            var okProp = data.GetType().GetProperty("ok");
            Assert.IsNotNull(okProp);
            Assert.IsFalse((bool)okProp.GetValue(data));

            // Verificar que el documento NO fue modificado
            var docOriginal = documentos.FirstOrDefault(d => d.DocumentoID == 30);
            Assert.AreEqual("Contenido inicial", docOriginal.CuerpoDoc);
        }

        // =====================================================================
        // Test 10: DespacharDocumento valido cambia estado
        // =====================================================================
        [TestMethod]
        public void DespacharDocumento_Valido_CambiaEstado()
        {
            // Arrange
            var doc = CrearDocumentoBorrador(40, "Doc Despachar");
            AgregarColaborador(usuarioPrueba.UsuarioID, 40, true, true);

            var controller = CrearControllerConSesion(usuarioPrueba);

            // Act
            var result = controller.DespacharDocumento(40) as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            var data = result.Data;
            var okProp = data.GetType().GetProperty("ok");
            Assert.IsNotNull(okProp);
            Assert.IsTrue((bool)okProp.GetValue(data));

            // Verificar que el estado del documento cambio a Despachado
            var docDespachado = documentos.FirstOrDefault(d => d.DocumentoID == 40);
            Assert.IsNotNull(docDespachado);
            Assert.AreEqual(estadoDespachado.EstadoDocID, docDespachado.EstadoDocID);
            Assert.IsNotNull(docDespachado.FechaModificacion);

            // Verificar que SaveChanges fue invocado
            mockContext.Verify(c => c.SaveChanges(), Times.AtLeastOnce());
        }

        // =====================================================================
        // Test 11: ObtenerHistorial retorna lista ordenada
        // =====================================================================
        [TestMethod]
        public void ObtenerHistorial_RetornaListaOrdenada()
        {
            // Arrange
            bitacoras.Add(new Bitacora
            {
                BitacoraID = 1,
                UsuarioID = 1,
                Modulo = "Colaboración",
                TipoAccion = "Comentario",
                Descripcion = "Doc #50 - Doc Hist: comentario antiguo",
                FechaHora = new DateTime(2025, 1, 1, 10, 0, 0)
            });
            bitacoras.Add(new Bitacora
            {
                BitacoraID = 2,
                UsuarioID = 1,
                Modulo = "Colaboración",
                TipoAccion = "Edicion",
                Descripcion = "Doc #50 - Doc Hist: edicion reciente",
                FechaHora = new DateTime(2025, 6, 15, 14, 30, 0)
            });
            bitacoras.Add(new Bitacora
            {
                BitacoraID = 3,
                UsuarioID = 1,
                Modulo = "Colaboración",
                TipoAccion = "Comentario",
                Descripcion = "Doc #99 - Otro doc: no debe aparecer",
                FechaHora = new DateTime(2025, 3, 1, 8, 0, 0)
            });

            var controller = CrearControllerConSesion(usuarioPrueba);

            // Act
            var result = controller.ObtenerHistorial(50) as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            var data = result.Data as System.Collections.IList;
            Assert.IsNotNull(data);
            Assert.AreEqual(2, data.Count);

            // El primer elemento debe ser el mas reciente (2025-06-15)
            var primerElemento = data[0];
            var tipoAccionProp = primerElemento.GetType().GetProperty("TipoAccion");
            Assert.AreEqual("Edicion", tipoAccionProp.GetValue(primerElemento));
        }

        // =====================================================================
        // Test 12: Service - PuedeComentar retorna true
        // =====================================================================
        [TestMethod]
        public void Service_PuedeComentar_RetornaTrue()
        {
            // Arrange
            AgregarColaborador(usuarioPrueba.UsuarioID, 60, true, false);

            var service = new ColaboracionService(mockContext.Object);

            // Act
            var resultado = service.PuedeComentar(usuarioPrueba.UsuarioID, 60);

            // Assert
            Assert.IsTrue(resultado);
        }

        // =====================================================================
        // Test 13: Service - PuedeEditar retorna false sin permiso
        // =====================================================================
        [TestMethod]
        public void Service_PuedeEditar_RetornaFalse_SinPermiso()
        {
            // Arrange
            AgregarColaborador(usuarioPrueba.UsuarioID, 70, true, false); // PuedeEditar = false

            var service = new ColaboracionService(mockContext.Object);

            // Act
            var resultado = service.PuedeEditar(usuarioPrueba.UsuarioID, 70);

            // Assert
            Assert.IsFalse(resultado);
        }
    }
}
