using GEDMA.Controllers;
using Moq;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace UnitTestProject1.Helpers
{
    public static class DbSetMockHelper
    {
        public static Mock<DbSet<T>> CreateMockDbSet<T>(IQueryable<T> source) where T : class
        {
            var mockSet = new Mock<DbSet<T>>();
            mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(source.Provider);
            mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(source.Expression);
            mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(source.ElementType);
            mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(() => source.GetEnumerator());
            return mockSet;
        }
    }

    public class RedactarDocumentoControllerTestable : RedactarDocumentoController
    {
        public RedactarDocumentoControllerTestable() : base() { }

        public RedactarDocumentoControllerTestable(IUsuarioDbContext context) : base(context) { }

        protected override IEnumerable<SelectListItem> ObtengaDdlTiposDocumento()
        {
            // Devuelve lista vacía para no tocar la BD
            return new List<SelectListItem>
        {
            new SelectListItem { Text = "Seleccione un tipo de documento", Value = "0", Selected = true }
        };
        }

        protected override IEnumerable<SelectListItem> ObtengaDdlMachotes()
        {
            // Devuelve lista vacía para no tocar archivos
            return new List<SelectListItem>
        {
            new SelectListItem { Text = "Seleccione un machote", Value = "0", Selected = true }
        };
        }
    }
}
