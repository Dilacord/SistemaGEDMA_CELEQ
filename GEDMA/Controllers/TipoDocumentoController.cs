using GEDMA.Models;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace GEDMA.Controllers
{
    public class TipoDocumentoController : Controller
    {
        private IUsuarioDbContext db;

        // Constructor por defecto (para uso normal en la app)
        public TipoDocumentoController() : this(new BDGEDMAEntities()) { }

        // Constructor para pruebas unitarias (recibe el contexto simulado)
        public TipoDocumentoController(IUsuarioDbContext context)
        {
            db = context;
        }

        // GET: TipoDocumento
        public ActionResult Index()
        {
            ViewBag.Mensaje = TempData["Mensaje"];
            ViewBag.Tipo = TempData["Tipo"];
            var tipos = db.TipoDocumento.ToList();
            return View(tipos);
        }


        // GET: TipoDocumento/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: TipoDocumento/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "TipoDocID,NomTipo,Activo,DescTipoDoc")] TipoDocumento tipoDocumento)
        {
            if (ModelState.IsValid)
            {
                db.TipoDocumento.Add(tipoDocumento);
                db.SaveChanges();
                TempData["Mensaje"] = "Tipo de documento agregado correctamente.";
                TempData["Tipo"] = "success";
                return RedirectToAction("Index");
            }

            return View(tipoDocumento);
        }

        // GET: TipoDocumento/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            TipoDocumento tipoDocumento = db.TipoDocumento.Find(id);
            if (tipoDocumento == null)
            {
                return HttpNotFound();
            }

            return View(tipoDocumento);
        }

        // POST: TipoDocumento/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "TipoDocID,NomTipo,Activo,DescTipoDoc")] TipoDocumento tipoDocumento)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tipoDocumento).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Mensaje"] = "Tipo de documento actualizado correctamente.";
                TempData["Tipo"] = "success";
                return RedirectToAction("Index");
            }

            return View(tipoDocumento);
        }

        public ActionResult Eliminar(int idTipoDoc)
        {
            try
            {
                if (!db.Documento.ToList().Any(documento => documento.TipoDocID == idTipoDoc))
                {

                    TipoDocumento tipoDocumento = db.TipoDocumento.First(t => t.TipoDocID == idTipoDoc);
                    db.TipoDocumento.Remove(tipoDocumento);
                    db.SaveChanges();

                    TempData["Mensaje"] = "Tipo de documento eliminado correctamente.";
                    TempData["Tipo"] = "success";
                }
                else
                {
                    TempData["Mensaje"] = "El tipo de documento no puede ser eliminado debido a que es usado como categoría en un documento.";
                    TempData["Tipo"] = "warning";
                }
            }
            catch
            {
                TempData["Mensaje"] = "Algo salió mal, inténtelo nuevamente.";
                TempData["Tipo"] = "warning";
            }

            return this.RedirectToAction("Index", "TipoDocumento");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        [HttpPost]
        public JsonResult ObtenerTipoDocumentos()
        {
            try
            {
                List<TipoDocumentoListar> tipoDocumentoListar = new List<TipoDocumentoListar>();
                List<TipoDocumento> tipoDocumentos = db.TipoDocumento.OrderBy(tipoDocumento => tipoDocumento.NomTipo).ToList();

                foreach (TipoDocumento tipoDocumento in tipoDocumentos)
                {
                    tipoDocumentoListar.Add(new TipoDocumentoListar()
                    {
                        idTipoDoc = tipoDocumento.TipoDocID,
                        nomTipoDocumento = tipoDocumento.NomTipo,
                        descTipoDocumento = tipoDocumento.DescTipoDoc,
                        activo = tipoDocumento.Activo ? "Sí" : "No"
                    });
                }

                return Json(tipoDocumentoListar, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(new List<TipoDocumentoListar>(), JsonRequestBehavior.AllowGet);
            }
        }
    }
}
