using GEDMA.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace GEDMA.Controllers
{
    public class RedactarDocumentoController : Controller
    {
        private BDGEDMAEntities db = new BDGEDMAEntities();
        public ActionResult Index()
        {
            Usuario usuario = (Usuario)Session["Usuario"];
            if (usuario != null)
            {
                ViewBag.Mensaje = TempData["Mensaje"];
                ViewBag.Tipo = TempData["Tipo"];
                return View();
            }
            else
                return RedirectToAction("Login", "Autenticacion");
        }

        public ActionResult Redactar()
        {
            ViewBag.Machotes = ObtengaDdlMachotes();
            ViewBag.Tipos = ObtengaDdlTiposDocumento();
            return View(new RedactarDocumento());
        }

        [HttpPost]
        public JsonResult GuardarDocumento(RedactarDocumento documento)
        {
            try
            {
                var stream = documento.Archivo?.InputStream;
                if (stream == null)
                    throw new Exception("El stream del archivo es nulo.");

                if (stream.CanSeek)
                    stream.Seek(0, SeekOrigin.Begin);

                string extension = Path.GetExtension(documento.Archivo.FileName).ToLower();

                byte[] datos;
                using (var lector = new BinaryReader(documento.Archivo.InputStream))
                {
                    datos = lector.ReadBytes(documento.Archivo.ContentLength);
                }

                Documento documentoBD = new Documento()
                {
                    Archivo = datos,
                    TituloDoc = documento.TituloDoc,
                    FormatoDoc = extension,
                    FechaCreacion = DateTime.Now,
                    UsuarioAutorID = ((Usuario)Session["usuario"]).UsuarioID,
                    //Urgente = documento.Urgente,
                    EstadoDocID = db.EstadoDocumento.First(estado => estado.NomEstado == "Borrador").EstadoDocID,
                    CuerpoDoc = documento.CuerpoDoc,
                    TipoDocID = documento.TipoDocumento,
                    Eliminado = false
                };

                db.Documento.Add(documentoBD);
                db.SaveChanges();

                TempData["Mensaje"] = "Documento guardado exitosamente.";
                TempData["Tipo"] = "success";

                return Json(true, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                TempData["Mensaje"] = "Algo salió mal, inténtelo nuevamente.";
                TempData["Tipo"] = "warning";
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Descargar(string nombre)
        {
            string ruta = Server.MapPath("~/Models/Machotes/" + nombre);

            if (!System.IO.File.Exists(ruta))
            {
                return HttpNotFound("El archivo no existe.");
            }

            string tipoContenido;
            switch (Path.GetExtension(ruta).ToLower())
            {
                case ".pdf":
                    tipoContenido = "application/pdf";
                    break;
                case ".doc":
                case ".docx":
                    tipoContenido = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    break;
                case ".xls":
                case ".xlsx":
                    tipoContenido = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    break;
                default:
                    tipoContenido = "application/octet-stream";
                    break;
            }

            return File(ruta, tipoContenido, Path.GetFileName(ruta));
        }

        protected virtual IEnumerable<SelectListItem> ObtengaDdlMachotes()
        {
            string carpeta = Server.MapPath("~/Models/Machotes/");
            string[] archivos = Directory.GetFiles(carpeta);

            List<SelectListItem> machotesDDL = new List<SelectListItem>
            {
                new SelectListItem()
                {
                    Text = "Seleccione un machote",
                    Selected = true,
                    Value = "0"
                }
            };

            foreach (string archivo in archivos)
            {
                machotesDDL.Add(new SelectListItem()
                {
                    Text = Path.GetFileName(archivo),
                    Selected = false,
                    Value = Path.GetFileName(archivo)
                });
            }

            return machotesDDL;
        }

        protected virtual IEnumerable<SelectListItem> ObtengaDdlTiposDocumento()
        {
            List<SelectListItem> tiposDDL = new List<SelectListItem>
            {
                new SelectListItem()
                {
                    Text = "Seleccione un tipo de documento",
                    Selected = true,
                    Value = "0"
                }
            };

            List<TipoDocumento> tipos = db.TipoDocumento.OrderBy(tipo => tipo.NomTipo).ToList();

            foreach (TipoDocumento tipo in tipos)
            {
                tiposDDL.Add(new SelectListItem()
                {
                    Text = tipo.NomTipo,
                    Selected = false,
                    Value = tipo.TipoDocID.ToString()
                });
            }

            return tiposDDL;
        }

        public JsonResult ObtengaDocumentosPorUsuario()
        {
            try
            {
                int idUsuario = ((Usuario)Session["usuario"]).UsuarioID;
                List<DocumentoListar> listaDocumentos = new List<DocumentoListar>();
                List<Documento> documentos = db.Documento.Where(documento => documento.Eliminado == false && documento.UsuarioAutorID == idUsuario).OrderByDescending(documento => documento.FechaCreacion).ToList();

                foreach (Documento documento in documentos)
                {
                    listaDocumentos.Add(new DocumentoListar()
                    {
                        DocumentoID = documento.DocumentoID,
                        TituloDoc = documento.TituloDoc,
                        CuerpoDoc = documento.CuerpoDoc,
                        FormatoDoc = documento.FormatoDoc,
                        FechaCreacion = documento.FechaCreacion,
                        FechaModificacion = documento.FechaModificacion,
                        Archivo = documento.Archivo
                    });
                }

                return Json(listaDocumentos, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(new List<DocumentoListar>(), JsonRequestBehavior.AllowGet);
            }
        }
    }
}