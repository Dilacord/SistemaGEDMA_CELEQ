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