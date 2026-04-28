using GEDMA.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Globalization;

namespace GEDMA.Controllers
{
    public class BuscarDocController : Controller
    {

        private IUsuarioDbContext db;

        public BuscarDocController()
        {
            this.db = new BDGEDMAEntities();
        }

        public BuscarDocController(IUsuarioDbContext context)
        {
            this.db = context ?? new BDGEDMAEntities();
        }

        private class SearchItem
        {
            public int DocumentoID { get; set; }
            public string TituloDoc { get; set; }
            public string CuerpoDoc { get; set; }
            public string FormatoDoc { get; set; }
            public DateTime FechaCreacion { get; set; }
            public string Tipo { get; set; }
            public string Estado { get; set; }
            public int Score { get; set; }
            public bool TienePermiso { get; set; }
            public int UsuarioAutorID { get; set; }

            public bool PuedeEliminar { get; set; }
            public bool PuedeAnular { get; set; }
        }

        public ActionResult Index()
        {
            return View();
        }

        // POST: BuscarDoc/ConsultarDocumentos
        [HttpPost]
        public JsonResult ConsultarDocumentos(
            string filter = null,
            string value = null,
            int? tipoId = null,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null,
            string sort = "date",
            int page = 1,
            int pageSize = 20)
        {
            var usuarioActual = Session["usuario"] as Usuario;
            if (usuarioActual == null)
                return Json(new { Results = new List<object>(), TotalCount = 0 }, JsonRequestBehavior.AllowGet);

            bool isAdmin = usuarioActual.RolID == 1004;

            string q = string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            bool qIsFormato = false;
            string qFormato = null;
            DateTime? qFecha = null;
            DateTime? qFechaNext = null;
            if (!string.IsNullOrEmpty(q))
            {
                var allowed = new[] { "pdf", "docx", "xlsx", "png", "jpg", "jpeg", "xml", "ppt", "pptx" };
                var val = q.StartsWith(".") ? q.Substring(1) : q;
                var valLower = val.Trim().ToLowerInvariant();
                if (allowed.Contains(valLower))
                {
                    qIsFormato = true;
                    qFormato = valLower;
                }

                DateTime parsedDateTemp;
                var culture = new CultureInfo("es-CR");
                var formats = new[] { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" };
                bool parsedTemp = DateTime.TryParseExact(q, formats, culture, DateTimeStyles.None, out parsedDateTemp)
                                  || DateTime.TryParse(q, culture, DateTimeStyles.None, out parsedDateTemp)
                                  || DateTime.TryParse(q, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDateTemp);
                if (parsedTemp)
                {
                    qFecha = parsedDateTemp.Date;
                    qFechaNext = qFecha.Value.AddDays(1);
                }
            }

            var documentos = db.Documento.AsQueryable();

            var concreteDb = db as BDGEDMAEntities;
            var eliminarIds = new List<int>();
            var anularIds = new List<int>();
            if (concreteDb != null)
            {
                eliminarIds = concreteDb.PermisoDocumento.Where(p => (p.NombrePermisoDoc ?? "").ToLower().Contains("eliminar")).Select(p => p.PermisoDocID).ToList();
                anularIds = concreteDb.PermisoDocumento.Where(p => (p.NombrePermisoDoc ?? "").ToLower().Contains("anular")).Select(p => p.PermisoDocID).ToList();
            }

            documentos = documentos.Where(d => (d.Eliminado == false || d.Eliminado == null)
                                               && (d.EstadoDocumento == null || (d.EstadoDocumento.EsFinal.HasValue ? d.EstadoDocumento.EsFinal.Value == false : true)));

            if (!isAdmin)
            {
                var usuarioIdLocal = usuarioActual.UsuarioID;
                var assignedIds = db.DocumentosAsignados.Where(a => a.UsuarioAsignadoID == usuarioIdLocal).Select(a => a.DocumentoID);
                documentos = documentos.Where(d => d.UsuarioAutorID == usuarioIdLocal || assignedIds.Contains(d.DocumentoID));
            }

            if (tipoId.HasValue && tipoId.Value != 0)
                documentos = documentos.Where(d => d.TipoDocID == tipoId.Value);

            if (fechaDesde.HasValue)
                documentos = documentos.Where(d => d.FechaCreacion >= fechaDesde.Value);

            if (fechaHasta.HasValue)
                documentos = documentos.Where(d => d.FechaCreacion <= fechaHasta.Value);

            // Validate specific filters server-side
            if (!string.IsNullOrEmpty(filter))
            {
                if (filter == "formato")
                {
                    if (string.IsNullOrWhiteSpace(q))
                        return Json(new { Results = new List<object>(), TotalCount = 0, Error = "Digite un formato: .pdf, .docx, .xlsx, .png, .jpg, .xml, .ppt" }, JsonRequestBehavior.AllowGet);

                    var allowed = new[] { "pdf", "docx", "xlsx", "png", "jpg", "jpeg", "xml", "ppt", "pptx" };
                    var val = q.StartsWith(".") ? q.Substring(1) : q;
                    if (!allowed.Contains(val.Trim().ToLowerInvariant()))
                        return Json(new { Results = new List<object>(), TotalCount = 0, Error = "Digite un formato: .pdf, .docx, .xlsx, .png, .jpg, .xml, .ppt" }, JsonRequestBehavior.AllowGet);
                }

                if (filter == "fecha")
                {
                    if (string.IsNullOrWhiteSpace(q))
                        return Json(new { Results = new List<object>(), TotalCount = 0, Error = "Digite una fecha en formato dd/MM/yyyy" }, JsonRequestBehavior.AllowGet);

                    DateTime parsedDate;
                    var culture = new CultureInfo("es-CR");
                    var formats = new[] { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" };
                    bool parsed = DateTime.TryParseExact(q, formats, culture, DateTimeStyles.None, out parsedDate)
                                  || DateTime.TryParse(q, culture, DateTimeStyles.None, out parsedDate)
                                  || DateTime.TryParse(q, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate);
                    if (!parsed)
                        return Json(new { Results = new List<object>(), TotalCount = 0, Error = "Digite una fecha válida en formato dd/MM/yyyy" }, JsonRequestBehavior.AllowGet);
                }
            }

            if (!string.IsNullOrEmpty(filter) && (!string.IsNullOrEmpty(q) || filter == "asignados"))
            {
                string qLower = null;
                if (!string.IsNullOrEmpty(q)) qLower = q.ToLowerInvariant();

                switch (filter)
                {
                    case "general":
                        if (qIsFormato && qFechaNext.HasValue)
                        {
                            var qFmt = qFormato; // local
                            var qEnd = qFechaNext.Value; // local
                            var qStart = qFecha.Value;
                            documentos = documentos.Where(d => ((d.TituloDoc ?? "").ToLower().Contains(qLower))
                                || ((d.CuerpoDoc ?? "").ToLower().Contains(qLower))
                                || (((d.FormatoDoc ?? "").ToLower() == qFmt) || ((d.FormatoDoc ?? "").ToLower().EndsWith("." + qFmt)) || ((d.FormatoDoc ?? "").ToLower().EndsWith(qFmt)))
                                || (d.FechaCreacion >= qStart && d.FechaCreacion < qEnd)
                                );
                        }
                        else if (qIsFormato)
                        {
                            var qFmt = qFormato;
                            documentos = documentos.Where(d => ((d.TituloDoc ?? "").ToLower().Contains(qLower))
                                || ((d.CuerpoDoc ?? "").ToLower().Contains(qLower))
                                || (((d.FormatoDoc ?? "").ToLower() == qFmt) || ((d.FormatoDoc ?? "").ToLower().EndsWith("." + qFmt)) || ((d.FormatoDoc ?? "").ToLower().EndsWith(qFmt)))
                                );
                        }
                        else if (qFecha.HasValue && qFechaNext.HasValue)
                        {
                            var qStart = qFecha.Value;
                            var qEnd = qFechaNext.Value;
                            documentos = documentos.Where(d => ((d.TituloDoc ?? "").ToLower().Contains(qLower))
                                || ((d.CuerpoDoc ?? "").ToLower().Contains(qLower))
                                || (d.FechaCreacion >= qStart && d.FechaCreacion < qEnd)
                                );
                        }
                        else
                        {
                            documentos = documentos.Where(d => ((d.TituloDoc ?? "").ToLower().Contains(qLower))
                                || ((d.CuerpoDoc ?? "").ToLower().Contains(qLower))
                                );
                        }
                        break;
                    case "nombre":
                    case "titulo":
                        documentos = documentos.Where(d => (d.TituloDoc ?? "").Contains(q));
                        break;
                    case "tipo":
                        documentos = documentos.Where(d => d.TipoDocumento != null && (d.TipoDocumento.NomTipo ?? "").Contains(q));
                        break;
                    case "descripcion":
                        documentos = documentos.Where(d => (d.CuerpoDoc ?? "").Contains(q));
                        break;
                    case "formato":
                        var ext = q.StartsWith(".") ? q.Substring(1) : q;
                        ext = ext.ToLowerInvariant();
                        documentos = documentos.Where(d => ((d.FormatoDoc ?? "").ToLower() == ext) || ((d.FormatoDoc ?? "").ToLower().EndsWith("." + ext)) || ((d.FormatoDoc ?? "").ToLower().EndsWith(ext)));
                        break;
                    case "asignados":
                        var usuarioIdAsignado = usuarioActual.UsuarioID;
                        documentos = documentos.Where(d => d.UsuarioAutorID != usuarioIdAsignado
                                                            && db.DocumentosAsignados.Any(a => a.DocumentoID == d.DocumentoID && a.UsuarioAsignadoID == usuarioIdAsignado));
                        break;
                    case "fecha":
                        DateTime parsedDate;
                        var culture = new CultureInfo("es-CR");
                        var formats = new[] { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" };
                        bool parsed = DateTime.TryParseExact(q, formats, culture, DateTimeStyles.None, out parsedDate)
                                      || DateTime.TryParse(q, culture, DateTimeStyles.None, out parsedDate)
                                      || DateTime.TryParse(q, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate);

                        if (parsed)
                        {
                            var dStart = parsedDate.Date;
                            var dEnd = dStart.AddDays(1);
                            documentos = documentos.Where(d => d.FechaCreacion >= dStart && d.FechaCreacion < dEnd);
                        }
                        break;
                    default:
                        break;
                }
            }

            int totalCount = documentos.Count();

            bool fallbackUsed = false;
            List<Documento> fallbackMatches = null;
            if (totalCount == 0 && !string.IsNullOrEmpty(q))
            {
                const int fallbackLimit = 1000;
                var candidatesQuery = db.Documento
                    .Where(d => (d.Eliminado == false || d.Eliminado == null)
                             && (d.EstadoDocumento == null || (d.EstadoDocumento.EsFinal.HasValue ? d.EstadoDocumento.EsFinal.Value == false : true)));

                if (!isAdmin)
                {
                    var usuarioIdLocal = usuarioActual.UsuarioID;
                    var assignedIds = db.DocumentosAsignados.Where(a => a.UsuarioAsignadoID == usuarioIdLocal).Select(a => a.DocumentoID);
                    candidatesQuery = candidatesQuery.Where(d => d.UsuarioAutorID == usuarioIdLocal || assignedIds.Contains(d.DocumentoID));
                }

                var candidates = candidatesQuery.OrderByDescending(d => d.FechaCreacion).Take(fallbackLimit).ToList();
                var qLower = q.ToLowerInvariant();

                bool qIsFormatoLocal = false;
                string qFormatoLocal = null;
                DateTime? qFechaLocal = null;
                if (!string.IsNullOrEmpty(q))
                {
                    var allowed = new[] { "pdf", "docx", "xlsx", "png", "jpg", "jpeg", "xml", "ppt", "pptx" };
                    var val = q.StartsWith(".") ? q.Substring(1) : q;
                    var valLower = val.Trim().ToLowerInvariant();
                    if (allowed.Contains(valLower))
                    {
                        qIsFormatoLocal = true;
                        qFormatoLocal = valLower;
                    }

                    DateTime parsedDateTemp;
                    var culture = new CultureInfo("es-CR");
                    var formats = new[] { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" };
                    bool parsedTemp = DateTime.TryParseExact(q, formats, culture, DateTimeStyles.None, out parsedDateTemp)
                                      || DateTime.TryParse(q, culture, DateTimeStyles.None, out parsedDateTemp)
                                      || DateTime.TryParse(q, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDateTemp);
                    if (parsedTemp) qFechaLocal = parsedDateTemp.Date;
                }

                if (string.Equals(filter, "general", StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(filter))
                {
                    fallbackMatches = candidates.Where(d => ((d.TituloDoc ?? string.Empty).ToLowerInvariant().IndexOf(qLower, StringComparison.InvariantCulture) >= 0)
                        || ((d.CuerpoDoc ?? string.Empty).ToLowerInvariant().IndexOf(qLower, StringComparison.InvariantCulture) >= 0)
                        || (qIsFormatoLocal && (((d.FormatoDoc ?? string.Empty).ToLowerInvariant() == qFormatoLocal) || ((d.FormatoDoc ?? string.Empty).ToLowerInvariant().EndsWith("." + qFormatoLocal)) || ((d.FormatoDoc ?? string.Empty).ToLowerInvariant().EndsWith(qFormatoLocal)))) )
                        .Where(d => !(qFechaLocal.HasValue) || d.FechaCreacion.Date == qFechaLocal.Value.Date)
                        .ToList();
                }
                else if (string.Equals(filter, "formato", StringComparison.OrdinalIgnoreCase))
                {
                    var ext = q.StartsWith(".") ? q.Substring(1) : q;
                    ext = ext.ToLowerInvariant();
                    fallbackMatches = candidates.Where(d => ((d.FormatoDoc ?? string.Empty).ToLowerInvariant() == ext) || ((d.FormatoDoc ?? string.Empty).ToLowerInvariant().EndsWith("." + ext)) || ((d.FormatoDoc ?? string.Empty).ToLowerInvariant().EndsWith(ext))).ToList();
                }
                else if (string.Equals(filter, "titulo", StringComparison.OrdinalIgnoreCase) || string.Equals(filter, "nombre", StringComparison.OrdinalIgnoreCase))
                {
                    fallbackMatches = candidates.Where(d => ((d.TituloDoc ?? string.Empty).ToLowerInvariant().IndexOf(qLower, StringComparison.InvariantCulture) >= 0)).ToList();
                }
                else if (string.Equals(filter, "descripcion", StringComparison.OrdinalIgnoreCase))
                {
                    fallbackMatches = candidates.Where(d => ((d.CuerpoDoc ?? string.Empty).ToLowerInvariant().IndexOf(qLower, StringComparison.InvariantCulture) >= 0)).ToList();
                }
                else if (string.Equals(filter, "tipo", StringComparison.OrdinalIgnoreCase))
                {
                    fallbackMatches = candidates.Where(d => d.TipoDocumento != null && ((d.TipoDocumento.NomTipo ?? string.Empty).ToLowerInvariant().IndexOf(qLower, StringComparison.InvariantCulture) >= 0)).ToList();
                }
                else
                {
                    fallbackMatches = candidates.Where(d => ((d.TituloDoc ?? string.Empty).ToLowerInvariant().IndexOf(qLower, StringComparison.InvariantCulture) >= 0) || ((d.CuerpoDoc ?? string.Empty).ToLowerInvariant().IndexOf(qLower, StringComparison.InvariantCulture) >= 0) || ((d.FormatoDoc ?? string.Empty).ToLowerInvariant().IndexOf(qLower, StringComparison.InvariantCulture) >= 0) || (d.TipoDocumento != null && (d.TipoDocumento.NomTipo ?? string.Empty).ToLowerInvariant().IndexOf(qLower, StringComparison.InvariantCulture) >= 0)).ToList();
                }

                if (fallbackMatches.Any())
                {
                    fallbackUsed = true;
                    totalCount = fallbackMatches.Count;
                }
            }

            IQueryable<SearchItem> queryProjection = null;
            IEnumerable<SearchItem> fallbackProjection = null;

            if (!fallbackUsed)
            {
                queryProjection = documentos.Select(d => new SearchItem
                {
                    DocumentoID = d.DocumentoID,
                    TituloDoc = d.TituloDoc,
                    CuerpoDoc = d.CuerpoDoc,
                    FormatoDoc = d.FormatoDoc,
                    FechaCreacion = d.FechaCreacion,
                    Tipo = d.TipoDocumento != null ? d.TipoDocumento.NomTipo : null,
                    Estado = d.EstadoDocumento != null ? d.EstadoDocumento.NomEstado : null,
                    Score = (q == null ? 0 :
                                (((d.TituloDoc ?? "").Contains(q) ? 3 : 0)
                                + ((d.CuerpoDoc ?? "").Contains(q) ? 1 : 0)))
                                + (false ? 0 : 0),
                    TienePermiso = (d.UsuarioAutorID == usuarioActual.UsuarioID)
                                   || db.DocumentosAsignados.Any(a => a.DocumentoID == d.DocumentoID && a.UsuarioAsignadoID == usuarioActual.UsuarioID)
                                   || isAdmin,
                    UsuarioAutorID = d.UsuarioAutorID,
                    PuedeEliminar = isAdmin || db.DocumentosAsignados.Any(a => a.DocumentoID == d.DocumentoID && a.UsuarioAsignadoID == usuarioActual.UsuarioID && eliminarIds.Contains(a.PermisoDocID)),
                    PuedeAnular = isAdmin || db.DocumentosAsignados.Any(a => a.DocumentoID == d.DocumentoID && a.UsuarioAsignadoID == usuarioActual.UsuarioID && anularIds.Contains(a.PermisoDocID))
                });
            }
            else
            {
                fallbackProjection = fallbackMatches.Select(d => new SearchItem
                {
                    DocumentoID = d.DocumentoID,
                    TituloDoc = d.TituloDoc,
                    CuerpoDoc = d.CuerpoDoc,
                    FormatoDoc = d.FormatoDoc,
                    FechaCreacion = d.FechaCreacion,
                    Tipo = d.TipoDocumento != null ? d.TipoDocumento.NomTipo : null,
                    Estado = d.EstadoDocumento != null ? d.EstadoDocumento.NomEstado : null,
                    Score = (q == null ? 0 :
                                ((d.TituloDoc ?? string.Empty).IndexOf(q, StringComparison.InvariantCultureIgnoreCase) >= 0 ? 3 : 0)
                                + ((d.CuerpoDoc ?? string.Empty).IndexOf(q, StringComparison.InvariantCultureIgnoreCase) >= 0 ? 1 : 0))
                                + (0),
                    TienePermiso = (d.UsuarioAutorID == usuarioActual.UsuarioID)
                                   || db.DocumentosAsignados.Any(a => a.DocumentoID == d.DocumentoID && a.UsuarioAsignadoID == usuarioActual.UsuarioID)
                                   || isAdmin,
                    UsuarioAutorID = d.UsuarioAutorID,
                    PuedeEliminar = isAdmin || db.DocumentosAsignados.Any(a => a.DocumentoID == d.DocumentoID && a.UsuarioAsignadoID == usuarioActual.UsuarioID && eliminarIds.Contains(a.PermisoDocID)),
                    PuedeAnular = isAdmin || db.DocumentosAsignados.Any(a => a.DocumentoID == d.DocumentoID && a.UsuarioAsignadoID == usuarioActual.UsuarioID && anularIds.Contains(a.PermisoDocID))
                });
            }

            bool hasQuery = !string.IsNullOrEmpty(q);

            // Ordering
            IEnumerable<SearchItem> ordered;
            if (!fallbackUsed)
            {
                ordered = hasQuery && sort == "relevance"
                    ? queryProjection.OrderByDescending(x => x.Score).ThenByDescending(x => x.FechaCreacion)
                    : queryProjection.OrderByDescending(x => x.FechaCreacion);
            }
            else
            {
                ordered = hasQuery && sort == "relevance"
                    ? fallbackProjection.OrderByDescending(x => x.Score).ThenByDescending(x => x.FechaCreacion)
                    : fallbackProjection.OrderByDescending(x => x.FechaCreacion);
            }

            page = Math.Max(1, page);
            pageSize = Math.Max(1, pageSize);
            int skip = (page - 1) * pageSize;

            var pageItems = ordered.Skip(skip).Take(pageSize).ToList();

            var resultados = pageItems.Select(item => new
            {
                DocumentoID = item.DocumentoID,
                Titulo = item.TituloDoc,
                FechaCreacion = item.FechaCreacion.ToString("o"),
                Tipo = item.Tipo,
                Estado = item.Estado,
                Permiso = item.TienePermiso,
                DescripcionCorta = item.TienePermiso ? GenerarSnippet(item.CuerpoDoc) : "Existe un documento con este título, pero no tienes permiso para ver su contenido.",
                Relevancia = item.Score,
                UsuarioAutorID = item.UsuarioAutorID,
                EsPropietario = item.UsuarioAutorID == usuarioActual.UsuarioID,
                PuedeEliminar = item.PuedeEliminar,
                PuedeAnular = item.PuedeAnular
            }).ToList();

            return Json(new
            {
                Results = resultados,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                FallbackUsed = fallbackUsed
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult AuthAndGetAssigned(string usuario, string contrasenia)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasenia))
                    return Json(new { Error = "Usuario y/o contraseña incorrectos." }, JsonRequestBehavior.AllowGet);

                // buscar usuario por cédula o correo
                var usuarioObj = db.Usuario.FirstOrDefault(u => u.Cedula.Trim() == usuario.Trim() || u.Correo.Trim() == usuario.Trim());
                if (usuarioObj == null || (usuarioObj.EstadoUsuario ?? "").Trim() != "Habilitado")
                    return Json(new { Error = "Usuario y/o contraseña incorrectos." }, JsonRequestBehavior.AllowGet);

                string passwordInputHash = GEDMA.Helpers.HashHelper.GenerarSHA256(contrasenia.Trim());
                string hashAlmacenado = (usuarioObj.ContraseniaHash ?? "").Trim();
                if (hashAlmacenado != passwordInputHash && hashAlmacenado != contrasenia.Trim())
                    return Json(new { Error = "Usuario y/o contraseña incorrectos." }, JsonRequestBehavior.AllowGet);

                Session["usuario"] = usuarioObj;

                // Consultar documentos asignados al usuario autenticado
                var asignaciones = from a in db.DocumentosAsignados
                                   join d in db.Documento on a.DocumentoID equals d.DocumentoID
                                   where a.UsuarioAsignadoID == usuarioObj.UsuarioID
                                         && (d.Eliminado == false || d.Eliminado == null)
                                         && (d.EstadoDocumento == null || (d.EstadoDocumento.EsFinal.HasValue ? d.EstadoDocumento.EsFinal.Value == false : true))
                                   select new
                                   {
                                       d.DocumentoID,
                                       Titulo = d.TituloDoc,
                                       Descripcion = d.CuerpoDoc,
                                       Formato = d.FormatoDoc,
                                       FechaCreacion = d.FechaCreacion,
                                       Tipo = d.TipoDocumento != null ? d.TipoDocumento.NomTipo : null,
                                       Estado = d.EstadoDocumento != null ? d.EstadoDocumento.NomEstado : null
                                   };

                var lista = asignaciones.OrderByDescending(x => x.FechaCreacion).ToList();

                return Json(new { Results = lista, TotalCount = lista.Count }, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(new { Error = "Error de autenticación." }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: Obtener documentos asignados o propios del usuario autenticado
        [HttpGet]
        public JsonResult ObtenerDocumentosVisibles()
        {
            var usuarioActual = Session["usuario"] as Usuario;
            if (usuarioActual == null)
                return Json(new { Results = new List<object>(), TotalCount = 0 }, JsonRequestBehavior.AllowGet);

            try
            {
                int usuarioId = usuarioActual.UsuarioID;

                // IDs de documentos asignados al usuario
                var assignedIds = db.DocumentosAsignados.Where(a => a.UsuarioAsignadoID == usuarioId).Select(a => a.DocumentoID);

                var query = db.Documento
                    .Where(d => (d.Eliminado == false || d.Eliminado == null)
                                && (d.EstadoDocumento == null || (d.EstadoDocumento.EsFinal.HasValue ? d.EstadoDocumento.EsFinal.Value == false : true))
                                && (d.UsuarioAutorID == usuarioId || assignedIds.Contains(d.DocumentoID)))
                    .Select(d => new
                    {
                        d.DocumentoID,
                        Titulo = d.TituloDoc,
                        Descripcion = d.CuerpoDoc,
                        Formato = d.FormatoDoc,
                        FechaCreacion = d.FechaCreacion,
                        Tipo = d.TipoDocumento != null ? d.TipoDocumento.NomTipo : null,
                        Estado = d.EstadoDocumento != null ? d.EstadoDocumento.NomEstado : null,
                        Asignado = assignedIds.Contains(d.DocumentoID)
                    })
                    .OrderByDescending(d => d.FechaCreacion);

                var lista = query.ToList();

                return Json(new { Results = lista, TotalCount = lista.Count }, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(new { Results = new List<object>(), TotalCount = 0 }, JsonRequestBehavior.AllowGet);
            }
        }

        private string GenerarSnippet(string cuerpo)
        {
            if (string.IsNullOrWhiteSpace(cuerpo)) return string.Empty;
            var texto = cuerpo.Replace("\r", " ").Replace("\n", " ").Trim();
            const int max = 250;
            if (texto.Length <= max) return texto;
            int lastSpace = texto.LastIndexOf(' ', max);
            if (lastSpace <= 0) lastSpace = max;
            return texto.Substring(0, lastSpace) + "...";
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}

