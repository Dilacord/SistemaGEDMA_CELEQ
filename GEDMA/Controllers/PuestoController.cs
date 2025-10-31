using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using GEDMA.Models;

namespace GEDMA.Controllers
{
    public class PuestoController : Controller
    {
        private BDGEDMAEntities db = new BDGEDMAEntities();

        // GET: Puestos
        public ActionResult Index()
        {
            return View(db.Puesto.ToList());
        }

        // GET: Puestos/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Puesto puesto = db.Puesto.Find(id);
            if (puesto == null) return HttpNotFound();

            return View(puesto);
        }

        // GET: Puestos/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Puestos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PuestoID,NomPuesto,DescrPuesto")] Puesto puesto)
        {
            if (ModelState.IsValid)
            {
                db.Puesto.Add(puesto);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(puesto);
        }

        // GET: Puestos/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Puesto puesto = db.Puesto.Find(id);
            if (puesto == null) return HttpNotFound();

            return View(puesto);
        }

        // POST: Puestos/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PuestoID,NomPuesto,DescrPuesto")] Puesto puesto)
        {
            if (ModelState.IsValid)
            {
                db.Entry(puesto).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(puesto);
        }

        // GET: Puestos/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Puesto puesto = db.Puesto.Find(id);
            if (puesto == null) return HttpNotFound();

            return View(puesto);
        }

        // POST: Puestos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Puesto puesto = db.Puesto.Find(id);
            db.Puesto.Remove(puesto);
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
