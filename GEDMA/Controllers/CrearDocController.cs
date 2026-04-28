using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using GEDMA.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace GEDMA.Controllers
{
    public class DocumentoController : Controller
    {
        private readonly IUsuarioDbContext db;
        private readonly string _carpetaBase = @"C:\Temp\GEDMA\Documentos\";

        public DocumentoController() : this(new BDGEDMAEntities()) { }

        public DocumentoController(IUsuarioDbContext context)
        {
            db = context;
        }

        // GET: /Documento
        public ActionResult Index()
        {
            try
            {
                using (var db = new BDGEDMAEntities())
                {
                    var documentos = db.Documento
                        .Include("TipoDocumento")
                        .Where(d => !d.Eliminado.HasValue || !d.Eliminado.Value)
                        .OrderByDescending(d => d.FechaCreacion)
                        .Take(10)
                        .ToList();

                    return View(documentos);
                }
            }
            catch (Exception)
            {
                return View(Enumerable.Empty<Documento>());
            }
        }

        // GET: /Documento/Create
        public ActionResult Create()
        {
            try
            {
                using (var db = new BDGEDMAEntities())
                {
                    var tipos = db.TipoDocumento
                        .Where(t => t.Activo)
                        .Select(t => new { t.TipoDocID, t.NomTipo })
                        .ToList();

                    ViewBag.TipoDocID = new SelectList(tipos, "TipoDocID", "NomTipo");
                }
            }
            catch (Exception)
            {
                ViewBag.TipoDocID = new SelectList(new[]
                {
                    new { TipoDocID = 1, NomTipo = "Documento Word" },
                    new { TipoDocID = 2, NomTipo = "Hoja de Cálculo Excel" }
                }, "TipoDocID", "NomTipo");
            }

            return View();
        }

        // POST: /Documento/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(string TituloDoc, int TipoDocID, string Descripcion)
        {
            if (string.IsNullOrWhiteSpace(TituloDoc))
            {
                TempData["Error"] = "El título es obligatorio";
                return RedirectToAction("Create");
            }

            try
            {
                using (var db = new BDGEDMAEntities())
                {
                    // Crear archivo físico
                    string rutaArchivo = CrearDocumentoFisico(TituloDoc, Descripcion, TipoDocID);

                    // Guardar en BD
                    var documento = new Documento
                    {
                        TituloDoc = TituloDoc.Trim(),
                        EstadoDocID = 1, // Borrador
                        Archivo = Encoding.UTF8.GetBytes(Path.GetFileName(rutaArchivo)),/*Redactar documento guarda en esta columna que es de tipo byte[] el archivo como tal subido*/
                        FormatoDoc = (TipoDocID == 1) ? "docx" : "xlsx",
                        FechaCreacion = DateTime.Now,
                        UsuarioAutorID = 1, // Usuario por defecto
                        TipoDocID = TipoDocID,
                        CuerpoDoc = string.IsNullOrWhiteSpace(Descripcion) ? null : Descripcion.Trim(),
                        FechaModificacion = DateTime.Now,
                        Editable = true,
                        Eliminado = false
                    };

                    db.Documento.Add(documento);
                    db.SaveChanges();

                    TempData["Mensaje"] = $"Documento '{TituloDoc}' creado exitosamente";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error creando documento: " + ex.Message;
                return RedirectToAction("Create");
            }
        }

        private string CrearDocumentoFisico(string titulo, string descripcion, int tipoDocID)
        {
            if (!Directory.Exists(_carpetaBase))
                Directory.CreateDirectory(_carpetaBase);

            string formato = (tipoDocID == 1) ? "docx" : "xlsx";
            string nombreLimpio = new string(titulo.Where(c => !Path.GetInvalidFileNameChars().Contains(c)).ToArray())
                .Replace(" ", "_")
                .Trim();

            string nombreArchivo = $"{nombreLimpio}_{DateTime.Now:yyyyMMdd_HHmmss}.{formato}";
            string rutaCompleta = Path.Combine(_carpetaBase, nombreArchivo);

            if (formato == "docx")
            {
                CrearDocumentoWord(rutaCompleta, titulo, descripcion);
            }
            else
            {
                string contenido = $"Título: {titulo}\nDescripción: {descripcion}\nFecha: {DateTime.Now}";
                System.IO.File.WriteAllText(rutaCompleta, contenido);
            }

            return rutaCompleta;
        }

        private void CrearDocumentoWord(string filePath, string titulo, string descripcion)
        {
            using (WordprocessingDocument doc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document))
            {
                MainDocumentPart mainPart = doc.AddMainDocumentPart();
                mainPart.Document = new Document();
                Body body = new Body();

                // Título
                Paragraph tituloParagraph = new Paragraph();
                Run tituloRun = new Run();
                Text tituloText = new Text(titulo);
                RunProperties tituloProperties = new RunProperties();
                tituloProperties.Append(new Bold());
                tituloProperties.Append(new FontSize() { Val = "32" });
                tituloRun.Append(tituloProperties);
                tituloRun.Append(tituloText);
                tituloParagraph.Append(tituloRun);
                body.Append(tituloParagraph);

                // Descripción
                if (!string.IsNullOrEmpty(descripcion))
                {
                    body.Append(new Paragraph(new Run(new Text(""))));
                    Paragraph descParagraph = new Paragraph();
                    Run descRun = new Run();
                    Text descText = new Text(descripcion);
                    descRun.Append(descText);
                    descParagraph.Append(descRun);
                    body.Append(descParagraph);
                }

                // Fecha
                body.Append(new Paragraph(new Run(new Text(""))));
                Paragraph fechaParagraph = new Paragraph();
                Run fechaRun = new Run();
                Text fechaText = new Text($"Creado el: {DateTime.Now:dd/MM/yyyy HH:mm}");
                RunProperties fechaProperties = new RunProperties();
                fechaProperties.Append(new Italic());
                fechaRun.Append(fechaProperties);
                fechaRun.Append(fechaText);
                fechaParagraph.Append(fechaRun);
                body.Append(fechaParagraph);

                mainPart.Document.Append(body);
                mainPart.Document.Save();
            }
        }
    }
}