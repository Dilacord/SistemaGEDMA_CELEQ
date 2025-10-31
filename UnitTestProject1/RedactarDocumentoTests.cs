using GEDMA.Controllers;
using GEDMA.Models;
using Moq;
using NUnit.Framework;
using System.IO;
using System.Web;
using System.Web.Mvc;
using UnitTestProject1.Helpers;


namespace UnitTestProject1
{
    public class RedactarDocumentoTests
    {
        private RedactarDocumentoController controller;
        private Mock<HttpSessionStateBase> mockSession;
        private Mock<TempDataDictionary> mockTempData;

        [SetUp]
        public void SetUp()
        {
            controller = new RedactarDocumentoController();

            // Mock de sesión
            mockSession = new Mock<HttpSessionStateBase>();
            controller.ControllerContext = new ControllerContext();
            controller.ControllerContext.HttpContext = new Mock<HttpContextBase>().Object;
            Mock.Get(controller.ControllerContext.HttpContext).Setup(ctx => ctx.Session).Returns(mockSession.Object);

            // TempData
            controller.TempData = new TempDataDictionary();
        }

        // -------------------------
        // Index()
        // -------------------------
        [Test]
        public void Index_UsuarioEnSesion_RetornaView()
        {
            var usuario = new Usuario() { UsuarioID = 1 };
            mockSession.Setup(s => s["Usuario"]).Returns(usuario);

            var result = controller.Index() as ViewResult;

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void Index_SinUsuario_RedireccionaALogin()
        {
            mockSession.Setup(s => s["Usuario"]).Returns(null);

            var result = controller.Index() as RedirectToRouteResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.RouteValues["action"], Is.EqualTo("Login"));
            Assert.That(result.RouteValues["controller"], Is.EqualTo("Autenticacion"));
        }

        // -------------------------
        // Redactar()
        // -------------------------
        [Test]
        public void Redactar_RetornaViewConViewBag()
        {
            // Usamos controller testable
            var controllerTest = new RedactarDocumentoControllerTestable();

            // Mock del Server
            var mockServer = new Mock<HttpServerUtilityBase>();
            mockServer.Setup(s => s.MapPath(It.IsAny<string>())).Returns(Path.GetTempPath());

            var mockHttpContext = new Mock<HttpContextBase>();
            mockHttpContext.Setup(ctx => ctx.Server).Returns(mockServer.Object);

            controllerTest.ControllerContext = new ControllerContext
            {
                HttpContext = mockHttpContext.Object
            };

            // Act
            var result = controllerTest.Redactar() as ViewResult;

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.ViewData.Model, Is.InstanceOf<RedactarDocumento>());
            Assert.That(result.ViewBag.Machotes, Is.Not.Null);
            Assert.That(result.ViewBag.Tipos, Is.Not.Null);
        }

        // -------------------------
        // GuardarDocumento()
        // -------------------------
        [Test]
        public void GuardarDocumento_ArchivoValido_EjecutaSinError()
        {
            var usuario = new Usuario() { UsuarioID = 1 };
            mockSession.Setup(s => s["usuario"]).Returns(usuario);

            var documento = new RedactarDocumento()
            {
                TituloDoc = "Prueba",
                CuerpoDoc = "Texto de prueba",
                TipoDocumento = 1,
                Archivo = MockArchivo("archivo.docx", 100)
            };

            JsonResult resultado = null;
            Assert.DoesNotThrow(() =>
            {
                resultado = controller.GuardarDocumento(documento) as JsonResult;
            });

            Assert.That(resultado, Is.Not.Null);
        }

        [Test]
        public void GuardarDocumento_ArchivoNulo_EjecutaSinError()
        {
            var usuario = new Usuario() { UsuarioID = 1 };
            mockSession.Setup(s => s["usuario"]).Returns(usuario);

            var documento = new RedactarDocumento()
            {
                TituloDoc = "Prueba",
                CuerpoDoc = "Texto",
                TipoDocumento = 1,
                Archivo = null
            };

            JsonResult resultado = null;
            Assert.DoesNotThrow(() =>
            {
                resultado = controller.GuardarDocumento(documento) as JsonResult;
            });

            Assert.That(resultado, Is.Not.Null);
        }

        // -------------------------
        // Descargar()
        // -------------------------
        [Test]
        public void Descargar_ArchivoNoExiste_RetornaHttpNotFound()
        {
            // Mock del Server
            var mockServer = new Mock<HttpServerUtilityBase>();
            mockServer.Setup(s => s.MapPath(It.IsAny<string>()))
                      .Returns<string>(s => "C:\\ruta_falsa\\" + Path.GetFileName(s));

            var mockHttpContext = new Mock<HttpContextBase>();
            mockHttpContext.Setup(ctx => ctx.Server).Returns(mockServer.Object);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = mockHttpContext.Object
            };

            // Act
            var result = controller.Descargar("archivo_inexistente.doc") as HttpNotFoundResult;

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusDescription, Is.EqualTo("El archivo no existe."));
        }

        [Test]
        public void Descargar_ArchivoExistente_EjecutaSinError()
        {
            // Mock del Server
            var mockServer = new Mock<HttpServerUtilityBase>();
            mockServer.Setup(s => s.MapPath(It.IsAny<string>()))
                      .Returns<string>(s => Path.Combine(Path.GetTempPath(), Path.GetFileName(s)));

            var mockHttpContext = new Mock<HttpContextBase>();
            mockHttpContext.Setup(ctx => ctx.Server).Returns(mockServer.Object);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = mockHttpContext.Object
            };

            // Para evitar FileNotFoundException, también se puede crear un archivo temporal
            string tempFile = Path.Combine(Path.GetTempPath(), "archivo.pdf");
            File.WriteAllBytes(tempFile, new byte[10]); // archivo pequeño simulado

            // Act & Assert
            Assert.DoesNotThrow(() =>
            {
                var result = controller.Descargar("archivo.pdf") as FilePathResult;
                Assert.That(result, Is.Not.Null);
                Assert.That(result.FileName, Is.EqualTo(tempFile));
            });

            // Limpiar
            File.Delete(tempFile);
        }

        // -------------------------
        // ObtengaDocumentosPorUsuario()
        // -------------------------
        [Test]
        public void ObtengaDocumentosPorUsuario_UsuarioEnSesion_EjecutaSinError()
        {
            var usuario = new Usuario() { UsuarioID = 1 };
            mockSession.Setup(s => s["usuario"]).Returns(usuario);

            JsonResult resultado = null;
            Assert.DoesNotThrow(() =>
            {
                resultado = controller.ObtengaDocumentosPorUsuario() as JsonResult;
            });

            Assert.That(resultado, Is.Not.Null);
        }

        [Test]
        public void ObtengaDocumentosPorUsuario_SinUsuario_EjecutaSinError()
        {
            mockSession.Setup(s => s["usuario"]).Returns(null);

            JsonResult resultado = null;
            Assert.DoesNotThrow(() =>
            {
                resultado = controller.ObtengaDocumentosPorUsuario() as JsonResult;
            });

            Assert.That(resultado, Is.Not.Null);
        }

        private HttpPostedFileBase MockArchivo(string nombre, int length)
        {
            var mockFile = new Mock<HttpPostedFileBase>();
            mockFile.Setup(f => f.FileName).Returns(nombre);
            mockFile.Setup(f => f.ContentLength).Returns(length);
            mockFile.Setup(f => f.InputStream).Returns(new MemoryStream(new byte[length]));
            return mockFile.Object;
        }
        //private Mock<BDGEDMAEntities> _mockDb;
        //private RedactarDocumentoController _controller;
        //private Mock<HttpSessionStateBase> _mockSession;
        //private Mock<HttpPostedFileBase> _mockArchivo;


        //[SetUp]
        //public void Setup()
        //{
        //    // Simular la base de datos
        //    var estados = new List<EstadoDocumento>
        //    {
        //        new EstadoDocumento { EstadoDocID = 1, NomEstado = "Borrador" }
        //    }.AsQueryable();

        //    var mockEstados = new Mock<System.Data.Entity.DbSet<EstadoDocumento>>();
        //    mockEstados.As<IQueryable<EstadoDocumento>>().Setup(m => m.Provider).Returns(estados.Provider);
        //    mockEstados.As<IQueryable<EstadoDocumento>>().Setup(m => m.Expression).Returns(estados.Expression);
        //    mockEstados.As<IQueryable<EstadoDocumento>>().Setup(m => m.ElementType).Returns(estados.ElementType);
        //    mockEstados.As<IQueryable<EstadoDocumento>>().Setup(m => m.GetEnumerator()).Returns(estados.GetEnumerator());

        //    var mockDocumentos = new Mock<System.Data.Entity.DbSet<Documento>>();

        //    _mockDb = new Mock<BDGEDMAEntities>();
        //    _mockDb.Object.EstadoDocumento = mockEstados.Object;
        //    _mockDb.Object.Documento = mockDocumentos.Object;
        //    _mockDb.Setup(db => db.SaveChanges()).Returns(1);

        //    // Simular la sesión
        //    _mockSession = new Mock<HttpSessionStateBase>();
        //    _mockSession.Setup(s => s["usuario"]).Returns(new Usuario { UsuarioID = 123 });

        //    // Crear el controlador
        //    _controller = new RedactarDocumentoController();

        //    var mockHttpContext = new Mock<HttpContextBase>();
        //    mockHttpContext.Setup(c => c.Session).Returns(_mockSession.Object);

        //    _controller.ControllerContext = new ControllerContext
        //    {
        //        HttpContext = mockHttpContext.Object
        //    };


        //    // Inyectar la BD simulada
        //    typeof(RedactarDocumentoController)
        //        .GetField("db", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
        //        .SetValue(_controller, _mockDb.Object);
        //}

        //[Test]
        //public void GuardarDocumento_ArchivoValido_RetornaJsonTrue()
        //{
        //    // Arrange
        //    byte[] datos = new byte[] { 1, 2, 3, 4 };
        //    var stream = new MemoryStream(datos);

        //    _mockArchivo = new Mock<HttpPostedFileBase>();
        //    _mockArchivo.Setup(f => f.InputStream).Returns(stream);
        //    _mockArchivo.Setup(f => f.ContentLength).Returns(datos.Length);
        //    _mockArchivo.Setup(f => f.FileName).Returns("Plantilla.docx");

        //    var documento = new RedactarDocumento
        //    {
        //        Archivo = _mockArchivo.Object,
        //        TituloDoc = "Documento de prueba",
        //        CuerpoDoc = "Contenido del documento",
        //        TipoDocumento = 1
        //    };

        //    // Act
        //    var resultado = _controller.GuardarDocumento(documento) as JsonResult;

        //    // Assert
        //    Assert.That(resultado, Is.Not.Null);
        //    Assert.That(resultado.Data, Is.EqualTo(true));
        //}

        //[Test]
        //public void GuardarDocumento_ArchivoNulo_RetornaJsonFalse()
        //{
        //    // Arrange
        //    var documento = new RedactarDocumento
        //    {
        //        Archivo = null,
        //        TituloDoc = "Documento sin archivo",
        //        CuerpoDoc = "Contenido",
        //        TipoDocumento = 1
        //    };

        //    // Act
        //    var resultado = _controller.GuardarDocumento(documento) as JsonResult;

        //    // Assert
        //    Assert.That(resultado, Is.Not.Null);
        //    Assert.That(resultado.Data, Is.EqualTo(false));
        //}
    }
}

