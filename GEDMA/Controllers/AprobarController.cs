using System.Collections.Generic;
using GEDMA.Models;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;

namespace GEDMA.Controllers
{
    public class AprobarController : Controller
    {
        private readonly BDGEDMAEntities db = new BDGEDMAEntities();

        public ActionResult Index()
        {
            Usuario usuario = (Usuario)Session["Usuario"];

            if (usuario == null)
                return RedirectToAction("Login", "Autenticacion");

            ViewBag.Mensaje = TempData["Mensaje"];
            ViewBag.Tipo = TempData["Tipo"];

            return View();
        }

        public JsonResult ObtenerDocumentos(string filtro = "")
        {
            try
            {
                var documentos = db.Documento
                    .Where(d => d.Eliminado != true &&
                                d.EstadoDocumento.NomEstado == "Despachado" &&
                                (d.TituloDoc.Contains(filtro) ||
                                 d.CuerpoDoc.Contains(filtro) ||
                                 d.FormatoDoc.Contains(filtro)))
                    .OrderByDescending(d => d.FechaCreacion)
                    .Select(d => new AprobarDocumento
                    {
                        DocumentoID = d.DocumentoID,
                        TituloDoc = d.TituloDoc,
                        CuerpoDoc = d.CuerpoDoc,
                        FormatoDoc = d.FormatoDoc,
                        FechaCreacion = d.FechaCreacion,
                        FechaModificacion = d.FechaModificacion,
                        Estado = "Despachado",
                        UsuarioAutorID = d.UsuarioAutorID,

                        Autor = db.Usuario
                            .Where(u => u.UsuarioID == d.UsuarioAutorID)
                            .Select(u => u.NomCompleto)
                            .FirstOrDefault()
                    })
                    .ToList();

                return Json(documentos, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    error = true,
                    mensaje = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
        //----------------------------------------------- Aprobar documento
        public ActionResult AprobarDoc(int documentoID)
        {
            try
            {
                Usuario usuarioSesion = (Usuario)Session["Usuario"];

                if (usuarioSesion == null)
                    return RedirectToAction("Login", "Autenticacion");

                Documento documento = db.Documento
                    .FirstOrDefault(d => d.DocumentoID == documentoID);

                if (documento == null)
                {
                    TempData["Mensaje"] = "Documento no encontrado.";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Index", "Aprobar");
                }

                string estadoActual = db.EstadoDocumento
                    .First(e => e.EstadoDocID == documento.EstadoDocID)
                    .NomEstado;


                if (estadoActual != "Despachado")
                {
                    TempData["Mensaje"] = "Solo se pueden aprobar documentos en estado Despachado.";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Index", "Aprobar");
                }


                if (documento.UsuarioAutorID == usuarioSesion.UsuarioID)
                {
                    TempData["Mensaje"] = "No puede aprobar un documento creado por usted mismo.";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Index", "Aprobar");
                }


                int estadoAprobadoID = db.EstadoDocumento
                    .First(e => e.NomEstado == "Aprobado")
                    .EstadoDocID;

                documento.EstadoDocID = estadoAprobadoID;


                documento.FechaAprobacion = DateTime.Now;

                db.Entry(documento).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();

                TempData["Mensaje"] = "Documento aprobado correctamente.";
                TempData["Tipo"] = "success";
            }
            catch
            {
                TempData["Mensaje"] = "Error al aprobar el documento.";
                TempData["Tipo"] = "danger";
            }

            return RedirectToAction("Index");
        }
    }
}