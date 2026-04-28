using GEDMA.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;

namespace GEDMA.Controllers
{
    public class DespachoController:Controller
    {
        private IUsuarioDbContext db;

        public DespachoController() : this(new BDGEDMAEntities()) { }

        public DespachoController(IUsuarioDbContext context)
        {
            db = context;
        }

        // Acción GET: muestra el formulario de despacho
        public ActionResult Despachar(string documentoId)
        {
            ViewBag.DocumentoId = documentoId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Despachar(
            string documentoId, // IDs separados por ;
            string destinatarios,
            string mensaje,
            bool? urgente,
            string tipoDespacho
        )
        {
            var documentoIds = documentoId.Split(';').Select(id => int.Parse(id)).ToList();

            foreach (var docId in documentoIds)
            {
                var documento = db.Documento.Find(docId);
                if (documento == null)
                    continue; 

                // 1. Actualizar estado del documento
                documento.EstadoDocID = ObtenerEstadoDespachadoId();
                documento.Urgente = urgente?? false;
                db.SaveChanges();

                // 2. Registrar el despacho
                var despacho = new DespachoDocumento
                {
                    DocumentoID = documento.DocumentoID,
                    TipoDespacho = tipoDespacho,
                    FechaDespacho = DateTime.Now
                };
                db.DespachoDocumento.Add(despacho);
                db.SaveChanges();

                // 3. Registrar destinatarios y notificar
                var correos = destinatarios.Split(';');
                foreach (var correo in correos)
                {
                    var correoTrim = correo.Trim();
                    if (!string.IsNullOrWhiteSpace(correoTrim))
                    {
                        var destinatario = new DestinatarioDocumento
                        {
                            DespachoDocID = despacho.DespachoDocID,
                            DocumentoID = documento.DocumentoID 
                        };
                        db.DestinatarioDocumento.Add(destinatario);
                        db.DestinatarioDocumento.Add(destinatario);

                        EnviarCorreoDespacho(correoTrim, mensaje, documento, urgente ?? false, tipoDespacho);
                    }
                }
                db.SaveChanges();
            }

            TempData["Mensaje"] = "Documento(s) despachado(s) correctamente.";
            return Json(new { success = true, mensaje = "Documento(s) despachado(s) correctamente." });
        }

        private int ObtenerEstadoDespachadoId()
        {
            var estado = db.EstadoDocumento.FirstOrDefault(e => e.NomEstado == "Despachado");
            return estado != null ? estado.EstadoDocID : 0;
        }

        private int ObtenerUsuarioActualId()
        {
            var usuario = Session["usuario"] as Usuario;
            return usuario != null ? usuario.UsuarioID : 0;
        }

        private void EnviarCorreoDespacho(string correoDestino, string mensaje, Documento documento, bool urgente, string tipoDespacho)
        {
            try
            {
                MailMessage correo = new MailMessage
                {
                    From = new MailAddress("gedmaceleq@gmail.com", "GEDMA-CELEQ")
                };
                correo.To.Add(correoDestino);
                correo.Subject = $"Despacho de documento: {documento.TituloDoc} {(urgente ? "[URGENTE]" : "")}";
                correo.Body = $"Se le ha despachado el documento \"{documento.TituloDoc}\".\n\n{mensaje}\n";
                correo.IsBodyHtml = false;

                if (documento.Archivo != null)
                {
                    // Usa el nombre del documento y el formato para el adjunto
                    var nombreArchivo = documento.TituloDoc + documento.FormatoDoc;
                    correo.Attachments.Add(new Attachment(new MemoryStream(documento.Archivo), nombreArchivo));
                }

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new System.Net.NetworkCredential("gedmaceleq@gmail.com", "lmni xryd nahx sbsh"),
                    EnableSsl = true
                };
                smtp.Send(correo);
            }
            catch (Exception ex)
            {
                
            }
        }
    }
}

