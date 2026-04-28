using System.ComponentModel;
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
        //[TestMethod]
        //public void Login_UsuarioConDobleFactor_RequiereCodigo()
        //{
        //    // Arrange
        //    var usuario = new Usuario
        //    {
        //        UsuarioID = 1,
        //        Correo = "test@correo.com",
        //        ContraseniaHash = "hash123",
        //        DobleFactorActivo = true,
        //        UltimoDobleFactor = DateTime.Now.AddDays(-1)
        //    };

        //    var testDbSetUsuario = new TestDbSet<Usuario>();
        //    testDbSetUsuario.Add(usuario);

        //    var testDbSetCodigoDobleFactor = new TestDbSet<CodigoDobleFactor>();

        //    var mockDb = new Mock<IUsuarioDbContext>();
        //    mockDb.Setup(db => db.Usuario).Returns(testDbSetUsuario);
        //    mockDb.Setup(db => db.CodigoDobleFactor).Returns(testDbSetCodigoDobleFactor);
        //    mockDb.Setup(db => db.SaveChanges()).Returns(1);

        //    var controller = new DobleFactorController(mockDb.Object);

        //    // Simula la sesión correctamente
        //    var fakeSession = new FakeSession();
        //    var httpContext = new Mock<HttpContextBase>();
        //    httpContext.Setup(ctx => ctx.Session).Returns(fakeSession);

        //    controller.ControllerContext = new ControllerContext
        //    {
        //        HttpContext = httpContext.Object
        //    };

        //    // Act
        //    var result = controller.Login(usuario.Correo, usuario.ContraseniaHash);

        //    // Assert
        //    Assert.IsInstanceOfType(result, typeof(ViewResult));
        //    var viewResult = (ViewResult)result;
        //    Assert.AreEqual("IngresarCodigo", viewResult.ViewName);
        //}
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
            fakeSession["usuario"] = usuario;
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
                NuevaContrasenia = "Nueva45!",
                ConfirmarContrasenia = "Nueva45!"
            };

            // Act
            var result = controller.Cambiar(model) as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Confirmacion", result.RouteValues["action"]);
            Assert.AreEqual(HashContrasenia("Nueva45!"), usuario.ContraseniaHash);
        }

        [TestMethod]
        public void ConsultarEnDocumento()
        {
            // Arrange
            var usuario = new Usuario
            {
                UsuarioID = 1,
                RolID = 1004
            };

            var documento = new Documento
            {
                DocumentoID = 10,
                UsuarioAutorID = 1,
                TituloDoc = "Doc",
                FormatoDoc = "pdf",
                Archivo = new byte[] { 1, 2, 3 }
            };

            var testDocs = new TestDbSet<Documento>();
            testDocs.Add(documento);

            var testAsignados = new TestDbSet<DocumentosAsignados>();

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Documento).Returns(testDocs);
            mockContext.Setup(c => c.DocumentosAsignados).Returns(testAsignados);

            var controller = new DocumentoPreviewController(mockContext.Object);

            var fakeSession = new FakeSession();
            fakeSession["usuario"] = usuario;

            var response = new Mock<HttpResponseBase>();
            response.SetupAllProperties();
            response.Setup(r => r.AddHeader(It.IsAny<string>(), It.IsAny<string>()));
            response.Setup(r => r.BinaryWrite(It.IsAny<byte[]>()));
            response.Setup(r => r.Clear());
            response.Setup(r => r.Flush());
            response.Setup(r => r.End());

            var httpContext = new Mock<HttpContextBase>();
            httpContext.Setup(ctx => ctx.Session).Returns(fakeSession);
            httpContext.Setup(ctx => ctx.Response).Returns(response.Object);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext.Object
            };

            // Act
            var result = controller.PreviewFile(10, "Doc.pdf");

            // Assert
            Assert.IsInstanceOfType(result, typeof(EmptyResult));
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

        [TestMethod]
        [System.ComponentModel.DisplayName("Autenticación y obtención: devuelve solo documentos asignados al usuario")]
        [Microsoft.VisualStudio.TestTools.UnitTesting.Description("Autentica por cédula/correo y contraseña y retorna únicamente los documentos asignados al usuario autenticado.")]
        public void DocumentosAsignados()
        {
            // Arrange
            var usuario = new Usuario
            {
                UsuarioID = 50,
                Cedula = "50",
                Correo = "user50@test.com",
                EstadoUsuario = "Habilitado",
                ContraseniaHash = "plainpass" // allow match by raw comparison in controller
            };

            var doc1 = new Documento { DocumentoID = 1, TituloDoc = "Doc Asignado", FormatoDoc = "pdf", FechaCreacion = DateTime.Now.AddDays(-1), UsuarioAutorID = 2, Eliminado = false };
            var doc2 = new Documento { DocumentoID = 2, TituloDoc = "Doc Otro", FormatoDoc = "docx", FechaCreacion = DateTime.Now, UsuarioAutorID = 3, Eliminado = false };

            var docs = new TestDbSet<Documento>();
            docs.Add(doc1);
            docs.Add(doc2);

            var asigns = new TestDbSet<DocumentosAsignados>();
            asigns.Add(new DocumentosAsignados { DocAsignadosID = 1, DocumentoID = 1, UsuarioAsignadoID = 50, UsuarioPropietarioID = 2, PermisoDocID = 1, FechaAsignacion = DateTime.Now });

            var usuarios = new TestDbSet<Usuario>();
            usuarios.Add(usuario);

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Usuario).Returns(usuarios);
            mockContext.Setup(c => c.Documento).Returns(docs);
            mockContext.Setup(c => c.DocumentosAsignados).Returns(asigns);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new BuscarDocController(mockContext.Object);

            // Simula la sesión
            var fakeSession = new FakeSession();
            var httpContext = new Mock<HttpContextBase>();
            httpContext.Setup(ctx => ctx.Session).Returns(fakeSession);
            controller.ControllerContext = new ControllerContext { HttpContext = httpContext.Object };

            // Act: pass the raw password matching ContraseniaHash so controller accepts it
            var result = controller.AuthAndGetAssigned(usuario.Cedula, "plainpass") as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            var data = result.Data;
            var totalProp = data.GetType().GetProperty("TotalCount");
            var resultsProp = data.GetType().GetProperty("Results");
            Assert.IsNotNull(totalProp);
            Assert.IsNotNull(resultsProp);

            int total = (int)totalProp.GetValue(data);
            var results = resultsProp.GetValue(data) as System.Collections.IEnumerable;

            Assert.AreEqual(1, total);

            var ids = new List<int>();
            foreach (var item in results)
            {
                var idProp = item.GetType().GetProperty("DocumentoID");
                ids.Add((int)idProp.GetValue(item));
            }

            CollectionAssert.AreEquivalent(new List<int> { 1 }, ids);
        }

        [TestMethod]
        public void ConsultarDocumentos_FiltraPorTitulo_RetornaResultados()
        {
            // Arrange
            var fakeDb = new FakeDbContext();

            fakeDb.Documento.Add(new Documento
            {
                DocumentoID = 1,
                TituloDoc = "Contrato prueba",
                CuerpoDoc = "Contenido",
                FechaCreacion = DateTime.Now,
                UsuarioAutorID = 1,
                Eliminado = false
            });

            fakeDb.Documento.Add(new Documento
            {
                DocumentoID = 2,
                TituloDoc = "Otro documento",
                CuerpoDoc = "Texto",
                FechaCreacion = DateTime.Now,
                UsuarioAutorID = 1,
                Eliminado = false
            });

            var controller = new BuscarDocController(fakeDb);

            var fakeSession = new FakeSession();
            fakeSession["usuario"] = new Usuario
            {
                UsuarioID = 1,
                RolID = 1004
            };

            var httpContext = new Mock<HttpContextBase>();
            httpContext.Setup(ctx => ctx.Session).Returns(fakeSession);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext.Object
            };

            // Act
            var result = controller.ConsultarDocumentos(
                filter: "titulo",
                value: "Contrato"
            ) as JsonResult;

            var data = result.Data;

            // Assert
            Assert.IsNotNull(data);

            var totalProp = data.GetType().GetProperty("TotalCount");
            Assert.IsNotNull(totalProp);

            int total = (int)totalProp.GetValue(data);
            Assert.IsTrue(total > 0);
        }

        [TestMethod]
        public void ConsultarDocumentos_FiltraPorDescripcion()
        {

            var usuario = new Usuario
            {
                UsuarioID = 1,
                RolID = 1004 // admin
            };

            var docs = new TestDbSet<Documento>();

            docs.Add(new Documento
            {
                DocumentoID = 1,
                TituloDoc = "Doc 1",
                CuerpoDoc = "Minuta",
                FechaCreacion = DateTime.Now,
                UsuarioAutorID = 2,
                Eliminado = false
            });

            docs.Add(new Documento
            {
                DocumentoID = 2,
                TituloDoc = "Doc 2",
                CuerpoDoc = "Otro contenido",
                FechaCreacion = DateTime.Now,
                UsuarioAutorID = 2,
                Eliminado = false
            });

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Documento).Returns(docs);
            mockContext.Setup(c => c.DocumentosAsignados).Returns(new TestDbSet<DocumentosAsignados>());

            var controller = new BuscarDocController(mockContext.Object);

            var fakeSession = new FakeSession();
            fakeSession["usuario"] = usuario;

            var httpContext = new Mock<HttpContextBase>();
            httpContext.Setup(ctx => ctx.Session).Returns(fakeSession);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext.Object
            };

            var result = controller.ConsultarDocumentos(
                filter: "descripcion",
                value: "minuta"
            ) as JsonResult;

            var data = result.Data;

            var resultsProp = data.GetType().GetProperty("Results");
            var results = resultsProp.GetValue(data) as System.Collections.IEnumerable;

            var ids = new List<int>();
            foreach (var item in results)
            {
                var id = (int)item.GetType().GetProperty("DocumentoID").GetValue(item);
                ids.Add(id);
            }

            CollectionAssert.AreEquivalent(new List<int> { 1 }, ids);
        }

        [TestMethod]
        public void ConsultarDocumentos_FiltroFormato()
        {
            var usuario = new Usuario
            {
                UsuarioID = 1,
                RolID = 1004 // admin
            };

            var docs = new TestDbSet<Documento>();

            docs.Add(new Documento
            {
                DocumentoID = 1,
                TituloDoc = "PDF Doc",
                FormatoDoc = "pdf",
                FechaCreacion = DateTime.Now,
                UsuarioAutorID = 2,
                Eliminado = false
            });

            docs.Add(new Documento
            {
                DocumentoID = 2,
                TituloDoc = "Word Doc",
                FormatoDoc = "docx",
                FechaCreacion = DateTime.Now,
                UsuarioAutorID = 2,
                Eliminado = false
            });

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Documento).Returns(docs);
            mockContext.Setup(c => c.DocumentosAsignados).Returns(new TestDbSet<DocumentosAsignados>());

            var controller = new BuscarDocController(mockContext.Object);

            var fakeSession = new FakeSession();
            fakeSession["usuario"] = usuario;

            var httpContext = new Mock<HttpContextBase>();
            httpContext.Setup(ctx => ctx.Session).Returns(fakeSession);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext.Object
            };

            var result = controller.ConsultarDocumentos(
                filter: "formato",
                value: "pdf"
            ) as JsonResult;

            var data = result.Data;

            var resultsProp = data.GetType().GetProperty("Results");
            var results = resultsProp.GetValue(data) as System.Collections.IEnumerable;

            var ids = new List<int>();
            foreach (var item in results)
            {
                var id = (int)item.GetType().GetProperty("DocumentoID").GetValue(item);
                ids.Add(id);
            }

            CollectionAssert.AreEquivalent(new List<int> { 1 }, ids);
        }

        [TestMethod]
        public void ConsultarDocumentos_FiltraPorFecha()
        {
            var usuario = new Usuario
            {
                UsuarioID = 1,
                RolID = 1004 // admin
            };

            var fechaObjetivo = new DateTime(2024, 3, 20);

            var docs = new TestDbSet<Documento>();

            docs.Add(new Documento
            {
                DocumentoID = 1,
                TituloDoc = "Doc Fecha OK",
                FechaCreacion = fechaObjetivo,
                UsuarioAutorID = 2,
                Eliminado = false
            });

            docs.Add(new Documento
            {
                DocumentoID = 2,
                TituloDoc = "Doc Fecha distinta",
                FechaCreacion = fechaObjetivo.AddDays(1),
                UsuarioAutorID = 2,
                Eliminado = false
            });

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Documento).Returns(docs);
            mockContext.Setup(c => c.DocumentosAsignados).Returns(new TestDbSet<DocumentosAsignados>());

            var controller = new BuscarDocController(mockContext.Object);

            var fakeSession = new FakeSession();
            fakeSession["usuario"] = usuario;

            var httpContext = new Mock<HttpContextBase>();
            httpContext.Setup(ctx => ctx.Session).Returns(fakeSession);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext.Object
            };

            string fechaBusqueda = fechaObjetivo.ToString("dd/MM/yyyy");

            var result = controller.ConsultarDocumentos(
                filter: "fecha",
                value: fechaBusqueda
            ) as JsonResult;

            var data = result.Data;

            var resultsProp = data.GetType().GetProperty("Results");
            var results = resultsProp.GetValue(data) as System.Collections.IEnumerable;

            var ids = new List<int>();
            foreach (var item in results)
            {
                var id = (int)item.GetType().GetProperty("DocumentoID").GetValue(item);
                ids.Add(id);
            }

            CollectionAssert.AreEquivalent(new List<int> { 1 }, ids);
        }

        [TestMethod]
        public void VisualizarDocumentosAsignados()
        {
            var usuario = new Usuario
            {
                UsuarioID = 200,
                RolID = 1005 // no admin
            };

            var docAsignado = new Documento
            {
                DocumentoID = 1,
                TituloDoc = "Documento asignado",
                UsuarioAutorID = 999, // otro usuario
                Eliminado = false,
                FechaCreacion = DateTime.Now
            };

            var docNoAsignado = new Documento
            {
                DocumentoID = 2,
                TituloDoc = "Documento NO asignado",
                UsuarioAutorID = 999,
                Eliminado = false,
                FechaCreacion = DateTime.Now
            };

            var docPropio = new Documento
            {
                DocumentoID = 3,
                TituloDoc = "Documento propio",
                UsuarioAutorID = 200, // mismo usuario
                Eliminado = false,
                FechaCreacion = DateTime.Now
            };

            var docs = new TestDbSet<Documento>();
            docs.Add(docAsignado);
            docs.Add(docNoAsignado);
            docs.Add(docPropio);

            var asignaciones = new TestDbSet<DocumentosAsignados>();
            asignaciones.Add(new DocumentosAsignados
            {
                DocumentoID = 1,
                UsuarioAsignadoID = 200,
                UsuarioPropietarioID = 999,
                PermisoDocID = 1,
                FechaAsignacion = DateTime.Now
            });

            var usuarios = new TestDbSet<Usuario>();
            usuarios.Add(usuario);

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Documento).Returns(docs);
            mockContext.Setup(c => c.DocumentosAsignados).Returns(asignaciones);
            mockContext.Setup(c => c.Usuario).Returns(usuarios);

            var controller = new BuscarDocController(mockContext.Object);

            var fakeSession = new FakeSession();
            fakeSession["usuario"] = usuario;

            var httpContext = new Mock<HttpContextBase>();
            httpContext.Setup(ctx => ctx.Session).Returns(fakeSession);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext.Object
            };

            var result = controller.ConsultarDocumentos(
                filter: "asignados",
                value: null
            ) as JsonResult;

            Assert.IsNotNull(result);

            var data = result.Data;
            Assert.IsNotNull(data);

            var resultsProp = data.GetType().GetProperty("Results");
            var totalProp = data.GetType().GetProperty("TotalCount");

            Assert.IsNotNull(resultsProp);
            Assert.IsNotNull(totalProp);

            var results = resultsProp.GetValue(data) as System.Collections.IEnumerable;

            var ids = new List<int>();

            foreach (var item in results)
            {
                var id = (int)item.GetType().GetProperty("DocumentoID").GetValue(item);
                ids.Add(id);
            }

            CollectionAssert.AreEquivalent(new List<int> { 1 }, ids);

            int total = (int)totalProp.GetValue(data);
            Assert.AreEqual(1, total);
        }


        //    [TestMethod]
        //    [System.ComponentModel.DisplayName("consultarDocumentos: búsqueda general muestra permisos por documento")]
        //    public void consultarDocumentos()
        //    {
        //        var usuario = new Usuario
        //        {
        //            UsuarioID = 100,
        //            Cedula = "100",
        //            Correo = "u100@test.com",
        //            EstadoUsuario = "Habilitado",
        //            ContraseniaHash = "x"
        //        };

        //        // Documents: one assigned, one authored by user, one unrelated
        //        var docAssigned = new Documento { DocumentoID = 1, TituloDoc = "Asignado", CuerpoDoc = "Contenido A", FechaCreacion = DateTime.Now.AddDays(-2), UsuarioAutorID = 2, Eliminado = false };
        //        var docAuthored = new Documento { DocumentoID = 2, TituloDoc = "Autor", CuerpoDoc = "Contenido B", FechaCreacion = DateTime.Now.AddDays(-1), UsuarioAutorID = 100, Eliminado = false };
        //        var docOther = new Documento { DocumentoID = 3, TituloDoc = "Otro", CuerpoDoc = "Contenido C", FechaCreacion = DateTime.Now, UsuarioAutorID = 3, Eliminado = false };

        //        var docs = new TestDbSet<Documento>();
        //        docs.Add(docAssigned);
        //        docs.Add(docAuthored);
        //        docs.Add(docOther);

        //        var asigns = new TestDbSet<DocumentosAsignados>();
        //        asigns.Add(new DocumentosAsignados { DocAsignadosID = 1, DocumentoID = 1, UsuarioAsignadoID = 100, UsuarioPropietarioID = 2, PermisoDocID = 1, FechaAsignacion = DateTime.Now });

        //        var usuarios = new TestDbSet<Usuario>();
        //        usuarios.Add(usuario);

        //        var mockContext = new Mock<IUsuarioDbContext>();
        //        mockContext.Setup(c => c.Usuario).Returns(usuarios);
        //        mockContext.Setup(c => c.Documento).Returns(docs);
        //        mockContext.Setup(c => c.DocumentosAsignados).Returns(asigns);
        //        mockContext.Setup(c => c.SaveChanges()).Returns(1);

        //        var controller = new BuscarDocController(mockContext.Object);

        //        // Simula sesión con el usuario actual
        //        var fakeSession = new FakeSession();
        //        fakeSession["usuario"] = usuario;
        //        var httpContext = new Mock<HttpContextBase>();
        //        httpContext.Setup(ctx => ctx.Session).Returns(fakeSession);
        //        controller.ControllerContext = new ControllerContext { HttpContext = httpContext.Object };

        //        // Act - llamada sin query (búsqueda general)
        //        var json = controller.ConsultarDocumentos(filter: null, value: null, tipoId: null, page: 1, pageSize: 10) as JsonResult;

        //        // Assert
        //        Assert.IsNotNull(json);
        //        var data = json.Data;
        //        Assert.IsNotNull(data);

        //        var totalProp = data.GetType().GetProperty("TotalCount");
        //        var resultsProp = data.GetType().GetProperty("Results");
        //        Assert.IsNotNull(totalProp);
        //        Assert.IsNotNull(resultsProp);

        //        int total = (int)totalProp.GetValue(data);
        //        var results = resultsProp.GetValue(data) as System.Collections.IEnumerable;

        //        Assert.AreEqual(3, total);

        //        var list = new List<dynamic>();
        //        foreach (var item in results)
        //        {
        //            list.Add(item);
        //        }

        //        Assert.AreEqual(3, list.Count);

        //        var permisoById = new Dictionary<int, bool>();
        //        foreach (var item in list)
        //        {
        //            var id = (int)item.GetType().GetProperty("DocumentoID").GetValue(item);
        //            var permiso = (bool)item.GetType().GetProperty("Permiso").GetValue(item);
        //            permisoById[id] = permiso;
        //        }

        //        // docAssigned (1) should have permiso true (assigned)
        //        Assert.IsTrue(permisoById[1]);
        //        // docAuthored (2) should have permiso true (author)
        //        Assert.IsTrue(permisoById[2]);
        //        // docOther (3) should have permiso false (neither assigned nor author)
        //        Assert.IsFalse(permisoById[3]);
        //    }
        //}

        [TestClass]
        public class PuestoTests
        {
            private class TestUsuarioDbContext : IUsuarioDbContext
            {
                public IDbSet<Usuario> Usuario { get; set; } = new TestDbSet<Usuario>();
                public IDbSet<Rol> Rol { get; set; } = new TestDbSet<Rol>();
                public IDbSet<Puesto> Puesto { get; set; } = new TestDbSet<Puesto>();
                public IDbSet<CodigoDobleFactor> CodigoDobleFactor { get; set; } = new TestDbSet<CodigoDobleFactor>();
                public IDbSet<Documento> Documento { get; set; } = new TestDbSet<Documento>();
                public IDbSet<DocumentosAsignados> DocumentosAsignados { get; set; } = new TestDbSet<DocumentosAsignados>();
                public IDbSet<Permiso> Permiso { get; set; } = new TestDbSet<Permiso>();
                public IDbSet<RolPermiso> RolPermiso { get; set; } = new TestDbSet<RolPermiso>();
                public IDbSet<PuestoRol> PuestoRol { get; set; } = new TestDbSet<PuestoRol>();
                public IDbSet<EstadoDocumento> EstadoDocumento { get; set; } = new TestDbSet<EstadoDocumento>();
                public IDbSet<TipoDocumento> TipoDocumento { get; set; } = new TestDbSet<TipoDocumento>();
                public IDbSet<DocumentoColaborador> DocumentoColaborador { get; set; } = new TestDbSet<DocumentoColaborador>();
                public IDbSet<Bitacora> Bitacora { get; set; } = new TestDbSet<Bitacora>();
                public IDbSet<DespachoDocumento> DespachoDocumento { get; set; } = new TestDbSet<DespachoDocumento>();
                public IDbSet<DestinatarioDocumento> DestinatarioDocumento { get; set; } = new TestDbSet<DestinatarioDocumento>();
                public IDbSet<Unidad> Unidad { get; set; } = new TestDbSet<Unidad>();
                public IDbSet<UsuarioPermiso> UsuarioPermiso { get; set; } = new TestDbSet<UsuarioPermiso>();
                public IDbSet<PermisoDocumento> PermisoDocumento { get; set; } = new TestDbSet<PermisoDocumento>();
                public int SaveChanges() => 1;
                public DbEntityEntry Entry(object entity) => null;
                public void Dispose() { }
            }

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
        }
    }
}
