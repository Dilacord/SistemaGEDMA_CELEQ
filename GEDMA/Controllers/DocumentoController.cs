using GEDMA.Models;
using System.Data;
using System.Net;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System;



//namespace GEDMA.Controllers
//{
//    public class DocumentoController :Controller
//    {
//        private BDGEDMAEntities db = new BDGEDMAEntities();

//        public ActionResult Index()
//        {
//            return View(db.Documento.ToList());
//        }

//        public ActionResult Details(int? id)
//        {
//            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

//            Documento documento = db.Documento.Find(id);
//            if (documento == null) return HttpNotFound();

//            return View(documento);
//        }
//        public ActionResult Aprobar(int id)
//        {

//            var documento = db.Documento.Find(id);

//            if (documento == null)
//                return HttpNotFound();


//            if (db.Documento.Any(u => u.Usuario.UsuarioID == documento.UsuarioAutorID))
//            {
//                ModelState.AddModelError("Documento", "No puede aprobar documentos que haya creado");

//            }
//            else
//            {
//                documento.EstadoDocumento.NomEstado = "Aprobado";
//                db.SaveChanges();

//            }
//            return RedirectToAction("Index");
//        }
//        public ActionResult Rechazar(int id)
//        {

//            var documento = db.Documento.Find(id);

//            if (documento == null)
//                return HttpNotFound();


//            documento.EstadoDocumento.NomEstado = "Rechazado";


//            db.SaveChanges();


//            return RedirectToAction("Index");
//        }
//        protected override void Dispose(bool disposing)
//        {
//            if (disposing) db.Dispose();
//            base.Dispose(disposing);
//        }

//        [HttpPost]
//        public JsonResult ConsultarDocumentos(
//            string texto,         // búsqueda en título o cuerpo
//            int? tipoId,          // tipo de documento
//            DateTime? fechaDesde, // fecha inicial
//            DateTime? fechaHasta, // fecha final
//            int? estadoId         // estado del documento
//        )
//        {
//            var usuarioActual = Session["usuario"] as Usuario;
//            var documentos = db.Documento.AsQueryable();

//            // Filtrado por criterios
//            if (!string.IsNullOrEmpty(texto))
//                documentos = documentos.Where(d => d.TituloDoc.Contains(texto) || d.CuerpoDoc.Contains(texto));
//            if (tipoId.HasValue)
//                documentos = documentos.Where(d => d.TipoDocID == tipoId.Value);
//            if (fechaDesde.HasValue)
//                documentos = documentos.Where(d => d.FechaCreacion >= fechaDesde.Value);
//            if (fechaHasta.HasValue)
//                documentos = documentos.Where(d => d.FechaCreacion <= fechaHasta.Value);
//            if (estadoId.HasValue)
//                documentos = documentos.Where(d => d.EstadoDocID == estadoId.Value);

//            // Permisos: solo visualización si no tiene acceso
//            var resultado = documentos
//                .Select(d => new
//                {
//                    d.DocumentoID,
//                    d.TituloDoc,
//                    d.CuerpoDoc,
//                    d.FechaCreacion,
//                    Tipo = d.TipoDocumento.NomTipo,
//                    Estado = d.EstadoDocumento.NomEstado,
//                    Permiso = db.PermisoDocumento.Any(p => p.DocumentoID == d.DocumentoID && p.UsuarioID == usuarioActual.UsuarioID)
//                })
//                .OrderByDescending(d => d.FechaCreacion)
//                .ToList();

//            //// Marcar documentos sin permiso
//            //foreach (var doc in resultado)
//            //{
//            //    if (!doc.Permiso)
//            //    {
//            //        doc.CuerpoDoc = "No tienes permisos para este documento. Solo puedes visualizarlo.";
//            //    }
//            //}

//            return Json(resultado, JsonRequestBehavior.AllowGet);
//        }
//    }


//}


//namespace GEDMA.Controllers
//{
//    public class Buscar_DocumentosController : Controller
//    {
//        private BDGEDMAEntities db = new BDGEDMAEntities();

//        public ActionResult Index()
//        {
//            // Página de listado/búsqueda (vista existente: RedactarDocumento/Index)
//            return View();
//        }

//        // POST: Documento/ConsultarDocumentos
//        // Busca por texto (título o contenido), nombre de archivo (título), tipo; soporta paginación y orden.
//        [HttpPost]
//        public JsonResult ConsultarDocumentos(
//            string texto,                // texto libre (título o cuerpo)
//            string nombreArchivo,        // búsqueda en nombre/ título del archivo
//            int? tipoId = null,          // filtro por tipo de documento
//            DateTime? fechaDesde = null, // filtro por fecha desde
//            DateTime? fechaHasta = null, // filtro por fecha hasta
//            string sort = "date",        // 'date' o 'relevance'
//            int page = 1,
//            int pageSize = 20
//        )
//        {
//            var usuarioActual = Session["usuario"] as Usuario;
//            if (usuarioActual == null)
//            {
//                return Json(new { Results = new List<object>(), TotalCount = 0 }, JsonRequestBehavior.AllowGet);
//            }

//            // Normalizar entradas
//            string q = string.IsNullOrWhiteSpace(texto) ? null : texto.Trim().ToLower();
//            string qNombre = string.IsNullOrWhiteSpace(nombreArchivo) ? null : nombreArchivo.Trim().ToLower();

//            // Base de documentos (excluimos marcados como eliminados si aplica)
//            var documentos = db.Documento.AsQueryable();

//            // Filtros por tipo/fecha
//            if (tipoId.HasValue && tipoId.Value != 0)
//                documentos = documentos.Where(d => d.TipoDocID == tipoId.Value);

//            if (fechaDesde.HasValue)
//                documentos = documentos.Where(d => d.FechaCreacion >= fechaDesde.Value);

//            if (fechaHasta.HasValue)
//                documentos = documentos.Where(d => d.FechaCreacion <= fechaHasta.Value);

//            // Filtro por texto parcial (título o cuerpo)
//            if (!string.IsNullOrEmpty(q))
//            {
//                documentos = documentos.Where(d =>
//                    (d.TituloDoc ?? "").ToLower().Contains(q) ||
//                    (d.CuerpoDoc ?? "").ToLower().Contains(q)
//                );
//            }

//            // Filtro por nombre/archivo (lo mapeamos al título en este sistema)
//            if (!string.IsNullOrEmpty(qNombre))
//            {
//                documentos = documentos.Where(d =>
//                    (d.TituloDoc ?? "").ToLower().Contains(qNombre)
//                );
//            }

//            // Total antes de paginar
//            int totalCount = documentos.Count();

//            // Proyección con cálculo simple de relevancia y chequeo de permisos
//            // Nota: proyectamos CuerpoDoc sólo para la página solicitada (evita traer cuerpos de todos)
//            var meta = documentos
//                .Select(d => new
//                {
//                    d.DocumentoID,
//                    d.TituloDoc,
//                    d.CuerpoDoc,
//                    d.FormatoDoc,
//                    d.FechaCreacion,
//                    Tipo = d.TipoDocumento.NomTipo,
//                    Estado = d.EstadoDocumento.NomEstado,
//                    // Puntaje simple: título +3, cuerpo +1, nombreArchivo +2
//                    Score = (q == null ? 0 :
//                                ((d.TituloDoc ?? "").ToLower().Contains(q) ? 3 : 0)
//                                + ((d.CuerpoDoc ?? "").ToLower().Contains(q) ? 1 : 0))
//                            + (qNombre == null ? 0 : ((d.TituloDoc ?? "").ToLower().Contains(qNombre) ? 2 : 0)),
//                    TienePermiso = db.PermisoDocumento.Any(p => p.DocumentoID == d.DocumentoID && p.UsuarioID == usuarioActual.UsuarioID)
//                });

//            // Ordenamiento por relevancia o fecha
//            if (sort == "relevance" && (!string.IsNullOrEmpty(q) || !string.IsNullOrEmpty(qNombre)))
//                meta = meta.OrderByDescending(x => x.Score).ThenByDescending(x => x.FechaCreacion);
//            else
//                meta = meta.OrderByDescending(x => x.FechaCreacion);

//            // Paginación (ej.: page=1, pageSize=20)
//            int skip = Math.Max(0, (page - 1)) * Math.Max(1, pageSize);
//            var pageItems = meta.Skip(skip).Take(pageSize).ToList();

//            // Construir resultados: si el usuario no tiene permiso mostramos existencia y mensaje,
//            // si tiene permiso mostramos snippet (descripcion breve) y demás campos.
//            var resultados = pageItems.Select(item => new
//            {
//                DocumentoID = item.DocumentoID,
//                Titulo = item.TituloDoc,
//                FechaCreacion = item.FechaCreacion,
//                Tipo = item.Tipo,
//                Estado = item.Estado,
//                Permiso = item.TienePermiso,
//                // Si tiene permiso incluimos snippet generado a partir del cuerpo; si no, mostramos mensaje indicativo.
//                DescripcionCorta = item.TienePermiso
//                    ? GenerarSnippet(item.CuerpoDoc)
//                    : "Existe un documento con este título, pero no tienes permiso para ver su contenido.",
//                Relevancia = item.Score
//            }).ToList();

//            return Json(new { Results = resultados, TotalCount = totalCount }, JsonRequestBehavior.AllowGet);
//        }

//        // Generar un texto breve (snippet) para mostrar en los resultados
//        private string GenerarSnippet(string cuerpo)
//        {
//            if (string.IsNullOrWhiteSpace(cuerpo)) return string.Empty;
//            var texto = cuerpo.Replace("\r", " ").Replace("\n", " ").Trim();
//            const int max = 250;
//            if (texto.Length <= max) return texto;
//            int lastSpace = texto.LastIndexOf(' ', max);
//            if (lastSpace <= 0) lastSpace = max;
//            return texto.Substring(0, lastSpace) + "...";
//        }

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing) db.Dispose();
//            base.Dispose(disposing);
//        }
//    }
//}