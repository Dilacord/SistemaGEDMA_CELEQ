using GEDMA.Controllers;
using GEDMA.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace UnitTestProject1
{
    [TestClass]
    public class AutenticacionTests
    {
        // Helper to hash passwords the same way as the controller (SHA256 -> Base64)
        private string HashSHA256(string text)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(text));
                return Convert.ToBase64String(bytes);
            }
        }

        /// <summary>
        /// Creates a standard mock context with the necessary DbSets for AutenticacionController.
        /// </summary>
        private Mock<IUsuarioDbContext> CrearMockContext(
            TestDbSet<Usuario> usuarios,
            TestDbSet<Puesto> puestos = null,
            TestDbSet<PuestoRol> puestoRoles = null,
            TestDbSet<RolPermiso> rolPermisos = null,
            TestDbSet<Permiso> permisos = null,
            TestDbSet<CodigoDobleFactor> codigosDobleFactor = null)
        {
            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Usuario).Returns(usuarios);
            mockContext.Setup(c => c.Puesto).Returns(puestos ?? new TestDbSet<Puesto>());
            mockContext.Setup(c => c.PuestoRol).Returns(puestoRoles ?? new TestDbSet<PuestoRol>());
            mockContext.Setup(c => c.RolPermiso).Returns(rolPermisos ?? new TestDbSet<RolPermiso>());
            mockContext.Setup(c => c.Permiso).Returns(permisos ?? new TestDbSet<Permiso>());
            mockContext.Setup(c => c.CodigoDobleFactor).Returns(codigosDobleFactor ?? new TestDbSet<CodigoDobleFactor>());
            mockContext.Setup(c => c.SaveChanges()).Returns(1);
            return mockContext;
        }

        /// <summary>
        /// Sets up a controller with a fake session and HTTP context.
        /// Returns the FakeSession for inspection.
        /// </summary>
        private FakeSession ConfigurarControllerContext(Controller controller)
        {
            var fakeSession = new FakeSession();
            var httpContext = new Mock<HttpContextBase>();
            httpContext.Setup(ctx => ctx.Session).Returns(fakeSession);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext.Object
            };
            return fakeSession;
        }

        /// <summary>
        /// Creates the standard test data used by several login tests:
        /// a user with hashed password, puesto, puestoRol, rolPermiso, and permiso records.
        /// Returns a tuple with the user password in plain text.
        /// </summary>
        private (TestDbSet<Usuario> usuarios, TestDbSet<Puesto> puestos, TestDbSet<PuestoRol> puestoRoles,
                 TestDbSet<RolPermiso> rolPermisos, TestDbSet<Permiso> permisos, Usuario usuario, string passwordPlain)
            CrearDatosLoginValido(DateTime ultimoDobleFactor)
        {
            string passwordPlain = "MiPass123!";
            string passwordHash = HashSHA256(passwordPlain);

            var usuario = new Usuario
            {
                UsuarioID = 1,
                Cedula = "123456789",
                Correo = "test@correo.com",
                ContraseniaHash = passwordHash,
                EstadoUsuario = "Habilitado",
                PuestoID = 10,
                RolID = 100,
                UltimoDobleFactor = ultimoDobleFactor
            };

            var usuarios = new TestDbSet<Usuario>();
            usuarios.Add(usuario);

            var puestos = new TestDbSet<Puesto>();
            puestos.Add(new Puesto { PuestoID = 10, NomPuesto = "TI" });

            var puestoRoles = new TestDbSet<PuestoRol>();
            puestoRoles.Add(new PuestoRol { PuestoRolID = 1, PuestoID = 10, RolID = 100 });

            var rolPermisos = new TestDbSet<RolPermiso>();
            rolPermisos.Add(new RolPermiso { RolPermisoID = 1, RolID = 100, PermisoID = 200 });

            var permisos = new TestDbSet<Permiso>();
            permisos.Add(new Permiso { PermisoID = 200, NomPermiso = "VerDocumentos" });

            return (usuarios, puestos, puestoRoles, rolPermisos, permisos, usuario, passwordPlain);
        }

        // ==========================================
        // Test 1: Login con credenciales validas redirige a Home
        // ==========================================
        //[TestMethod]
        //public void Login_CredencialesValidas_RedirigeAHome()
        //{
        //    // Arrange - UltimoDobleFactor is recent (less than 24h ago), so 2FA is NOT required
        //    var datos = CrearDatosLoginValido(DateTime.Now);
        //    var mockContext = CrearMockContext(datos.usuarios, datos.puestos, datos.puestoRoles, datos.rolPermisos, datos.permisos);

        //    var controller = new AutenticacionController(mockContext.Object);
        //    var fakeSession = ConfigurarControllerContext(controller);

        //    var model = new Login
        //    {
        //        Usuario = "123456789",
        //        Contrasenia = datos.passwordPlain
        //    };

        //    // Act
        //    var result = controller.Login(model);

        //    // Assert
        //    Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
        //    var redirect = (RedirectToRouteResult)result;
        //    Assert.AreEqual("Index", redirect.RouteValues["action"]);
        //    Assert.AreEqual("Home", redirect.RouteValues["controller"]);

        //    // Verify session was populated
        //    Assert.IsNotNull(fakeSession["usuario"]);
        //    Assert.IsNotNull(fakeSession["permisos"]);
        //    var permisos = fakeSession["permisos"] as List<string>;
        //    Assert.IsNotNull(permisos);
        //    Assert.AreEqual(1, permisos.Count);
        //    Assert.AreEqual("VerDocumentos", permisos[0]);
        //}

        // ==========================================
        // Test 2: Login con usuario no existente muestra mensaje de error
        // ==========================================
        [TestMethod]
        public void Login_UsuarioNoExiste_MuestraMensajeError()
        {
            // Arrange - empty user set
            var usuarios = new TestDbSet<Usuario>();
            var mockContext = CrearMockContext(usuarios);

            var controller = new AutenticacionController(mockContext.Object);
            ConfigurarControllerContext(controller);

            var model = new Login
            {
                Usuario = "noexiste@correo.com",
                Contrasenia = "cualquierpass"
            };

            // Act
            var result = controller.Login(model);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            var redirect = (RedirectToRouteResult)result;
            Assert.AreEqual("Login", redirect.RouteValues["action"]);
            Assert.AreEqual("Autenticacion", redirect.RouteValues["controller"]);
            Assert.AreEqual("Usuario y/o contraseña incorrectos.", controller.TempData["Mensaje"]);
            Assert.AreEqual("warning", controller.TempData["Tipo"]);
        }

        // ==========================================
        // Test 3: Login con usuario deshabilitado muestra mensaje de error
        // ==========================================
        [TestMethod]
        public void Login_UsuarioDeshabilitado_MuestraMensajeError()
        {
            // Arrange
            var usuario = new Usuario
            {
                UsuarioID = 2,
                Cedula = "987654321",
                Correo = "disabled@correo.com",
                ContraseniaHash = HashSHA256("password"),
                EstadoUsuario = "Inhabilitado",
                PuestoID = 10,
                RolID = 100
            };

            var usuarios = new TestDbSet<Usuario>();
            usuarios.Add(usuario);
            var mockContext = CrearMockContext(usuarios);

            var controller = new AutenticacionController(mockContext.Object);
            ConfigurarControllerContext(controller);

            var model = new Login
            {
                Usuario = "987654321",
                Contrasenia = "password"
            };

            // Act
            var result = controller.Login(model);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            var redirect = (RedirectToRouteResult)result;
            Assert.AreEqual("Login", redirect.RouteValues["action"]);
            Assert.AreEqual("Usuario inhabilitado. Contacte al administrador.", controller.TempData["Mensaje"]);
            Assert.AreEqual("warning", controller.TempData["Tipo"]);
        }

        // ==========================================
        // Test 4: Login con contrasenia incorrecta muestra mensaje de error
        // ==========================================
        [TestMethod]
        public void Login_ContraseniaIncorrecta_MuestraMensajeError()
        {
            // Arrange
            var usuario = new Usuario
            {
                UsuarioID = 3,
                Cedula = "111222333",
                Correo = "user@correo.com",
                ContraseniaHash = HashSHA256("correcta123"),
                EstadoUsuario = "Habilitado",
                PuestoID = 10,
                RolID = 100
            };

            var usuarios = new TestDbSet<Usuario>();
            usuarios.Add(usuario);
            var mockContext = CrearMockContext(usuarios);

            var controller = new AutenticacionController(mockContext.Object);
            ConfigurarControllerContext(controller);

            var model = new Login
            {
                Usuario = "111222333",
                Contrasenia = "incorrecta999"
            };

            // Act
            var result = controller.Login(model);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            var redirect = (RedirectToRouteResult)result;
            Assert.AreEqual("Login", redirect.RouteValues["action"]);
            Assert.AreEqual("Usuario y/o contraseña incorrectos.", controller.TempData["Mensaje"]);
            Assert.AreEqual("warning", controller.TempData["Tipo"]);
        }

        // ==========================================
        // Test 5: Login con 2FA activo redirige a DobleFactor
        // ==========================================
        //[TestMethod]
        //public void Login_Con2FAActivo_RedirigeA2FA()
        //{
        //    // Arrange - UltimoDobleFactor is old (more than 24h), so 2FA IS required
        //    var datos = CrearDatosLoginValido(DateTime.Now.AddHours(-25));
        //    var mockContext = CrearMockContext(datos.usuarios, datos.puestos, datos.puestoRoles, datos.rolPermisos, datos.permisos);

        //    var controller = new AutenticacionController(mockContext.Object);
        //    var fakeSession = ConfigurarControllerContext(controller);

        //    var model = new Login
        //    {
        //        Usuario = "123456789",
        //        Contrasenia = datos.passwordPlain
        //    };

        //    // Act
        //    var result = controller.Login(model);

        //    // Assert
        //    Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
        //    var redirect = (RedirectToRouteResult)result;
        //    Assert.AreEqual("Index", redirect.RouteValues["action"]);
        //    Assert.AreEqual("DobleFactor", redirect.RouteValues["controller"]);

        //    // Verify session has the pending 2FA user ID
        //    Assert.AreEqual(1, fakeSession["UsuarioIDPendiente2FA"]);
        //}

        // ==========================================
        // Test 6: Logout limpia sesion y redirige
        // ==========================================
        [TestMethod]
        public void Logout_LimpiaSessionYRedirige()
        {
            // Arrange
            var usuarios = new TestDbSet<Usuario>();
            var mockContext = CrearMockContext(usuarios);

            var controller = new AutenticacionController(mockContext.Object);
            var fakeSession = ConfigurarControllerContext(controller);

            // Populate session with data
            fakeSession["usuario"] = new Usuario { UsuarioID = 1 };
            fakeSession["permisos"] = new List<string> { "VerDocumentos" };

            // Act
            var result = controller.Logout();

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            var redirect = (RedirectToRouteResult)result;
            Assert.AreEqual("Login", redirect.RouteValues["action"]);
            Assert.AreEqual("Autenticacion", redirect.RouteValues["controller"]);

            // Verify session was cleared
            Assert.IsNull(fakeSession["usuario"]);
            Assert.IsNull(fakeSession["permisos"]);
        }

        // ==========================================
        // Test 7: DobleFactor - EnviarCodigo crea un codigo
        // ==========================================
        [TestMethod]
        public void DobleFactor_EnviarCodigo_CreaCodigo()
        {
            // Arrange
            var usuario = new Usuario
            {
                UsuarioID = 5,
                Correo = "doble@correo.com",
                ContraseniaHash = HashSHA256("pass"),
                EstadoUsuario = "Habilitado",
                PuestoID = 10
            };

            var usuarios = new TestDbSet<Usuario>();
            usuarios.Add(usuario);

            var codigosDobleFactor = new TestDbSet<CodigoDobleFactor>();

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Usuario).Returns(usuarios);
            mockContext.Setup(c => c.CodigoDobleFactor).Returns(codigosDobleFactor);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new DobleFactorController(mockContext.Object);
            var fakeSession = ConfigurarControllerContext(controller);

            // Set the pending 2FA user ID in session (as AutenticacionController would)
            fakeSession["UsuarioIDPendiente2FA"] = 5;

            var model = new DobleFactor { FA = null };

            // Act - the "enviar" action creates a code and tries to send email.
            // The email send will fail in test (no SMTP), but the code should be created and saved.
            var result = controller.Index("enviar", model);

            // Assert - Code should have been added to the DbSet before the email attempt
            Assert.AreEqual(1, codigosDobleFactor.Count());
            var codigo = codigosDobleFactor.First();
            Assert.AreEqual(5, codigo.UsuarioID);
            Assert.IsFalse(codigo.Usado);
            Assert.IsNotNull(codigo.CodigoHash);
            // SaveChanges was called
            mockContext.Verify(c => c.SaveChanges(), Times.AtLeastOnce());
        }

        // ==========================================
        // Test 8: DobleFactor - VerificarCodigoValido inicia session
        // ==========================================
        [TestMethod]
        public void DobleFactor_VerificarCodigoValido_IniciaSession()
        {
            // Arrange
            string codigoPlano = "123456";
            string codigoHash = HashSHA256(codigoPlano);

            var usuario = new Usuario
            {
                UsuarioID = 6,
                Correo = "verificar@correo.com",
                ContraseniaHash = HashSHA256("pass"),
                EstadoUsuario = "Habilitado",
                PuestoID = 10,
                UltimoDobleFactor = DateTime.Now.AddDays(-2)
            };

            var usuarios = new TestDbSet<Usuario>();
            usuarios.Add(usuario);

            var codigoDobleFactor = new CodigoDobleFactor
            {
                CodDobleFactID = 1,
                UsuarioID = 6,
                CodigoHash = codigoHash,
                FechaEnvio = DateTime.Now.AddMinutes(-1), // Sent 1 minute ago (not expired)
                Usado = false
            };

            var codigosDobleFactor = new TestDbSet<CodigoDobleFactor>();
            codigosDobleFactor.Add(codigoDobleFactor);

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Usuario).Returns(usuarios);
            mockContext.Setup(c => c.CodigoDobleFactor).Returns(codigosDobleFactor);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new DobleFactorController(mockContext.Object);
            var fakeSession = ConfigurarControllerContext(controller);

            // Simulate that user came from login (AutenticacionController set these)
            fakeSession["UsuarioIDPendiente2FA"] = 6;
            fakeSession["TiempoEnvio"] = DateTime.Now.AddMinutes(-1);

            var model = new DobleFactor { FA = codigoPlano };

            // Act
            var result = controller.Index("verificar", model);

            // Assert - should redirect to Home/Index
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            var redirect = (RedirectToRouteResult)result;
            Assert.AreEqual("Index", redirect.RouteValues["action"]);
            Assert.AreEqual("Home", redirect.RouteValues["controller"]);

            // Verify the code was marked as used
            Assert.IsTrue(codigoDobleFactor.Usado);
            Assert.IsNotNull(codigoDobleFactor.FechaUso);

            // Verify session was updated: usuario set, pending 2FA cleared
            Assert.IsNotNull(fakeSession["usuario"]);
            Assert.IsNull(fakeSession["UsuarioIDPendiente2FA"]);
            Assert.IsNull(fakeSession["TiempoEnvio"]);
        }

        // ==========================================
        // Test 9: DobleFactor - Codigo expirado muestra error
        // ==========================================
        [TestMethod]
        public void DobleFactor_CodigoExpirado_MuestraError()
        {
            // Arrange
            string codigoPlano = "654321";
            string codigoHash = HashSHA256(codigoPlano);

            var usuario = new Usuario
            {
                UsuarioID = 7,
                Correo = "expirado@correo.com",
                ContraseniaHash = HashSHA256("pass"),
                EstadoUsuario = "Habilitado",
                PuestoID = 10
            };

            var usuarios = new TestDbSet<Usuario>();
            usuarios.Add(usuario);

            var codigoDobleFactor = new CodigoDobleFactor
            {
                CodDobleFactID = 2,
                UsuarioID = 7,
                CodigoHash = codigoHash,
                FechaEnvio = DateTime.Now.AddMinutes(-10), // Sent 10 minutes ago (expired, limit is 5 min)
                Usado = false
            };

            var codigosDobleFactor = new TestDbSet<CodigoDobleFactor>();
            codigosDobleFactor.Add(codigoDobleFactor);

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Usuario).Returns(usuarios);
            mockContext.Setup(c => c.CodigoDobleFactor).Returns(codigosDobleFactor);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new DobleFactorController(mockContext.Object);
            var fakeSession = ConfigurarControllerContext(controller);

            fakeSession["UsuarioIDPendiente2FA"] = 7;
            fakeSession["TiempoEnvio"] = DateTime.Now.AddMinutes(-10);

            var model = new DobleFactor { FA = codigoPlano };

            // Act
            var result = controller.Index("verificar", model);

            // Assert - should return a View (not redirect to Home)
            Assert.IsInstanceOfType(result, typeof(ViewResult));

            // The code should NOT have been marked as used
            Assert.IsFalse(codigoDobleFactor.Usado);

            // TempData should contain the expiration message
            Assert.AreEqual("El código ha expirado", controller.TempData["Mensaje"]);
            Assert.AreEqual("warning", controller.TempData["Tipo"]);
        }

        // ==========================================
        // Test 10: DobleFactor - Sin session pendiente redirige
        // ==========================================
        [TestMethod]
        public void DobleFactor_SinSessionPendiente_Redirige()
        {
            // Arrange - No UsuarioIDPendiente2FA in session
            var usuarios = new TestDbSet<Usuario>();
            var codigosDobleFactor = new TestDbSet<CodigoDobleFactor>();

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Usuario).Returns(usuarios);
            mockContext.Setup(c => c.CodigoDobleFactor).Returns(codigosDobleFactor);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new DobleFactorController(mockContext.Object);
            var fakeSession = ConfigurarControllerContext(controller);

            // Do NOT set UsuarioIDPendiente2FA - simulating direct access without login
            var model = new DobleFactor { FA = "123456" };

            // Act
            var result = controller.Index("verificar", model);

            // Assert - should redirect to Index (itself) with a warning message
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            var redirect = (RedirectToRouteResult)result;
            Assert.AreEqual("Index", redirect.RouteValues["action"]);

            Assert.AreEqual("Ya se ha verificado su inicio de sesión", controller.TempData["Mensaje"]);
            Assert.AreEqual("warning", controller.TempData["Tipo"]);
        }
    }
}
