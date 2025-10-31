using GEDMA.Controllers;
using GEDMA.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data.Common.CommandTrees.ExpressionBuilder;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace UnitTestProject1
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void EditarUsuario()
        {
            // Arrange
            var testUser = new Usuario
            {
                UsuarioID = 2012,
                RolID = 1004,
                DobleFactorActivo = true,
                TipoUsuario = "Interno",
                Rol = new Rol { RolID = 1004, NombreRol = "Administrador" },
                Puesto = new Puesto { PuestoID = 1, NomPuesto = "TI" },
                CorreoMostrar = "admin@test.com",
                EstadoUsuario = "Activo",
                UltimoDobleFactor = DateTime.Now,
                ContraseniaHash = "Admin123!",
                FechaUltiCamContra = DateTime.Now,
                TipoEntidad = "Física",
                PuestoID = 6
            };

            var testDbSet = new TestDbSet<Usuario>();
            testDbSet.Add(testUser);

            var testDbSetRol = new TestDbSet<Rol>();
            testDbSetRol.Add(new Rol { RolID = 1004, NombreRol = "Administrador" });

            var testDbSetPuesto = new TestDbSet<Puesto>();
            testDbSetPuesto.Add(new Puesto { PuestoID = 1, NomPuesto = "TI" });

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Usuario).Returns(testDbSet);
            mockContext.Setup(c => c.Rol).Returns(testDbSetRol);
            mockContext.Setup(c => c.Puesto).Returns(testDbSetPuesto);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new UsuarioController(mockContext.Object);

            var fakeSession = new FakeSession();
            fakeSession["UsuarioID"] = 2012;
            fakeSession["usuario"] = testUser;

            var httpContext = new Mock<HttpContextBase>();
            httpContext.Setup(ctx => ctx.Session).Returns(fakeSession);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext.Object
            };

            var model = new UsuarioEditarViewModel
            {
                UsuarioID = 2012,
                NomCompleto = "Admin Test",
                Cedula = "123456789",
                Correo = "admin@test.com",
                Telefono = 5551234,
                Direccion = "Test Address",
                RolID = 1004,
                PuestoID = 1,
                Contrasenia = "Admin123!"
            };

            var result = controller.EditarUsuario(model);

            var usuarioEditado = testDbSet.FirstOrDefault(u => u.UsuarioID == 2012);

            Console.WriteLine(usuarioEditado.NomCompleto);
            Console.WriteLine(usuarioEditado.Correo);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            Assert.AreEqual("Admin Test", usuarioEditado.NomCompleto);
            Assert.AreEqual("admin@test.com", usuarioEditado.Correo);

            var redirect = (RedirectToRouteResult)result;

            Assert.AreEqual("ListaUsuarios", redirect.RouteValues["action"]);
            Assert.AreEqual("Usuario", redirect.RouteValues["controller"]);
        }

        [TestMethod]
        public void ActualizarEstado_ActivaUsuario_ConfirmaAccion()
        {
            // Arrange
            var usuario = new Usuario
            {
                UsuarioID = 10,
                NomCompleto = "Prueba Usuario",
                EstadoUsuario = "Inhabilitado"
            };
            var testDbSet = new TestDbSet<Usuario>();
            testDbSet.Add(usuario);

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Usuario).Returns(testDbSet);
            mockContext.Setup(c => c.Entry(It.IsAny<Usuario>())).Returns((Usuario u) => null);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new UsuarioController(mockContext.Object);

            // Act
            var result = controller.ActualizarEstado(10, "Activar");

            // Assert
            Assert.IsInstanceOfType(result, typeof(JsonResult));
            Assert.AreEqual("Habilitado", usuario.EstadoUsuario);
        }

        [TestMethod]
        public void ActualizarEstado_InhabilitaUsuario_ConfirmaAccion()
        {
            // Arrange
            var usuario = new Usuario
            {
                UsuarioID = 11,
                NomCompleto = "Usuario Inhabilitar",
                EstadoUsuario = "Habilitado"
            };
            var testDbSet = new TestDbSet<Usuario>();
            testDbSet.Add(usuario);

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Usuario).Returns(testDbSet);
            mockContext.Setup(c => c.Entry(It.IsAny<Usuario>())).Returns((Usuario u) => null);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new UsuarioController(mockContext.Object);

            // Act
            var result = controller.ActualizarEstado(11, "Inhabilitar");

            // Assert
            Assert.IsInstanceOfType(result, typeof(JsonResult));
            Assert.AreEqual("Inhabilitado", usuario.EstadoUsuario);
        }
        [TestMethod]
        public void EliminarConfirmado_EliminaUsuario_ConfirmaAccion()
        {
            // Arrange
            var usuario = new Usuario
            {
                UsuarioID = 12,
                NomCompleto = "Usuario Duplicado"
            };
            var testDbSet = new TestDbSet<Usuario>();
            testDbSet.Add(usuario);

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Usuario).Returns(testDbSet);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new UsuarioController(mockContext.Object);

            // Act
            var result = controller.EliminarConfirmado(12);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            Assert.IsNull(testDbSet.FirstOrDefault(u => u.UsuarioID == 12));
        }
        [TestMethod]
        public void CrearUsuario_CreaUsuarioConRolYUnidad()
        {
            // Arrange
            var testDbSetUsuario = new TestDbSet<Usuario>();
            var testDbSetRol = new TestDbSet<Rol>();
            var testDbSetPuesto = new TestDbSet<Puesto>();

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Usuario).Returns(testDbSetUsuario);
            mockContext.Setup(c => c.Rol).Returns(testDbSetRol);
            mockContext.Setup(c => c.Puesto).Returns(testDbSetPuesto);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new UsuarioController(mockContext.Object);

            var nuevoUsuario = new Usuario
            {
                NomCompleto = "Carlos CELEQ",
                Cedula = "123456789",
                Correo = "carlos@celeq.com",
                RolID = 1004, // Asigna el rol
                PuestoID = 6, // Asigna la unidad/puesto
                EstadoUsuario = "Activo"
            };

            // Act
            var result = controller.Crear(nuevoUsuario);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            Assert.AreEqual(1, testDbSetUsuario.Count());
            var usuarioCreado = testDbSetUsuario.First();
            Assert.AreEqual("Carlos CELEQ", usuarioCreado.NomCompleto);
            Assert.AreEqual(1004, usuarioCreado.RolID);
            Assert.AreEqual(6, usuarioCreado.PuestoID);
        }
        [TestMethod]
        public void EditarUsuario_ActualizaDatosYPermisos()
        {
            // Arrange
            var usuarioActual = new Usuario
            {
                UsuarioID = 2012, // Usuario administrador simulado
                RolID = 1004,
                DobleFactorActivo = true,
                TipoUsuario = "Interno"
            };

            var usuario = new Usuario
            {
                UsuarioID = 20,
                NomCompleto = "Ana CELEQ",
                Cedula = "987654321",
                Correo = "ana@celeq.com",
                RolID = 1004,
                PuestoID = 6,
                EstadoUsuario = "Activo",
                DobleFactorActivo = true,
                TipoUsuario = "Interno"
            };

            var testDbSet = new TestDbSet<Usuario>();
            testDbSet.Add(usuarioActual); // Agrega el usuario actual
            testDbSet.Add(usuario);

            // Agregar roles y puestos que el controlador valida
            var testDbSetRol = new TestDbSet<Rol>();
            testDbSetRol.Add(new Rol { RolID = 1004, NombreRol = "Administrador" });
            testDbSetRol.Add(new Rol { RolID = 1005, NombreRol = "NuevoRol" }); // rol objetivo del test

            var testDbSetPuesto = new TestDbSet<Puesto>();
            testDbSetPuesto.Add(new Puesto { PuestoID = 6, NomPuesto = "TI" });
            testDbSetPuesto.Add(new Puesto { PuestoID = 7, NomPuesto = "NuevaUnidad" }); // puesto objetivo del test

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Usuario).Returns(testDbSet);
            mockContext.Setup(c => c.Rol).Returns(testDbSetRol);
            mockContext.Setup(c => c.Puesto).Returns(testDbSetPuesto);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new UsuarioController(mockContext.Object);

            // Simula la sesión: el controlador lee Session["usuario"] (obj Usuario)
            var fakeSession = new FakeSession();
            fakeSession["UsuarioID"] = 2012;
            fakeSession["usuario"] = usuarioActual; // <- importante: evita NullReferenceException

            var httpContext = new Mock<HttpContextBase>();
            httpContext.Setup(ctx => ctx.Session).Returns(fakeSession);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext.Object
            };

            var model = new UsuarioEditarViewModel
            {
                UsuarioID = 20,
                NomCompleto = "Ana Actualizada",
                Cedula = "987654321",
                Correo = "ana@celeq.com",
                RolID = 1005, // Nuevo rol
                PuestoID = 7, // Nuevo puesto/unidad
                Telefono = 5550000,
                Direccion = "Nueva dirección"
            };

            // Act
            var result = controller.EditarUsuario(model);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            var usuarioEditado = testDbSet.First(u => u.UsuarioID == 20);
            Assert.AreEqual("Ana Actualizada", usuarioEditado.NomCompleto);
            Assert.AreEqual(1005, usuarioEditado.RolID);
            Assert.AreEqual(7, usuarioEditado.PuestoID);
        }

        [TestMethod]
        public void AsignarPermiso_UsuarioRecibePermiso()
        {
            // Arrange
            var usuario = new Usuario { UsuarioID = 30, NomCompleto = "Permiso Test" };
            var permiso = new UsuarioPermiso { UsuarioPermisoID = 1, UsuarioID = 30 };
            var testDbSetUsuario = new TestDbSet<Usuario>();
            var testDbSetPermiso = new TestDbSet<UsuarioPermiso>();
            testDbSetUsuario.Add(usuario);

            // Simula asignación de permiso
            usuario.UsuarioPermiso = new List<UsuarioPermiso> { permiso };

            // Assert
            Assert.AreEqual(1, usuario.UsuarioPermiso.Count);
            Assert.AreEqual(1, usuario.UsuarioPermiso.First().UsuarioPermisoID);
        }

        [TestMethod]
        public void RegistrarUsuario()
        {
            // Arrange
            var testDbSetUsuario = new TestDbSet<Usuario>();
            var testDbSetRol = new TestDbSet<Rol>();
            var testDbSetPuesto = new TestDbSet<Puesto>();

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Usuario).Returns(testDbSetUsuario);
            mockContext.Setup(c => c.Rol).Returns(testDbSetRol);
            mockContext.Setup(c => c.Puesto).Returns(testDbSetPuesto);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new UsuarioController(mockContext.Object);

            var nuevoUsuario = new Usuario
            {
                NomCompleto = "Prueba Registro",
                Cedula = "123456789",
                Correo = "registro@correo.com",
                RolID = 1004,
                PuestoID = 6
            };

            // Act
            var result = controller.Registrar(nuevoUsuario);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            Assert.AreEqual(1, testDbSetUsuario.Count());
            var usuarioRegistrado = testDbSetUsuario.First();
            Assert.AreEqual("Prueba Registro", usuarioRegistrado.NomCompleto);
            Assert.AreEqual("registro@correo.com", usuarioRegistrado.Correo);
            Assert.AreEqual(1004, usuarioRegistrado.RolID);
            Assert.AreEqual(6, usuarioRegistrado.PuestoID);
        }
        [TestMethod]
        public void Login_UsuarioConDobleFactor_RequiereCodigo()
        {
            // Arrange
            var usuario = new Usuario
            {
                UsuarioID = 1,
                Correo = "test@correo.com",
                ContraseniaHash = "hash123",
                DobleFactorActivo = true,
                UltimoDobleFactor = DateTime.Now.AddDays(-1)
            };

            var testDbSetUsuario = new TestDbSet<Usuario>();
            testDbSetUsuario.Add(usuario);

            var testDbSetCodigoDobleFactor = new TestDbSet<CodigoDobleFactor>();

            var mockDb = new Mock<IUsuarioDbContext>();
            mockDb.Setup(db => db.Usuario).Returns(testDbSetUsuario);
            mockDb.Setup(db => db.CodigoDobleFactor).Returns(testDbSetCodigoDobleFactor);
            mockDb.Setup(db => db.SaveChanges()).Returns(1);

            var controller = new DobleFactorController(mockDb.Object);

            // Simula la sesión correctamente
            var fakeSession = new FakeSession();
            var httpContext = new Mock<HttpContextBase>();
            httpContext.Setup(ctx => ctx.Session).Returns(fakeSession);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext.Object
            };

            // Act
            var result = controller.Login(usuario.Correo, usuario.ContraseniaHash);

            // Assert
            Assert.IsInstanceOfType(result, typeof(ViewResult));
            var viewResult = (ViewResult)result;
            Assert.AreEqual("IngresarCodigo", viewResult.ViewName);
        }
        [TestMethod]
        public void CambiarContrasenia_UsuarioAutenticado_ActualizaContrasenia()
        {
            // Arrange
            var usuario = new Usuario
            {
                UsuarioID = 1,
                ContraseniaHash = HashContrasenia("actual123"),
                FechaUltiCamContra = DateTime.Now.AddMonths(-1)
            };
            var testDbSetUsuario = new TestDbSet<Usuario>();
            testDbSetUsuario.Add(usuario);

            var mockDb = new Mock<IUsuarioDbContext>();
            mockDb.Setup(db => db.Usuario).Returns(testDbSetUsuario);
            mockDb.Setup(db => db.SaveChanges()).Returns(1);

            var controller = new PassRenovController(mockDb.Object);
            //var controller = new PassRenovController();
            // Simula la sesión con el usuario autenticado
            var fakeSession = new FakeSession();
            fakeSession["UsuarioID"] = 1;
            var httpContext = new Mock<HttpContextBase>();
            httpContext.Setup(ctx => ctx.Session).Returns(fakeSession);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext.Object
            };

            // Modelo con contraseñas correctas
            var model = new PassRenovController.CambioContraseniaViewModel
            {
                ContraseniaActual = "actual123",
                NuevaContrasenia = "nueva456",
                ConfirmarContrasenia = "nueva456"
            };

            // Act
            var result = controller.Cambiar(model) as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Confirmacion", result.RouteValues["action"]);
            Assert.AreEqual(HashContrasenia("nueva456"), usuario.ContraseniaHash);
        }

        // Helper para hashear la contraseña igual que el controlador
        private string HashContrasenia(string contrasenia)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(contrasenia));
                return Convert.ToBase64String(bytes);
            }
        }


    }

    // Implementación de sesión falsa
    public class FakeSession : HttpSessionStateBase
    {
        private readonly Dictionary<string, object> _sessionDictionary = new Dictionary<string, object>();

        public override object this[string name]
        {
            get => _sessionDictionary.TryGetValue(name, out var value) ? value : null;
            set => _sessionDictionary[name] = value;
        }
    }

    [TestClass]
    public class PuestoTests
    {
        private class TestUsuarioDbContext : IUsuarioDbContext
        {
            public IDbSet<Usuario> Usuario { get; set; } = new TestDbSet<Usuario>();
            public IDbSet<Rol> Rol { get; set; } = new TestDbSet<Rol>();
            public IDbSet<Puesto> Puesto { get; set; } = new TestDbSet<Puesto>();
            public IDbSet<CodigoDobleFactor> CodigoDobleFactor { get; set; } = new TestDbSet<CodigoDobleFactor>(); // <-- AGREGAR ESTA LÍNEA
            public int SaveChanges() => 1;
            public DbEntityEntry Entry(object entity) => null;
            public void Dispose() { }
        }

        //[TestMethod]
        //public void AgregarPuesto_DeberiaAgregarCorrectamente()
        //{
        //    // Arrange
        //    var context = new TestUsuarioDbContext();
        //    var nuevoPuesto = new Puesto { PuestoID = 1, NomPuesto = "Analista", DescrPuesto = "Analiza procesos" };

        //    // Act
        //    context.Puesto.Add(nuevoPuesto);
        //    var resultado = context.Puesto.Find(1);

        //    // Assert
        //    Assert.IsNotNull(resultado);
        //    Assert.AreEqual("Analista", resultado.NomPuesto);
        //}

        [TestMethod]
        public void GestionarPuestos()
        {
            // Arrange
            var puestos = new List<Puesto>
    {
        new Puesto { PuestoID = 6, NomPuesto = "Administrador", DescrPuesto = "Puesto de administración general" }
    };

            var testDbSetPuesto = new TestDbSet<Puesto>();
            puestos.ForEach(p => testDbSetPuesto.Add(p));

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Puesto).Returns(testDbSetPuesto);
            mockContext.Setup(c => c.Rol).Returns(new TestDbSet<Rol>());

            var controller = new GEDMA.Controllers.UsuarioController(mockContext.Object);

            // Act
            var result = controller.Registrar() as ViewResult;

            // Assert
            var puestosEnViewBag = result.ViewBag.Puestos as List<Puesto>;
            Assert.IsNotNull(puestosEnViewBag);
            Assert.AreEqual(1, puestosEnViewBag.Count);
            Assert.AreEqual("Administrador", puestosEnViewBag[0].NomPuesto);
        }
       
        //[TestMethod]
        //public void ActualizarEstado_ActivaUsuario_ConfirmaAccion()
        //{
        //    // Arrange
        //    var usuario = new Usuario
        //    {
        //        UsuarioID = 10,
        //        NomCompleto = "Prueba Usuario",
        //        EstadoUsuario = "Inhabilitado"
        //    };
        //    var testDbSet = new TestDbSet<Usuario>();
        //    testDbSet.Add(usuario);

        //    var mockContext = new Mock<IUsuarioDbContext>();
        //    mockContext.Setup(c => c.Usuario).Returns(testDbSet);
        //    mockContext.Setup(c => c.Entry(It.IsAny<Usuario>())).Returns((Usuario u) => null);
        //    mockContext.Setup(c => c.SaveChanges()).Returns(1);

        //    var controller = new UsuarioController(mockContext.Object);

        //    // Act
        //    var result = controller.ActualizarEstado(10, "Activar");

        //    // Assert
        //    Assert.IsInstanceOfType(result, typeof(JsonResult));
        //    Assert.AreEqual("Habilitado", usuario.EstadoUsuario);
        //}

        //[TestMethod]
        //public void ActualizarEstado_InhabilitaUsuario_ConfirmaAccion()
        //{
        //    // Arrange
        //    var usuario = new Usuario
        //    {
        //        UsuarioID = 11,
        //        NomCompleto = "Usuario Inhabilitar",
        //        EstadoUsuario = "Habilitado"
        //    };
        //    var testDbSet = new TestDbSet<Usuario>();
        //    testDbSet.Add(usuario);

        //    var mockContext = new Mock<IUsuarioDbContext>();
        //    mockContext.Setup(c => c.Usuario).Returns(testDbSet);
        //    mockContext.Setup(c => c.Entry(It.IsAny<Usuario>())).Returns((Usuario u) => null);
        //    mockContext.Setup(c => c.SaveChanges()).Returns(1);

        //    var controller = new UsuarioController(mockContext.Object);

        //    // Act
        //    var result = controller.ActualizarEstado(11, "Inhabilitar");

        //    // Assert
        //    Assert.IsInstanceOfType(result, typeof(JsonResult));
        //    Assert.AreEqual("Inhabilitado", usuario.EstadoUsuario);
        //}


        //*****
        //[TestMethod]
        //public void EliminarConfirmado_EliminaUsuario_ConfirmaAccion()
        //{
        //    // Arrange
        //    var usuario = new Usuario
        //    {
        //        UsuarioID = 12,
        //        NomCompleto = "Usuario Duplicado"
        //    };
        //    var testDbSet = new TestDbSet<Usuario>();
        //    testDbSet.Add(usuario);

        //    var mockContext = new Mock<IUsuarioDbContext>();
        //    mockContext.Setup(c => c.Usuario).Returns(testDbSet);
        //    mockContext.Setup(c => c.SaveChanges()).Returns(1);

        //    var controller = new UsuarioController(mockContext.Object);

        //    // Act
        //    var result = controller.EliminarConfirmado(12);

        //    // Assert
        //    Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
        //    Assert.IsNull(testDbSet.FirstOrDefault(u => u.UsuarioID == 12));
        //}
        //[TestMethod]
        //public void CrearUsuario_CreaUsuarioConRolYUnidad()
        //{
        //    // Arrange
        //    var testDbSetUsuario = new TestDbSet<Usuario>();
        //    var testDbSetRol = new TestDbSet<Rol>();
        //    var testDbSetPuesto = new TestDbSet<Puesto>();

        //    var mockContext = new Mock<IUsuarioDbContext>();
        //    mockContext.Setup(c => c.Usuario).Returns(testDbSetUsuario);
        //    mockContext.Setup(c => c.Rol).Returns(testDbSetRol);
        //    mockContext.Setup(c => c.Puesto).Returns(testDbSetPuesto);
        //    mockContext.Setup(c => c.SaveChanges()).Returns(1);

        //    var controller = new UsuarioController(mockContext.Object);

        //    var nuevoUsuario = new Usuario
        //    {
        //        NomCompleto = "Carlos CELEQ",
        //        Cedula = 123456789,
        //        Correo = "carlos@celeq.com",
        //        RolID = 1004, // Asigna el rol
        //        PuestoID = 6, // Asigna la unidad/puesto
        //        EstadoUsuario = "Activo"
        //    };

        //    // Act
        //    var result = controller.Crear(nuevoUsuario);

        //    // Assert
        //    Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
        //    Assert.AreEqual(1, testDbSetUsuario.Count());
        //    var usuarioCreado = testDbSetUsuario.First();
        //    Assert.AreEqual("Carlos CELEQ", usuarioCreado.NomCompleto);
        //    Assert.AreEqual(1004, usuarioCreado.RolID);
        //    Assert.AreEqual(6, usuarioCreado.PuestoID);
        //}
        //[TestMethod]
        //public void EditarUsuario_ActualizaDatosYPermisos()
        //{
        //    // Arrange
        //    var usuarioActual = new Usuario
        //    {
        //        UsuarioID = 2012, // Usuario administrador simulado
        //        RolID = 1004,
        //        DobleFactorActivo = true,
        //        TipoUsuario = "Interno"
        //    };

        //    var usuario = new Usuario
        //    {
        //        UsuarioID = 20,
        //        NomCompleto = "Ana CELEQ",
        //        Cedula = 987654321,
        //        Correo = "ana@celeq.com",
        //        RolID = 1004,
        //        PuestoID = 6,
        //        EstadoUsuario = "Activo",
        //        DobleFactorActivo = true,
        //        TipoUsuario = "Interno"
        //    };

        //    var testDbSet = new TestDbSet<Usuario>();
        //    testDbSet.Add(usuarioActual); // Agrega el usuario actual
        //    testDbSet.Add(usuario);

        //    var mockContext = new Mock<IUsuarioDbContext>();
        //    mockContext.Setup(c => c.Usuario).Returns(testDbSet);
        //    mockContext.Setup(c => c.SaveChanges()).Returns(1);

        //    var controller = new UsuarioController(mockContext.Object);

        //    // Simula la sesión
        //    var fakeSession = new FakeSession();
        //    fakeSession["UsuarioID"] = 2012;

        //    var httpContext = new Mock<HttpContextBase>();
        //    httpContext.Setup(ctx => ctx.Session).Returns(fakeSession);

        //    controller.ControllerContext = new ControllerContext
        //    {
        //        HttpContext = httpContext.Object
        //    };

        //    var model = new UsuarioEditarViewModel
        //    {
        //        UsuarioID = 20,
        //        NomCompleto = "Ana Actualizada",
        //        Cedula = 987654321,
        //        Correo = "ana@celeq.com",
        //        RolID = 1005, // Nuevo rol
        //        PuestoID = 7, // Nuevo puesto/unidad
        //        Telefono = 5550000,
        //        Direccion = "Nueva dirección"
        //    };

        //    // Act
        //    var result = controller.EditarUsuario(model);

        //    // Assert
        //    Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
        //    var usuarioEditado = testDbSet.First(u => u.UsuarioID == 20);
        //    Assert.AreEqual("Ana Actualizada", usuarioEditado.NomCompleto);
        //    Assert.AreEqual(1005, usuarioEditado.RolID);
        //    Assert.AreEqual(7, usuarioEditado.PuestoID);
        //}

        //[TestMethod]
        //public void AsignarPermiso_UsuarioRecibePermiso()
        //{
        //    // Arrange
        //    var usuario = new Usuario { UsuarioID = 30, NomCompleto = "Permiso Test" };
        //    var permiso = new UsuarioPermiso { UsuarioPermisoID = 1, UsuarioID = 30 };
        //    var testDbSetUsuario = new TestDbSet<Usuario>();
        //    var testDbSetPermiso = new TestDbSet<UsuarioPermiso>();
        //    testDbSetUsuario.Add(usuario);

        //    // Simula asignación de permiso
        //    usuario.UsuarioPermiso = new List<UsuarioPermiso> { permiso };

        //    // Assert
        //    Assert.AreEqual(1, usuario.UsuarioPermiso.Count);
        //    Assert.AreEqual(1, usuario.UsuarioPermiso.First().UsuarioPermisoID);
        //}

        //[TestMethod]
        //public void Registrar_Post_Usuario_RegistroExitoso()
        //{
        //    // Arrange
        //    var testDbSetUsuario = new TestDbSet<Usuario>();
        //    var testDbSetRol = new TestDbSet<Rol>();
        //    var testDbSetPuesto = new TestDbSet<Puesto>();

        //    var mockContext = new Mock<IUsuarioDbContext>();
        //    mockContext.Setup(c => c.Usuario).Returns(testDbSetUsuario);
        //    mockContext.Setup(c => c.Rol).Returns(testDbSetRol);
        //    mockContext.Setup(c => c.Puesto).Returns(testDbSetPuesto);
        //    mockContext.Setup(c => c.SaveChanges()).Returns(1);

        //    var controller = new UsuarioController(mockContext.Object);

        //    var nuevoUsuario = new Usuario
        //    {
        //        NomCompleto = "Prueba Registro",
        //        Cedula = 123456789,
        //        Correo = "registro@correo.com",
        //        RolID = 1004,
        //        PuestoID = 6
        //    };

        //    // Act
        //    var result = controller.Registrar(nuevoUsuario);

        //    // Assert
        //    Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
        //    Assert.AreEqual(1, testDbSetUsuario.Count());
        //    var usuarioRegistrado = testDbSetUsuario.First();
        //    Assert.AreEqual("Prueba Registro", usuarioRegistrado.NomCompleto);
        //    Assert.AreEqual("registro@correo.com", usuarioRegistrado.Correo);
        //    Assert.AreEqual(1004, usuarioRegistrado.RolID);
        //    Assert.AreEqual(6, usuarioRegistrado.PuestoID);
        //}
    }


}
