using GEDMA.Models;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace GEDMA.Controllers
{
    public class PermisoController : Controller
    {
        private IUsuarioDbContext db;

        // Constructor por defecto (para uso normal en la app)
        public PermisoController() : this(new BDGEDMAEntities()) { }

        // Constructor para pruebas unitarias (recibe el contexto simulado)
        public PermisoController(IUsuarioDbContext context)
        {
            db = context;
        }

        // GET: Permiso
        public ActionResult Index()
        {
            return View(db.Permiso.ToList());
        }

        // GET: Permiso/Detalles/5
        public ActionResult Detalles(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Permiso permiso = db.Permiso.Find(id);
            if (permiso == null) return HttpNotFound();

            return View(permiso);
        }

        // GET: Permiso/Crear
        public ActionResult Crear()
        {
            return View();
        }

        // POST: Permiso/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(Permiso permiso)
        {
            if (ModelState.IsValid)
            {
                db.Permiso.Add(permiso);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(permiso);
        }

        // GET: Permiso/Editar/5
        public ActionResult Editar(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Permiso permiso = db.Permiso.Find(id);
            if (permiso == null) return HttpNotFound();

            return View(permiso);
        }

        // POST: Permiso/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(Permiso permiso)
        {
            if (ModelState.IsValid)
            {
                var permisoExistente = db.Permiso.Find(permiso.PermisoID);
                if (permisoExistente == null) return HttpNotFound();

                // Actualizamos campos manualmente
                permisoExistente.NomPermiso = permiso.NomPermiso;
                permisoExistente.DescPermiso = permiso.DescPermiso;

                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(permiso);
        }

        // GET: Permiso/Eliminar/5
        public ActionResult Eliminar(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Permiso permiso = db.Permiso.Find(id);
            if (permiso == null) return HttpNotFound();

            return View(permiso);
        }

        // POST: Permiso/Eliminar/5
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public ActionResult EliminarConfirmado(int id)
        {
            Permiso permiso = db.Permiso.Find(id);
            db.Permiso.Remove(permiso);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
