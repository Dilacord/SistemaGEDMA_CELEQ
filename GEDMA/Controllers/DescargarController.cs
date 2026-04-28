using GEDMA.Models;
using System.Web.Mvc;

namespace GEDMA.Controllers
{
    public class DescargaController : Controller
    {
        private IUsuarioDbContext db;

        public DescargaController() : this(new BDGEDMAEntities()) { }

        public DescargaController(IUsuarioDbContext context)
        {
            db = context;
        }

        public ActionResult Descargar(int id)
        {
            var documento = db.Documento.Find(id);

            if (documento == null)
            {
                return HttpNotFound("Documento no encontrado.");
            }

            if (documento.Archivo == null || documento.Archivo.Length == 0)
            {
                return HttpNotFound("El documento no tiene archivo para descargar.");
            }

            string extension = documento.FormatoDoc;

            if (string.IsNullOrWhiteSpace(extension))
            {
                extension = ".bin";
            }

            if (!extension.StartsWith("."))
            {
                extension = "." + extension;
            }

            string nombreArchivo = documento.TituloDoc + extension;

            return File(documento.Archivo, "application/octet-stream", nombreArchivo);
        }
    }
}