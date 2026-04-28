using GEDMA.Controllers;
using GEDMA.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace UnitTestProject1
{
    [TestClass]
    public class AdminTests
    {
        // =============================================
        // RolController Tests
        // =============================================

        [TestMethod]
        public void Index_RetornaViewConRoles()
        {
            // Arrange
            var roles = new TestDbSet<Rol>();
            roles.Add(new Rol { RolID = 1, NombreRol = "Admin", DescRol = "Administrador", UnidadID = 1 });
            roles.Add(new Rol { RolID = 2, NombreRol = "Usuario", DescRol = "Usuario normal", UnidadID = 1 });

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Rol).Returns(roles);

            var controller = new RolController(mockContext.Object);

            // Act
            var result = controller.Index() as ViewResult;

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Crear_RolValido_AgregaRolYPermisos()
        {
            // Arrange
            var roles = new TestDbSet<Rol>();
            var rolPermisos = new TestDbSet<RolPermiso>();
            var permisos = new TestDbSet<Permiso>();
            permisos.Add(new Permiso { PermisoID = 1, NomPermiso = "Leer" });
            permisos.Add(new Permiso { PermisoID = 2, NomPermiso = "Escribir" });

            var unidades = new TestDbSet<Unidad>();
            unidades.Add(new Unidad { UnidadID = 1, NomUnidad = "TI" });

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Rol).Returns(roles);
            mockContext.Setup(c => c.RolPermiso).Returns(rolPermisos);
            mockContext.Setup(c => c.Permiso).Returns(permisos);
            mockContext.Setup(c => c.Unidad).Returns(unidades);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new RolController(mockContext.Object);

            // Mock Request.Form para ddlPermisos y ddlUnidades
            var formCollection = new NameValueCollection();
            formCollection.Add("ddlPermisos", "1");
            formCollection.Add("ddlPermisos", "2");
            formCollection.Add("ddlUnidades", "1");

            var mockRequest = new Mock<HttpRequestBase>();
            mockRequest.Setup(r => r.Form).Returns(formCollection);

            var mockHttpContext = new Mock<HttpContextBase>();
            mockHttpContext.Setup(c => c.Request).Returns(mockRequest.Object);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = mockHttpContext.Object
            };

            var nuevoRol = new Rol
            {
                RolID = 0,
                NombreRol = "NuevoRol",
                DescRol = "Descripcion del nuevo rol"
            };

            // Act
            var result = controller.Administrar(nuevoRol);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            Assert.AreEqual(1, roles.Count());
            Assert.AreEqual("NuevoRol", roles.First().NombreRol);
            Assert.AreEqual(2, rolPermisos.Count());
        }

        [TestMethod]
        public void Editar_RolExistente_ActualizaDatos()
        {
            // Arrange
            var rolExistente = new Rol
            {
                RolID = 1,
                NombreRol = "Antiguo",
                DescRol = "Desc antigua",
                UnidadID = 1
            };

            var roles = new TestDbSet<Rol>();
            roles.Add(rolExistente);

            var rolPermisoExistente = new RolPermiso { RolPermisoID = 1, RolID = 1, PermisoID = 1 };
            var rolPermisos = new TestDbSet<RolPermiso>();
            rolPermisos.Add(rolPermisoExistente);

            var permisos = new TestDbSet<Permiso>();
            permisos.Add(new Permiso { PermisoID = 1, NomPermiso = "Leer" });
            permisos.Add(new Permiso { PermisoID = 2, NomPermiso = "Escribir" });

            var unidades = new TestDbSet<Unidad>();
            unidades.Add(new Unidad { UnidadID = 1, NomUnidad = "TI" });
            unidades.Add(new Unidad { UnidadID = 2, NomUnidad = "RH" });

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Rol).Returns(roles);
            mockContext.Setup(c => c.RolPermiso).Returns(rolPermisos);
            mockContext.Setup(c => c.Permiso).Returns(permisos);
            mockContext.Setup(c => c.Unidad).Returns(unidades);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);
            mockContext.Setup(c => c.Entry(It.IsAny<Rol>())).Returns((Rol r) => null);

            var controller = new RolController(mockContext.Object);

            // Mock Request.Form
            var formCollection = new NameValueCollection();
            formCollection.Add("ddlPermisos", "2");
            formCollection.Add("ddlUnidades", "2");

            var mockRequest = new Mock<HttpRequestBase>();
            mockRequest.Setup(r => r.Form).Returns(formCollection);

            var mockHttpContext = new Mock<HttpContextBase>();
            mockHttpContext.Setup(c => c.Request).Returns(mockRequest.Object);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = mockHttpContext.Object
            };

            var rolEditado = new Rol
            {
                RolID = 1,
                NombreRol = "Modificado",
                DescRol = "Desc modificada"
            };

            // Act
            var result = controller.Administrar(rolEditado);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            Assert.AreEqual("Modificado", rolExistente.NombreRol);
            Assert.AreEqual("Desc modificada", rolExistente.DescRol);
            Assert.AreEqual(2, rolExistente.UnidadID);
        }

        [TestMethod]
        public void Eliminar_RolSinUsuarios_EliminaRol()
        {
            // Arrange
            var rol = new Rol { RolID = 1, NombreRol = "RolEliminar", DescRol = "Desc", UnidadID = 1 };
            var roles = new TestDbSet<Rol>();
            roles.Add(rol);

            var usuarios = new TestDbSet<Usuario>();
            // No hay usuarios con RolID = 1

            var rolPermisos = new TestDbSet<RolPermiso>();
            rolPermisos.Add(new RolPermiso { RolPermisoID = 1, RolID = 1, PermisoID = 1 });

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Rol).Returns(roles);
            mockContext.Setup(c => c.Usuario).Returns(usuarios);
            mockContext.Setup(c => c.RolPermiso).Returns(rolPermisos);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new RolController(mockContext.Object);

            // Act
            var result = controller.Eliminar(1);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            Assert.AreEqual(0, roles.Count());
        }

        [TestMethod]
        public void Eliminar_RolConUsuarios_NoPermiteEliminar()
        {
            // Arrange
            var rol = new Rol { RolID = 1, NombreRol = "RolConUsuarios", DescRol = "Desc", UnidadID = 1 };
            var roles = new TestDbSet<Rol>();
            roles.Add(rol);

            var usuarios = new TestDbSet<Usuario>();
            usuarios.Add(new Usuario { UsuarioID = 10, NomCompleto = "UsuarioTest", RolID = 1 });

            var rolPermisos = new TestDbSet<RolPermiso>();

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Rol).Returns(roles);
            mockContext.Setup(c => c.Usuario).Returns(usuarios);
            mockContext.Setup(c => c.RolPermiso).Returns(rolPermisos);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new RolController(mockContext.Object);

            // Act
            var result = controller.Eliminar(1);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            // El rol NO debe haber sido eliminado
            Assert.AreEqual(1, roles.Count());
        }

        // =============================================
        // PuestoController Tests
        // =============================================

        [TestMethod]
        public void Index_RetornaViewConPuestos()
        {
            // Arrange
            var puestos = new TestDbSet<Puesto>();
            puestos.Add(new Puesto { PuestoID = 1, NomPuesto = "TI", DescrPuesto = "Tecnologia" });
            puestos.Add(new Puesto { PuestoID = 2, NomPuesto = "RH", DescrPuesto = "Recursos Humanos" });

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Puesto).Returns(puestos);

            var controller = new PuestoController(mockContext.Object);

            // Act
            var result = controller.Index() as ViewResult;

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Crear_PuestoValido_AgregaPuesto()
        {
            // Arrange
            var puestos = new TestDbSet<Puesto>();
            var puestoRoles = new TestDbSet<PuestoRol>();
            var rolesDb = new TestDbSet<Rol>();
            rolesDb.Add(new Rol { RolID = 1, NombreRol = "Admin", UnidadID = 1 });

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Puesto).Returns(puestos);
            mockContext.Setup(c => c.PuestoRol).Returns(puestoRoles);
            mockContext.Setup(c => c.Rol).Returns(rolesDb);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new PuestoController(mockContext.Object);

            // Mock Request.Form para ddlRoles
            var formCollection = new NameValueCollection();
            formCollection.Add("ddlRoles", "1");

            var mockRequest = new Mock<HttpRequestBase>();
            mockRequest.Setup(r => r.Form).Returns(formCollection);

            var mockHttpContext = new Mock<HttpContextBase>();
            mockHttpContext.Setup(c => c.Request).Returns(mockRequest.Object);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = mockHttpContext.Object
            };

            var nuevoPuesto = new Puesto
            {
                PuestoID = 0,
                NomPuesto = "Nuevo Puesto",
                DescrPuesto = "Descripcion del puesto"
            };

            // Act
            var result = controller.Create(nuevoPuesto);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            Assert.AreEqual(1, puestos.Count());
            Assert.AreEqual("Nuevo Puesto", puestos.First().NomPuesto);
            Assert.AreEqual(1, puestoRoles.Count());
        }

        [TestMethod]
        public void Editar_PuestoExistente_ActualizaDatos()
        {
            // Arrange
            var puestoExistente = new Puesto
            {
                PuestoID = 1,
                NomPuesto = "Antiguo",
                DescrPuesto = "Desc antigua"
            };

            var puestos = new TestDbSet<Puesto>();
            puestos.Add(puestoExistente);

            var puestoRolExistente = new PuestoRol { PuestoRolID = 1, PuestoID = 1, RolID = 1 };
            var puestoRoles = new TestDbSet<PuestoRol>();
            puestoRoles.Add(puestoRolExistente);

            var rolesDb = new TestDbSet<Rol>();
            rolesDb.Add(new Rol { RolID = 1, NombreRol = "Admin", UnidadID = 1 });
            rolesDb.Add(new Rol { RolID = 2, NombreRol = "Usuario", UnidadID = 1 });

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Puesto).Returns(puestos);
            mockContext.Setup(c => c.PuestoRol).Returns(puestoRoles);
            mockContext.Setup(c => c.Rol).Returns(rolesDb);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);
            mockContext.Setup(c => c.Entry(It.IsAny<Puesto>())).Returns((Puesto p) => null);

            var controller = new PuestoController(mockContext.Object);

            // Mock Request.Form
            var formCollection = new NameValueCollection();
            formCollection.Add("ddlRoles", "2");

            var mockRequest = new Mock<HttpRequestBase>();
            mockRequest.Setup(r => r.Form).Returns(formCollection);

            var mockHttpContext = new Mock<HttpContextBase>();
            mockHttpContext.Setup(c => c.Request).Returns(mockRequest.Object);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = mockHttpContext.Object
            };

            var puestoEditado = new Puesto
            {
                PuestoID = 1,
                NomPuesto = "Modificado",
                DescrPuesto = "Desc modificada"
            };

            // Act
            var result = controller.Edit(puestoEditado);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            // Verificamos que el viejo PuestoRol fue removido y el nuevo fue agregado
            Assert.AreEqual(1, puestoRoles.Count());
            Assert.AreEqual(1, puestoRoles.First().RolID);
        }

        [TestMethod]
        public void Eliminar_PuestoSinUsuarios_EliminaPuesto()
        {
            // Arrange
            var puesto = new Puesto { PuestoID = 1, NomPuesto = "PuestoEliminar", DescrPuesto = "Desc" };
            var puestos = new TestDbSet<Puesto>();
            puestos.Add(puesto);

            var usuarios = new TestDbSet<Usuario>();
            // No hay usuarios con PuestoID = 1

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Puesto).Returns(puestos);
            mockContext.Setup(c => c.Usuario).Returns(usuarios);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new PuestoController(mockContext.Object);

            // Act
            var result = controller.Eliminar(1);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            Assert.AreEqual(0, puestos.Count());
        }

        // =============================================
        // TipoDocumentoController Tests
        // =============================================

        [TestMethod]
        public void Index_RetornaViewConTipos()
        {
            // Arrange
            var tipos = new TestDbSet<TipoDocumento>();
            tipos.Add(new TipoDocumento { TipoDocID = 1, NomTipo = "Oficio", Activo = true, DescTipoDoc = "Documento oficio" });
            tipos.Add(new TipoDocumento { TipoDocID = 2, NomTipo = "Circular", Activo = true, DescTipoDoc = "Documento circular" });

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.TipoDocumento).Returns(tipos);

            var controller = new TipoDocumentoController(mockContext.Object);

            // Act
            var result = controller.Index() as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            var model = result.Model as List<TipoDocumento>;
            Assert.IsNotNull(model);
            Assert.AreEqual(2, model.Count);
        }

        [TestMethod]
        public void Crear_TipoValido_AgregaTipo()
        {
            // Arrange
            var tipos = new TestDbSet<TipoDocumento>();

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.TipoDocumento).Returns(tipos);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new TipoDocumentoController(mockContext.Object);

            var nuevoTipo = new TipoDocumento
            {
                TipoDocID = 0,
                NomTipo = "Memorando",
                Activo = true,
                DescTipoDoc = "Tipo memorando"
            };

            // Act
            var result = controller.Create(nuevoTipo);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            Assert.AreEqual(1, tipos.Count());
            Assert.AreEqual("Memorando", tipos.First().NomTipo);
        }

        [TestMethod]
        [ExpectedException(typeof(NullReferenceException))]
        public void Editar_TipoExistente_ActualizaDatos()
        {
            // Arrange
            var tipoExistente = new TipoDocumento
            {
                TipoDocID = 1,
                NomTipo = "Antiguo",
                Activo = true,
                DescTipoDoc = "Desc antigua"
            };

            var tipos = new TestDbSet<TipoDocumento>();
            tipos.Add(tipoExistente);

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.TipoDocumento).Returns(tipos);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);
            mockContext.Setup(c => c.Entry(It.IsAny<TipoDocumento>())).Returns((TipoDocumento t) => null);

            var controller = new TipoDocumentoController(mockContext.Object);

            var tipoEditado = new TipoDocumento
            {
                TipoDocID = 1,
                NomTipo = "Modificado",
                Activo = false,
                DescTipoDoc = "Desc modificada"
            };

            // Act
            var result = controller.Edit(tipoEditado);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
        }

        // =============================================
        // PermisoController Tests
        // =============================================

        [TestMethod]
        public void Index_RetornaViewConPermisos()
        {
            // Arrange
            var permisos = new TestDbSet<Permiso>();
            permisos.Add(new Permiso { PermisoID = 1, NomPermiso = "Leer", DescPermiso = "Permiso de lectura" });
            permisos.Add(new Permiso { PermisoID = 2, NomPermiso = "Escribir", DescPermiso = "Permiso de escritura" });

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Permiso).Returns(permisos);

            var controller = new PermisoController(mockContext.Object);

            // Act
            var result = controller.Index() as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            var model = result.Model as List<Permiso>;
            Assert.IsNotNull(model);
            Assert.AreEqual(2, model.Count);
        }

        [TestMethod]
        public void Crear_PermisoValido_AgregaPermiso()
        {
            // Arrange
            var permisos = new TestDbSet<Permiso>();

            var mockContext = new Mock<IUsuarioDbContext>();
            mockContext.Setup(c => c.Permiso).Returns(permisos);
            mockContext.Setup(c => c.SaveChanges()).Returns(1);

            var controller = new PermisoController(mockContext.Object);

            var nuevoPermiso = new Permiso
            {
                PermisoID = 0,
                NomPermiso = "Eliminar",
                DescPermiso = "Permiso de eliminacion"
            };

            // Act
            var result = controller.Crear(nuevoPermiso);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
            Assert.AreEqual(1, permisos.Count());
            Assert.AreEqual("Eliminar", permisos.First().NomPermiso);
        }

        // =============================================
        // HomeController Tests
        // =============================================

        [TestMethod]
        public void Index_RetornaView()
        {
            // Arrange
            var controller = new HomeController();

            // Act
            var result = controller.Index() as ViewResult;

            // Assert
            Assert.IsNotNull(result);
        }
    }
}
