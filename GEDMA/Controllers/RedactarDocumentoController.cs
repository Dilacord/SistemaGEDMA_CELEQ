using GEDMA.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace GEDMA.Controllers
{
    public class RedactarDocumentoController : Controller
    {
        private readonly IUsuarioDbContext db;

        public RedactarDocumentoController() : this(new BDGEDMAEntities()) { }

        public RedactarDocumentoController(IUsuarioDbContext context)
        {
            db = context;
        }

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
                var stream = (documento.Archivo?.InputStream) ?? throw new Exception("El stream del archivo es nulo.");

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
        public ActionResult Descargar(string nombre = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nombre))
                {
                    TempData["Mensaje"] = "No se recibió el nombre del machote.";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Redactar");
                }

                string ruta = Server.MapPath("~/Models/Machotes/" + nombre);

                if (!System.IO.File.Exists(ruta))
                {
                    TempData["Mensaje"] = "El archivo no existe.";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Redactar");
                }

                string tipoContenido;
                switch (Path.GetExtension(ruta).ToLower())
                {
                    case ".pdf":
                        tipoContenido = "application/pdf";
                        break;
                    case ".doc":
                        tipoContenido = "application/msword";
                        break;
                    case ".docx":
                        tipoContenido = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                        break;
                    case ".xls":
                        tipoContenido = "application/vnd.ms-excel";
                        break;
                    case ".xlsx":
                        tipoContenido = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        break;
                    default:
                        tipoContenido = "application/octet-stream";
                        break;
                }

                return File(ruta, tipoContenido, Path.GetFileName(ruta));
            }
            catch
            {
                TempData["Mensaje"] = "Algo salió mal al descargar el machote.";
                TempData["Tipo"] = "warning";
                return RedirectToAction("Redactar");
            }
        }
        //------------------------------Descargar documento------------------------------------------------------------
        public ActionResult DescargarDocumento(int? id)
        {
            try
            {
                if (id == null)
                {
                    TempData["Mensaje"] = "No se recibió el documento a descargar.";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Index");
                }

                Documento documento = db.Documento.FirstOrDefault(d => d.DocumentoID == id && d.Eliminado == false);

                if (documento == null)
                {
                    TempData["Mensaje"] = "No se encontró el documento.";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Index");
                }

                if (documento.Archivo == null || documento.Archivo.Length == 0)
                {
                    TempData["Mensaje"] = "El documento no tiene archivo para descargar.";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Index");
                }

                string extension = documento.FormatoDoc ?? "";

                if (!string.IsNullOrWhiteSpace(extension) && !extension.StartsWith("."))
                    extension = "." + extension;

                string nombreArchivo = documento.TituloDoc + extension;
                string tipoContenido = "application/octet-stream";

                switch (extension.ToLower())
                {
                    case ".pdf":
                        tipoContenido = "application/pdf";
                        break;
                    case ".doc":
                        tipoContenido = "application/msword";
                        break;
                    case ".docx":
                        tipoContenido = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                        break;
                    case ".xls":
                        tipoContenido = "application/vnd.ms-excel";
                        break;
                    case ".xlsx":
                        tipoContenido = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        break;
                }

                return File(documento.Archivo, tipoContenido, nombreArchivo);
            }
            catch
            {
                TempData["Mensaje"] = "Algo salió mal al descargar el documento.";
                TempData["Tipo"] = "warning";
                return RedirectToAction("Index");
            }
        }
        //---------------------------------------------------------------------------------------------------------

        public ActionResult AnularDocumento(int documentoID)
        {
            try
            {
                Documento documento = db.Documento.First(doc => doc.DocumentoID == documentoID);

                int idEstado = db.EstadoDocumento.First(estadoDoc => estadoDoc.NomEstado == "Anulado").EstadoDocID;

                documento.EstadoDocID = idEstado;

                db.Entry(documento).State = EntityState.Modified;
                db.SaveChanges();

                TempData["Mensaje"] = "Documento anulado exitosamente.";
                TempData["Tipo"] = "success";
            }
            catch
            {
                TempData["Mensaje"] = "Algo salió mal, inténtelo nuevamente.";
                TempData["Tipo"] = "warning";
            }

            return RedirectToAction("Index", "RedactarDocumento");
        }

        public JsonResult EliminarDocumento(int documentoID, string motivo)
        {
            try
            {
                Documento documento = db.Documento.First(doc => doc.DocumentoID == documentoID);

                string estado = db.EstadoDocumento.First(e => e.EstadoDocID == documento.EstadoDocID).NomEstado;

                if (estado == "Despachado")
                {
                    TempData["Mensaje"] = "No es posible eliminar un documento que fue despachado.";
                    TempData["Tipo"] = "warning";
                    return Json(false, JsonRequestBehavior.AllowGet);
                }

                int estadoEliminado = db.EstadoDocumento.First(e => e.NomEstado == "Eliminado").EstadoDocID;

                //actualizar campos
                documento.EstadoDocID = estadoEliminado;
                documento.Eliminado = true;
                documento.FechaEliminacion = DateTime.Now;
                documento.MotivoEliminacion = motivo;

                db.Entry(documento).State = EntityState.Modified;
                db.SaveChanges();

                TempData["Mensaje"] = "Documento enviado a la papelera correctamente.";
                TempData["Tipo"] = "success";
                return Json(true, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                TempData["Mensaje"] = "Algo salió mal al eliminar el documento.";
                TempData["Tipo"] = "warning";
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Aprobar(int documentoID)
        {
            try
            {
                Documento documento = db.Documento.First(doc => doc.DocumentoID == documentoID);
                int idEstado;
                string estado = db.EstadoDocumento.First(estadoDoc => estadoDoc.EstadoDocID == documento.EstadoDocID).NomEstado;
                if (estado == "Despachado")
                {
                    idEstado = db.EstadoDocumento.First(estadoDoc => estadoDoc.NomEstado == "Anulado").EstadoDocID;

                    documento.EstadoDocID = idEstado;

                    db.Entry(documento).State = EntityState.Modified;
                    db.SaveChanges();

                    TempData["Mensaje"] = "Documento aprobado exitosamente.";
                    TempData["Tipo"] = "success";
                }

                TempData["Mensaje"] = "No es posible aprobar el documento .";
                TempData["Tipo"] = "warning";
                return RedirectToAction("Index", "RedactarDocumento");
            }
            catch
            {
                TempData["Mensaje"] = "Algo salió mal, inténtelo nuevamente.";
                TempData["Tipo"] = "warning";
            }

            return RedirectToAction("Index", "RedactarDocumento");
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

        public JsonResult ObtengaDdlPermisosDocumentos()
        {
            List<SelectListItem> permisosDdl = new List<SelectListItem>();

            List<PermisoDocumento> permisos = db.PermisoDocumento.OrderBy(permiso => permiso.NombrePermisoDoc).ToList();

            foreach (PermisoDocumento permiso in permisos)
            {
                permisosDdl.Add(new SelectListItem()
                {
                    Text = permiso.NombrePermisoDoc,
                    Selected = false,
                    Value = permiso.PermisoDocID.ToString()
                });
            }

            return Json(permisosDdl, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ObtengaDdlUsuarios()
        {
            Usuario usuarioSesion = (Usuario)Session["Usuario"];

            List<SelectListItem> usuariosDdl = new List<SelectListItem>()
            {
                new SelectListItem()
                {
                    Text = "Seleccione un usuario",
                    Selected = true,
                    Value = "0"
                }
            };

            List<Usuario> usuarios = db.Usuario.Where(u => u.UsuarioID != usuarioSesion.UsuarioID).OrderBy(usuario => usuario.NomCompleto).ToList();

            foreach (Usuario usuario in usuarios)
            {
                usuariosDdl.Add(new SelectListItem()
                {
                    Text = usuario.NomCompleto,
                    Selected = false,
                    Value = usuario.UsuarioID.ToString()
                });
            }

            return Json(usuariosDdl, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ObtengaDocumentosPorUsuario()
        {
            try
            {
                Usuario usuario = (Usuario)Session["Usuario"];
                if (usuario == null)
                {
                    return Json(new List<DocumentoListar>(), JsonRequestBehavior.AllowGet);
                }

                int idUsuario = usuario.UsuarioID;

                // IDs de documentos asignados al usuario
                var assignedIds = db.DocumentosAsignados.Where(a => a.UsuarioAsignadoID == idUsuario).Select(a => a.DocumentoID);

                List<DocumentoListar> listaDocumentos = db.Documento
                    .Where(documento => (documento.Eliminado == false || documento.Eliminado == null)
                                        && (documento.EstadoDocumento == null || (documento.EstadoDocumento.EsFinal.HasValue ? documento.EstadoDocumento.EsFinal.Value == false : true))
                                        && (documento.UsuarioAutorID == idUsuario || assignedIds.Contains(documento.DocumentoID)))
                    .OrderByDescending(documento => documento.FechaCreacion)
                    .Select(documento => new DocumentoListar()
                    {
                        DocumentoID = documento.DocumentoID,
                        TituloDoc = documento.TituloDoc,
                        CuerpoDoc = documento.CuerpoDoc,
                        FormatoDoc = documento.FormatoDoc,
                        FechaCreacion = documento.FechaCreacion,
                        FechaModificacion = documento.FechaModificacion,
                        Estado = db.EstadoDocumento.FirstOrDefault(estado => estado.EstadoDocID == documento.EstadoDocID).NomEstado,
                        UsuarioAutorID = documento.UsuarioAutorID
                        // NO enviar Archivo aquí
                    })
                    .ToList();

                return Json(listaDocumentos, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    error = true,
                    mensaje = ex.Message,
                    detalle = ex.InnerException != null ? ex.InnerException.Message : ""
                }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult AsigneUsuariosDocumentos(AsignarDocumento asignarDocumento)
        {
            try
            {
                DateTime fechaActual = DateTime.Now;
                int idUsuarioPropietario = ((Usuario)Session["Usuario"]).UsuarioID;

                var asignacionesPrevias = db.DocumentosAsignados.Where(documento => documento.DocumentoID == asignarDocumento.IdDocumento).ToList();
                foreach (var asig in asignacionesPrevias)
                    db.DocumentosAsignados.Remove(asig);

                foreach (UsuarioPermisos usuarioPermisos in asignarDocumento.UsuariosPermisos)
                {
                    foreach (int idPermiso in usuarioPermisos.IdsPermiso)
                    {
                        DocumentosAsignados documentosAsignados = new DocumentosAsignados()
                        {
                            UsuarioAsignadoID = usuarioPermisos.IdUsuario,
                            UsuarioPropietarioID = idUsuarioPropietario,
                            DocumentoID = asignarDocumento.IdDocumento,
                            PermisoDocID = idPermiso,
                            FechaAsignacion = fechaActual
                        };

                        db.DocumentosAsignados.Add(documentosAsignados);
                    }
                }

                db.SaveChanges();

                TempData["Mensaje"] = "Usuarios y permisos asignados correctamente.";
                TempData["Tipo"] = "success";
            }
            catch
            {
                TempData["Mensaje"] = "Algo salió mal al asignar usuarios y sus permisos al documento.";
                TempData["Tipo"] = "warning";
            }

            return Json(true, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ObtengaUsuariosPermisosDocumento(int documentoID)
        {
            List<UsuarioPermisosListar> usuarioPermisosListar = new List<UsuarioPermisosListar>();

            try
            {
                List<DocumentosAsignados> documentosAsignados = db.DocumentosAsignados.Where(documento => documento.DocumentoID == documentoID).ToList();
                List<int> idsUsuariosAsignados = documentosAsignados.Select(documento => documento.UsuarioAsignadoID).Distinct().ToList();

                foreach (int idUsuarioAsignado in idsUsuariosAsignados)
                {
                    List<int> idsPermiso = documentosAsignados.Where(dA => dA.UsuarioAsignadoID == idUsuarioAsignado).Select(documento => documento.PermisoDocID).ToList();
                    string permisosTexto = string.Join(",", db.PermisoDocumento.Where(permiso => idsPermiso.Contains(permiso.PermisoDocID)).Select(permiso => permiso.NombrePermisoDoc).ToList());
                    string usuario = db.Usuario.First(u => u.UsuarioID == idUsuarioAsignado).NomCompleto;

                    usuarioPermisosListar.Add(new UsuarioPermisosListar()
                    {
                        Usuario = usuario,
                        Permisos = permisosTexto,
                        IdUsuario = idUsuarioAsignado,
                        IdsPermiso = idsPermiso
                    });
                }
            }
            catch
            {
                usuarioPermisosListar = new List<UsuarioPermisosListar>();
            }

            return Json(usuarioPermisosListar, JsonRequestBehavior.AllowGet);
        }
    }
}