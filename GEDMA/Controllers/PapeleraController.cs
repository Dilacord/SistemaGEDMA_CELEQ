
using GEDMA.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace GEDMA.Controllers
{
    public class PapeleraController : Controller
    {
        private readonly IUsuarioDbContext db;
        public PapeleraController() : this(new BDGEDMAEntities()) { }

        public PapeleraController(IUsuarioDbContext context)
        {  
            db = context; 
        }

        public  ActionResult Index()
        {
            Usuario usuario = (Usuario)Session["Usuario"];
            if (usuario == null)
            {
                return RedirectToAction("Login", "Autenticacion");
            }

            ViewBag.Mensaje = TempData["Mensaje"];
            ViewBag.Tipo = TempData["Tipo"];
            return View();
        }


        [HttpGet]
        public JsonResult ObtenerDocumentosEliminados()
        {
            try
            {
                Usuario usuario = (Usuario)Session["Usuario"];
                if(usuario == null)
                {
                    return Json(new List<DocumentoPapeleraListar>(), JsonRequestBehavior.AllowGet);
                }

                int idUsuario = usuario.UsuarioID;

                var documentosQuery = db.Documento
                    .Where(d => d.Eliminado == true
                                && d.UsuarioAutorID == idUsuario
                                && d.EstadoDocumento.NomEstado != "EliminadoDefinitivo")
                    .OrderByDescending(d => d.FechaEliminacion)
                    .Select(d => new
                    {
                        d.DocumentoID,
                        d.TituloDoc,
                        d.CuerpoDoc,
                        d.FormatoDoc,
                        d.FechaCreacion,
                        FechaEliminacion = d.FechaEliminacion ?? DateTime.Now,
                        d.MotivoEliminacion,
                        EstadoActual = d.EstadoDocumento.NomEstado
                    })
                    .ToList(); 

                var documentosEliminados = documentosQuery.Select(d => new DocumentoPapeleraListar

                {
                    DocumentoID = d.DocumentoID,
                    TituloDoc = d.TituloDoc,
                    CuerpoDoc = d.CuerpoDoc,
                    FormatoDoc = d.FormatoDoc,
                    FechaCreacion = d.FechaCreacion,
                    FechaEliminacion = d.FechaEliminacion,
                    MotivoEliminacion = d.MotivoEliminacion,
                    EstadoActual = d.EstadoActual,
                    DiasRestantesRetencion = CalcularDiasRestantesRetencion(d.FechaCreacion) // ← Cálculo en C#
                }).ToList();

                return Json(documentosEliminados, JsonRequestBehavior.AllowGet);
            }

            catch (Exception ex)
            {
                return Json(new { error = true, mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult RestaurarDocumento(int documentoID)
        {
            try
            {
                var documento = db.Documento.FirstOrDefault(d => d.DocumentoID == documentoID && d.Eliminado == true);

                if (documento == null)
                {
                    TempData["Mensaje"] = "El documento no existe o no está en la papelera.";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Index", "Papelera");
                }

                // Verificar si el documento puede ser restaurado (no debe ser eliminado definitivo)
                string estadoActual = db.EstadoDocumento.FirstOrDefault(e => e.EstadoDocID == documento.EstadoDocID)?.NomEstado;

                if (estadoActual == "EliminadoDefinitivo")
                {
                    TempData["Mensaje"] = "No se puede restaurar un documento eliminado definitivamente.";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Index", "Papelera");
                }
                // Restaurar documento: cambiar estado a su estado anterior o a "Borrador"
                // Buscar un estado activo para restaurar (podría ser "Borrador" o el último estado válido)
                var estadoBorrador = db.EstadoDocumento.FirstOrDefault(e => e.NomEstado == "Borrador");

                documento.Eliminado = false;
                documento.EstadoDocID = estadoBorrador?.EstadoDocID ?? 1;
                documento.FechaEliminacion = null;

                db.Entry(documento).State = EntityState.Modified;
                db.SaveChanges();

                TempData["Mensaje"] = "Documento restaurado exitosamente.";
                TempData["Tipo"] = "success";

                return RedirectToAction("Index", "Papelera");
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = $"Error al restaurar: {ex.Message}";
                TempData["Tipo"] = "warning";
                return RedirectToAction("Index", "Papelera");
            }
        }

        public ActionResult EliminarDefinitivamente(int documentoID)
        {
            try
            {
                var documento = db.Documento.FirstOrDefault(d => d.DocumentoID == documentoID && d.Eliminado == true);

                if (documento == null)
                {
                    TempData["Mensaje"] = "El documento no existe o no está en la papelera.";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Index", "Papelera");
                }

                // Verificar período de retención (5 años desde creación)
                DateTime fechaLimite = documento.FechaCreacion.AddYears(5);

                if (DateTime.Now < fechaLimite)
                {
                    int diasRestantes = (int)(fechaLimite - DateTime.Now).TotalDays;
                    TempData["Mensaje"] = $"No se puede eliminar definitivamente. El documento debe permanecer {diasRestantes} días más en la papelera por políticas de retención documental (mínimo 5 años desde su creación).";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Index", "Papelera");
                }

                // Verificar que el documento no esté asociado a otras tablas (opcional, según reglas de negocio)
                // Si tiene dependencias, podrías decidir no eliminarlo o eliminarlas en cascada
                bool tieneDependencias = db.DocumentosAsignados.Any(da => da.DocumentoID == documentoID);

                if (tieneDependencias)
                {
                    var asignaciones = db.DocumentosAsignados.Where(da => da.DocumentoID == documentoID).ToList();
                    ((DbSet<DocumentosAsignados>)db.DocumentosAsignados).RemoveRange(asignaciones);
                }


                // Cambiar estado a "EliminadoDefinitivo" en lugar de borrar físicamente
                var estadoEliminadoDef = db.EstadoDocumento.FirstOrDefault(e => e.NomEstado == "EliminadoDefinitivo");

                if (estadoEliminadoDef != null)
                {
                    documento.EstadoDocID = estadoEliminadoDef.EstadoDocID;
                    db.Entry(documento).State = EntityState.Modified;
                }
                else
                {
                    db.Documento.Remove(documento);
                }

                db.SaveChanges();


                TempData["Mensaje"] = "Documento eliminado definitivamente del sistema.";
                TempData["Tipo"] = "success";

                return RedirectToAction("Index", "Papelera");
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = $"Error al eliminar: {ex.Message}";
                TempData["Tipo"] = "warning";
                return RedirectToAction("Index", "Papelera" );
            }
        }


        public JsonResult VaciarPapelera()
        {
            try
            {
                Usuario usuario = (Usuario)Session["Usuario"];
                int idUsuario = usuario.UsuarioID;
                DateTime fechaLimite = DateTime.Now.AddYears(-5);
                var estadoEliminadoDef = db.EstadoDocumento.FirstOrDefault(e => e.NomEstado == "EliminadoDefinitivo");

                var documentosAEliminar = db.Documento
                    .Where(d => d.Eliminado == true
                                && d.UsuarioAutorID == idUsuario
                                && d.FechaCreacion <= fechaLimite
                                && d.EstadoDocID != estadoEliminadoDef.EstadoDocID)
                    .ToList();

                if (!documentosAEliminar.Any())
                {
                    TempData["Mensaje"] = "No hay documentos que cumplan el período de retención para eliminar.";
                    TempData["Tipo"] = "info";
                    return Json(true, JsonRequestBehavior.AllowGet);
                }

                int contador = 0;

                foreach (var doc in documentosAEliminar)
                {
                    if (estadoEliminadoDef != null)
                    {
                        doc.EstadoDocID = estadoEliminadoDef.EstadoDocID;
                        db.Entry(doc).State = EntityState.Modified;
                    }
                    else
                    {
                        db.Documento.Remove(doc);
                    }
                    contador++;
                }

                db.SaveChanges();

                TempData["Mensaje"] = $"Se eliminaron definitivamente {contador} documentos.";
                TempData["Tipo"] = "success";

                return Json(true, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = $"Error al vaciar la papelera: {ex.Message}";
                TempData["Tipo"] = "warning";
                return Json(false, JsonRequestBehavior.AllowGet);
            }

        }


        private int CalcularDiasRestantesRetencion(DateTime fechaCreacion)
        {
            DateTime fechaLimite = fechaCreacion.AddYears(5);
            if (DateTime.Now >= fechaLimite)
                return 0;

            return (int)(fechaLimite - DateTime.Now).TotalDays;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }



        [HttpGet]
        public JsonResult VerificarDocumentosEnPapelera()
        {
            try
            {
                Usuario usuario = (Usuario)Session["Usuario"];
                if (usuario == null)
                {
                    return Json(new { tieneDocumentos = false, cantidad = 0 }, JsonRequestBehavior.AllowGet);
                }

                int idUsuario = usuario.UsuarioID;

                var cantidad = db.Documento
                    .Count(d => d.Eliminado == true
                                && d.UsuarioAutorID == idUsuario
                                && d.EstadoDocumento.NomEstado != "EliminadoDefinitivo");

                return Json(new { tieneDocumentos = cantidad > 0, cantidad }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { tieneDocumentos = false, cantidad = 0, error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }



}


