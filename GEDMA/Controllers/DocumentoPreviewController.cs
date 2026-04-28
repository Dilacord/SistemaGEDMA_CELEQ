//using GEDMA.Models;
//using System.Linq;
//using System.Net;
//using System.Web.Mvc;

//namespace GEDMA.Controllers
//{
//    // Small controller providing preview endpoint without modifying existing controllers
//    public class DocumentoPreviewController : Controller
//    {
//        private IUsuarioDbContext db;

//        public DocumentoPreviewController() : this(new BDGEDMAEntities()) { }

//        public DocumentoPreviewController(IUsuarioDbContext context)
//        {
//            db = context ?? new BDGEDMAEntities();
//        }

//        // GET: /DocumentoPreview/PreviewFile/5
//        public ActionResult PreviewFile(int id)
//        {
//            var usuarioActual = Session["usuario"] as Usuario;
//            if (usuarioActual == null)
//                return new HttpStatusCodeResult(HttpStatusCode.Unauthorized);

//            var documento = db.Documento.Find(id);
//            if (documento == null) return HttpNotFound();

//            bool isAdmin = usuarioActual.RolID == 1004;
//            bool tienePermiso = (documento.UsuarioAutorID == usuarioActual.UsuarioID)
//                || db.DocumentosAsignados.Any(a => a.DocumentoID == documento.DocumentoID && a.UsuarioAsignadoID == usuarioActual.UsuarioID)
//                || isAdmin;

//            if (!tienePermiso) return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

//            if (documento.Archivo != null && documento.Archivo.Length > 0)
//            {
//                var formato = (documento.FormatoDoc ?? string.Empty).Trim().ToLower();
//                string mime = "application/octet-stream";
//                switch (formato)
//                {
//                    case "pdf": mime = "application/pdf"; break;
//                    case "png": mime = "image/png"; break;
//                    case "jpg":
//                    case "jpeg": mime = "image/jpeg"; break;
//                    case "gif": mime = "image/gif"; break;
//                    case "xml": mime = "text/xml"; break;
//                    case "txt": mime = "text/plain"; break;
//                }

//                Response.AddHeader("Content-Disposition", "inline; filename=preview_" + documento.DocumentoID + "." + formato);
//                return File(documento.Archivo, mime);
//            }

//            // No binary: return simple HTML view with body
//            var title = System.Net.WebUtility.HtmlEncode(documento.TituloDoc ?? string.Empty);
//            var body = System.Net.WebUtility.HtmlEncode(documento.CuerpoDoc ?? string.Empty).Replace("\n", "<br/>");
//            string html = "<div style='padding:20px;'><h3>" + title + "</h3><hr/><div>" + body + "</div></div>";
//            return Content(html, "text/html");
//        }

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing) db.Dispose();
//            base.Dispose(disposing);
//        }
//    }
//}

using GEDMA.Models;
using System.IO;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using System.Text.RegularExpressions;

namespace GEDMA.Controllers
{
    // Small controller providing preview endpoint without modifying existing controllers
    public class DocumentoPreviewController : Controller
    {
        private IUsuarioDbContext db;

        public DocumentoPreviewController() : this(new BDGEDMAEntities()) { }

        public DocumentoPreviewController(IUsuarioDbContext context)
        {
            db = context ?? new BDGEDMAEntities();
        }

        // GET: /DocumentoPreview/PreviewFile/5
        public ActionResult PreviewFile(int id, string filename = null)
        {
            var usuarioActual = Session["usuario"] as Usuario;
            if (usuarioActual == null)
                return new HttpStatusCodeResult(HttpStatusCode.Unauthorized);

            var documento = db.Documento.Find(id);
            if (documento == null) return HttpNotFound();

            bool isAdmin = usuarioActual.RolID == 1004;
            bool tienePermiso = (documento.UsuarioAutorID == usuarioActual.UsuarioID)
                || db.DocumentosAsignados.Any(a => a.DocumentoID == documento.DocumentoID && a.UsuarioAsignadoID == usuarioActual.UsuarioID)
                || isAdmin;

            if (!tienePermiso) return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            if (documento.Archivo != null && documento.Archivo.Length > 0)
            {
                // Determine format/extension and MIME type
                var formato = (documento.FormatoDoc ?? string.Empty)
    .Trim()
    .ToLower()
    .TrimStart('.');

                if (string.IsNullOrEmpty(formato))
                {
                    try
                    {
                        var ext = Path.GetExtension(documento.TituloDoc ?? string.Empty);
                        if (!string.IsNullOrEmpty(ext)) formato = ext.TrimStart('.').ToLower();
                    }
                    catch { /* ignore */ }
                }

                string mime = "application/octet-stream";
                switch (formato)
                {
                    case "pdf": mime = "application/pdf"; break;
                    case "png": mime = "image/png"; break;
                    case "jpg":
                    case "jpeg": mime = "image/jpeg"; break;
                    case "gif": mime = "image/gif"; break;
                    case "xml": mime = "text/xml"; break;
                    case "txt": mime = "text/plain"; break;
                    case "docx": mime = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"; break;
                    case "xlsx": mime = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"; break;
                    case "pptx": mime = "application/vnd.openxmlformats-officedocument.presentationml.presentation"; break;
                    case "csv": mime = "text/csv"; break;
                    default: mime = "application/octet-stream"; break;
                }

                var extForName = string.IsNullOrEmpty(formato) ? string.Empty : ("." + formato);


                var baseFilename = !string.IsNullOrWhiteSpace(documento.TituloDoc) ? documento.TituloDoc.Trim() : "documento_" + documento.DocumentoID;

                // Agregar la extensión si el título no termina con ella
                if (!string.IsNullOrEmpty(extForName) && !baseFilename.EndsWith(extForName, System.StringComparison.OrdinalIgnoreCase))
                {
                    baseFilename += extForName;
                }

                // Limpiar el nombre de archivo para HTTP Header
                var safeFilename = new string(baseFilename.Select(ch => Path.GetInvalidFileNameChars().Contains(ch) ? '_' : ch).ToArray());
    
                safeFilename = safeFilename.Replace("\"", "\\\"");

                var urlFilename = System.Text.RegularExpressions.Regex.Replace(safeFilename, "\\s+", "-");
                if (string.IsNullOrEmpty(filename) || !string.Equals(filename, urlFilename, System.StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToRoute("DocumentoPreview", new { id = id, filename = urlFilename });
                }

                // extensiones que SÍ se pueden previsualizar en navegador
                bool esPrevisualizable =
                    formato == "pdf" ||
                    formato == "png" ||
                    formato == "jpg" ||
                    formato == "jpeg";

                if (esPrevisualizable)
                {
                    //Response.Clear();
                    //Response.ContentType = mime;

                    //// ?? ESTA es la clave real
                    //Response.AddHeader("Content-Disposition", $"inline; filename=\"{safeFilename}\"");

                    //Response.BinaryWrite(documento.Archivo);
                    //Response.Flush();
                    //Response.End();

                    //return new EmptyResult();
                    var raw = documento.TituloDoc ?? ("documento_" + documento.DocumentoID);

                    // quitar caracteres inválidos para HTTP headers
                    var safe = System.Text.RegularExpressions.Regex.Replace(raw, @"[\/:*?""<>|]", "_").Trim();

                    // asegurar extensión
                    if (!string.IsNullOrEmpty(extForName) && !safe.EndsWith(extForName, System.StringComparison.OrdinalIgnoreCase))
                    {
                        safe += extForName;
                    }

                    // UTF-8 encoding para filename*
                    var encoded = System.Uri.EscapeDataString(safe);

                    Response.Clear();
                    Response.ContentType = mime;

                    Response.AddHeader("Content-Disposition",
                        "inline; filename=\"" + safe.Replace("\"", "'") + "\"; filename*=UTF-8''" + encoded);

                    Response.BinaryWrite(documento.Archivo);
                    Response.Flush();
                    Response.End();

                    return new EmptyResult();
                }
                else
                {
                    return File(documento.Archivo, mime, safeFilename);
                }
            }

            var title = System.Net.WebUtility.HtmlEncode(documento.TituloDoc ?? string.Empty);
            var body = System.Net.WebUtility.HtmlEncode(documento.CuerpoDoc ?? string.Empty).Replace("\n", "<br/>");
            string html = "<div style='padding:20px;'><h3>" + title + "</h3><hr/><div>" + body + "</div></div>";
            return Content(html, "text/html");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}