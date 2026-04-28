using GEDMA.Models;
using GEDMA.Services;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace GEDMA.Controllers
{
    public class ColaboracionController : Controller
    {
        private IUsuarioDbContext db;
        private ColaboracionService colaboracionService;

        public ColaboracionController() : this(new BDGEDMAEntities()) { }

        public ColaboracionController(IUsuarioDbContext context)
        {
            db = context;
            colaboracionService = new ColaboracionService(context);
        }

        public ActionResult Index()
        {
            Usuario usuario = (Usuario)Session["Usuario"];
            if (usuario == null)
                return RedirectToAction("Login", "Autenticacion");

            ViewBag.Mensaje = TempData["Mensaje"];
            ViewBag.Tipo = TempData["Tipo"];

            var borradores = colaboracionService.ObtenerBorradoresParaUsuario(usuario.UsuarioID);

            return View(borradores);
        }

        public ActionResult Colaborar(int id)
        {
            Usuario usuario = (Usuario)Session["Usuario"];
            if (usuario == null)
                return RedirectToAction("Login", "Autenticacion");

            var doc = db.Documento
                .Include("EstadoDocumento")
                .FirstOrDefault(d => d.DocumentoID == id && d.Eliminado == false);

            if (doc == null)
            {
                TempData["Mensaje"] = "El documento no existe.";
                TempData["Tipo"] = "warning";
                return RedirectToAction("Index");
            }

            if (doc.EstadoDocumento == null || doc.EstadoDocumento.NomEstado != "Borrador")
            {
                TempData["Mensaje"] = "El documento no está disponible para colaboración.";
                TempData["Tipo"] = "warning";
                return RedirectToAction("Index");
            }

            if (!colaboracionService.EsUsuarioDesignado(usuario.UsuarioID, id))
            {
                TempData["Mensaje"] = "No tiene permiso para colaborar en este documento.";
                TempData["Tipo"] = "warning";
                return RedirectToAction("Index");
            }

            ViewBag.Historial = colaboracionService.ObtenerHistorial(id);
            ViewBag.PuedeComentar = colaboracionService.PuedeComentar(usuario.UsuarioID, id);
            ViewBag.PuedeEditar = colaboracionService.PuedeEditar(usuario.UsuarioID, id);

            return View(doc);
        }

        [HttpPost]
        public JsonResult GuardarComentario(int documentoId, string comentario)
        {
            try
            {
                Usuario usuario = (Usuario)Session["Usuario"];
                if (usuario == null)
                    return Json(new { ok = false, mensaje = "Sesión expirada." });

                if (string.IsNullOrWhiteSpace(comentario))
                    return Json(new { ok = false, mensaje = "El comentario no puede estar vacío." });

                bool resultado = colaboracionService.GuardarComentario(documentoId, usuario.UsuarioID, comentario);

                return Json(resultado
                    ? new { ok = true, mensaje = "Comentario registrado correctamente." }
                    : new { ok = false, mensaje = "No tiene permiso para comentar este documento o ya no está en borrador." });
            }
            catch (System.Exception ex)
            {
                return Json(new { ok = false, mensaje = ex.Message });
            }
        }

        [HttpPost]
        [ValidateInput(false)]
        public JsonResult GuardarEdicion(int documentoId, string cuerpoDoc)
        {
            try
            {
                Usuario usuario = (Usuario)Session["Usuario"];
                if (usuario == null)
                    return Json(new { ok = false, mensaje = "Sesión expirada." });

                if (string.IsNullOrWhiteSpace(cuerpoDoc))
                    return Json(new { ok = false, mensaje = "El contenido no puede estar vacío." });

                bool resultado = colaboracionService.GuardarEdicion(documentoId, usuario.UsuarioID, cuerpoDoc);

                return Json(resultado
                    ? new { ok = true, mensaje = "Edición guardada correctamente." }
                    : new { ok = false, mensaje = "No tiene permiso para editar este documento o ya no está en borrador." });
            }
            catch (System.Exception ex)
            {
                var mensaje = ex.Message;
                if (ex.InnerException != null) mensaje += " | " + ex.InnerException.Message;
                return Json(new { ok = false, mensaje = mensaje });
            }
        }

        [HttpPost]
        public JsonResult DespacharDocumento(int documentoId)
        {
            try
            {
                Usuario usuario = (Usuario)Session["Usuario"];
                if (usuario == null)
                    return Json(new { ok = false, mensaje = "Sesión expirada." });

                bool resultado = colaboracionService.DespacharDocumento(documentoId, usuario.UsuarioID);

                return Json(resultado
                    ? new { ok = true, mensaje = "Documento despachado correctamente." }
                    : new { ok = false, mensaje = "No tiene permiso o el documento ya no está en borrador." });
            }
            catch (System.Exception ex)
            {
                return Json(new { ok = false, mensaje = ex.Message });
            }
        }

        public JsonResult ObtenerHistorial(int documentoId)
        {
            try
            {
                var historial = colaboracionService.ObtenerHistorial(documentoId)
                    .Select(b => new
                    {
                        b.TipoAccion,
                        b.Descripcion,
                        FechaHora = b.FechaHora.ToString("dd/MM/yyyy HH:mm")
                    }).ToList();

                return Json(historial, JsonRequestBehavior.AllowGet);
            }
            catch (System.Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult DescargarEdicion(int documentoId)
        {
            try
            {
                var doc = db.Documento.FirstOrDefault(d => d.DocumentoID == documentoId && d.Eliminado == false);

                if (doc == null || string.IsNullOrWhiteSpace(doc.CuerpoDoc))
                {
                    TempData["Mensaje"] = "No hay contenido editado para descargar.";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Index");
                }

                using (var memoryStream = new System.IO.MemoryStream())
                {
                    using (var wordDocument = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Create(
                        memoryStream, DocumentFormat.OpenXml.WordprocessingDocumentType.Document, true))
                    {
                        var mainPart = wordDocument.AddMainDocumentPart();
                        mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document();
                        var body = mainPart.Document.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Body());

                        var converter = new HtmlToOpenXml.HtmlConverter(mainPart);
                        converter.ParseHtml(doc.CuerpoDoc);

                        mainPart.Document.Save();
                    }

                    string nombreArchivo = doc.TituloDoc + "_editado.docx";
                    return File(memoryStream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                        nombreArchivo);
                }
            }
            catch (System.Exception ex)
            {
                TempData["Mensaje"] = "Error al descargar: " + ex.Message;
                TempData["Tipo"] = "danger";
                return RedirectToAction("Index");
            }
        }
        public JsonResult ObtenerContenidoHtml(int documentoId)
        {
            try
            {
                var doc = db.Documento.FirstOrDefault(d => d.DocumentoID == documentoId && d.Eliminado == false);

                if (doc == null)
                    return Json(new { ok = false, mensaje = "No se encontr� el documento." }, JsonRequestBehavior.AllowGet);

                // Si ya tiene contenido editado, devolverlo directamente
                if (!string.IsNullOrWhiteSpace(doc.CuerpoDoc))
                    return Json(new { ok = true, html = doc.CuerpoDoc }, JsonRequestBehavior.AllowGet);

                // Si no, convertir el archivo original
                if (doc.Archivo == null || doc.Archivo.Length == 0)
                    return Json(new { ok = false, mensaje = "No se encontr� el archivo." }, JsonRequestBehavior.AllowGet);

                using (var stream = new System.IO.MemoryStream(doc.Archivo))
                {
                    var converter = new Mammoth.DocumentConverter();
                    var result = converter.ConvertToHtml(stream);
                    return Json(new { ok = true, html = result.Value }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { ok = false, mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
