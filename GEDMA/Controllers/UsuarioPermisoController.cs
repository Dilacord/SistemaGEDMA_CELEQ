using GEDMA.Models;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace GEDMA.Controllers
{
    public class UsuarioPermisoController : Controller
    {
        private IUsuarioDbContext db;

        // Constructor por defecto (para uso normal en la app)
        public UsuarioPermisoController() : this(new BDGEDMAEntities()) { }

        // Constructor para pruebas unitarias (recibe el contexto simulado)
        public UsuarioPermisoController(IUsuarioDbContext context)
        {
            db = context;
        }

        // GET: UsuarioPermisos
        public ActionResult Index()
        {
            var usuarioPermisos = db.UsuarioPermiso
                                    .Include(up => up.Usuario)
                                    .Include(up => up.Permiso)
                                    .ToList();
            return View(usuarioPermisos);
        }

        // GET: UsuarioPermisos/Detalles/5
        public ActionResult Detalles(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            UsuarioPermiso usuarioPermiso = db.UsuarioPermiso
                                              .Include(up => up.Usuario)
                                              .Include(up => up.Permiso)
                                              .FirstOrDefault(up => up.UsuarioPermisoID == id);

            if (usuarioPermiso == null) return HttpNotFound();

            return View(usuarioPermiso);
        }

        // GET: UsuarioPermisos/Crear
        public ActionResult Crear()
        {
            ViewBag.UsuarioID = new SelectList(db.Usuario, "UsuarioID", "NomCompleto");
            ViewBag.PermisoID = new SelectList(db.Permiso, "PermisoID", "NomPermiso");
            return View();
        }

        // POST: UsuarioPermisos/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(UsuarioPermiso usuarioPermiso)
        {
            if (ModelState.IsValid)
            {
                // Evitar duplicados
                bool existe = db.UsuarioPermiso.Any(up =>
                    up.UsuarioID == usuarioPermiso.UsuarioID &&
                    up.PermisoID == usuarioPermiso.PermisoID);

                if (existe)
                {
                    ModelState.AddModelError("", "Este usuario ya tiene asignado este permiso.");
                }
                else
                {
                    db.UsuarioPermiso.Add(usuarioPermiso);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }

            ViewBag.UsuarioID = new SelectList(db.Usuario, "UsuarioID", "NomCompleto", usuarioPermiso.UsuarioID);
            ViewBag.PermisoID = new SelectList(db.Permiso, "PermisoID", "NomPermiso", usuarioPermiso.PermisoID);
            return View(usuarioPermiso);
        }

        // GET: UsuarioPermisos/Editar/5
        public ActionResult Editar(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            UsuarioPermiso usuarioPermiso = db.UsuarioPermiso.Find(id);
            if (usuarioPermiso == null) return HttpNotFound();

            ViewBag.UsuarioID = new SelectList(db.Usuario, "UsuarioID", "NomCompleto", usuarioPermiso.UsuarioID);
            ViewBag.PermisoID = new SelectList(db.Permiso, "PermisoID", "NomPermiso", usuarioPermiso.PermisoID);
            return View(usuarioPermiso);
        }

        // POST: UsuarioPermisos/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(UsuarioPermiso usuarioPermiso)
        {
            if (ModelState.IsValid)
            {
                var upExistente = db.UsuarioPermiso.Find(usuarioPermiso.UsuarioPermisoID);
                if (upExistente == null) return HttpNotFound();

                upExistente.UsuarioID = usuarioPermiso.UsuarioID;
                upExistente.PermisoID = usuarioPermiso.PermisoID;

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.UsuarioID = new SelectList(db.Usuario, "UsuarioID", "NomCompleto", usuarioPermiso.UsuarioID);
            ViewBag.PermisoID = new SelectList(db.Permiso, "PermisoID", "NomPermiso", usuarioPermiso.PermisoID);
            return View(usuarioPermiso);
        }

        // GET: UsuarioPermisos/Eliminar/5
        public ActionResult Eliminar(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            UsuarioPermiso usuarioPermiso = db.UsuarioPermiso
                                              .Include(up => up.Usuario)
                                              .Include(up => up.Permiso)
                                              .FirstOrDefault(up => up.UsuarioPermisoID == id);

            if (usuarioPermiso == null) return HttpNotFound();

            return View(usuarioPermiso);
        }

        // POST: UsuarioPermisos/Eliminar/5
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public ActionResult EliminarConfirmado(int id)
        {
            UsuarioPermiso usuarioPermiso = db.UsuarioPermiso.Find(id);
            db.UsuarioPermiso.Remove(usuarioPermiso);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
