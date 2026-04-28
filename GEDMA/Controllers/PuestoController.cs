using GEDMA.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace GEDMA.Controllers
{
    public class PuestoController : Controller
    {
        private IUsuarioDbContext db;

        // Constructor por defecto (para uso normal en la app)
        public PuestoController() : this(new BDGEDMAEntities()) { }

        // Constructor para pruebas unitarias (recibe el contexto simulado)
        public PuestoController(IUsuarioDbContext context)
        {
            db = context;
        }

        // GET: Puestos
        public ActionResult Index()
        {
            ViewBag.Mensaje = TempData["Mensaje"];
            ViewBag.Tipo = TempData["Tipo"];
            //return View(db.Puesto.ToList());
            return View();
        }


        // GET: Puestos/Create
        public ActionResult Create()
        {
            try
            {
                var roles = ObtengaDdlRoles();
                ViewBag.Roles = roles;

                // Verificar si hay roles
                var listaRoles = roles as List<SelectListItem>;
                if (listaRoles == null || listaRoles.Count == 0)
                {
                    // Si no hay roles, crear una lista vac�a pero no nula
                    ViewBag.Roles = new List<SelectListItem>();
                    TempData["Mensaje"] = "No hay roles disponibles. Debes crear roles primero.";
                    TempData["Tipo"] = "warning";
                }

                return View();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en Create GET: {ex.Message}");
                ViewBag.Roles = new List<SelectListItem>();
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Puesto puesto)
        {
            try
            {
                var valores = Request.Form.GetValues("ddlRoles");

                List<int> roles = valores.Select(int.Parse).ToList();

                if (ModelState.IsValid)
                {
                    db.Puesto.Add(puesto);
                    db.SaveChanges();

                    foreach (int rolID in roles)
                    {
                        db.PuestoRol.Add(new PuestoRol()
                        {
                            PuestoID = puesto.PuestoID,
                            RolID = rolID
                        });
                    }
                    db.SaveChanges();

                    TempData["Mensaje"] = "Puesto agregado correctamente.";
                    TempData["Tipo"] = "success";
                    return RedirectToAction("Index");
                }

                ViewBag.Roles = ObtengaDdlRoles();
                return View(puesto);
            }
            catch
            {
                TempData["Mensaje"] = "Algo sali� mal.";
                TempData["Tipo"] = "warning";
                return RedirectToAction("Index");
            }
        }

        // GET: Puestos/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Puesto puesto = db.Puesto.Find(id);

            if (puesto == null)
                return HttpNotFound();

            try
            {
                var roles = ObtengaDdlRoles(puesto.PuestoID);
                ViewBag.Roles = roles ?? new List<SelectListItem>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en Edit GET: {ex.Message}");
                ViewBag.Roles = new List<SelectListItem>();
            }

            return View(puesto);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Puesto puesto)
        {
            try
            {
                var valores = Request.Form.GetValues("ddlRoles");
                List<int> roles = valores.Select(int.Parse).ToList();

                if (ModelState.IsValid)
                {
                    db.Entry(puesto).State = EntityState.Modified;
                    db.SaveChanges();

                    List<PuestoRol> puestosRoles = db.PuestoRol.Where(pr => pr.PuestoID == puesto.PuestoID).ToList();

                    foreach (PuestoRol pr in puestosRoles)
                        db.PuestoRol.Remove(pr);

                    db.SaveChanges();

                    foreach (int rolID in roles)
                    {
                        db.PuestoRol.Add(new PuestoRol()
                        {
                            PuestoID = puesto.PuestoID,
                            RolID = rolID
                        });
                    }

                    db.SaveChanges();

                    TempData["Mensaje"] = "Puesto modificado correctamente.";
                    TempData["Tipo"] = "success";
                    return RedirectToAction("Index");
                }

                ViewBag.Roles = ObtengaDdlRoles(puesto.PuestoID);
                return View(puesto);
            }
            catch
            {
                TempData["Mensaje"] = "Algo sali� mal.";
                TempData["Tipo"] = "warning";
                return RedirectToAction("Index");
            }
        }



        public ActionResult Eliminar(int idPuesto)
        {
            try
            {
                if (!db.Usuario.ToList().Any(usuario => usuario.PuestoID == idPuesto))
                {

                    Puesto puesto = db.Puesto.First(p => p.PuestoID == idPuesto);
                    db.Puesto.Remove(puesto);
                    db.SaveChanges();

                    TempData["Mensaje"] = "Puesto eliminado correctamente.";
                    TempData["Tipo"] = "success";
                }
                else
                {
                    TempData["Mensaje"] = "El puesto no puede ser eliminado debido a que est� siendo usado por un usuario.";
                    TempData["Tipo"] = "warning";
                }
            }
            catch
            {
                TempData["Mensaje"] = "Algo sali� mal, int�ntelo nuevamente.";
                TempData["Tipo"] = "warning";
            }

            return this.RedirectToAction("Index", "Puesto");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }

        [HttpPost]
        public JsonResult ObtenerPuestos()
        {
            try
            {
                List<PuestoListar> puestoListar = new List<PuestoListar>();
                List<Puesto> puestos = db.Puesto.OrderBy(puesto => puesto.NomPuesto).ToList();

                foreach (Puesto puesto in puestos)
                {
                    puestoListar.Add(new PuestoListar()
                    {
                        idPuesto = puesto.PuestoID,
                        nomPuesto = puesto.NomPuesto,
                        descPuesto = puesto.DescrPuesto,
                    });
                }

                return Json(puestoListar, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(new List<PuestoListar>(), JsonRequestBehavior.AllowGet);
            }
        }

        private IEnumerable<SelectListItem> ObtengaDdlRoles(int puestoID = 0)
        {
            List<SelectListItem> rolesDdl = new List<SelectListItem>();

            try
            {
                if (db == null)
                {
                    System.Diagnostics.Debug.WriteLine("db es null en ObtengaDdlRoles");
                    return rolesDdl;
                }

                var roles = db.Rol.OrderBy(r => r.NombreRol).ToList();
                System.Diagnostics.Debug.WriteLine($"ObtengaDdlRoles: {roles.Count} roles encontrados");

                List<int> rolesAsignadosIds = new List<int>();
                if (puestoID > 0)
                {
                    rolesAsignadosIds = db.PuestoRol.Where(pr => pr.PuestoID == puestoID).Select(pr => pr.RolID).ToList();
                    System.Diagnostics.Debug.WriteLine($"Roles asignados al puesto {puestoID} : {rolesAsignadosIds.Count}");
                }

                foreach (Rol rol in roles)
                {
                    rolesDdl.Add(new SelectListItem()
                    {
                        Text = rol.NombreRol,
                        Value = rol.RolID.ToString(),
                        Selected = rolesAsignadosIds.Contains(rol.RolID)
                    });
                }

                System.Diagnostics.Debug.WriteLine($"ObtengaDdlRoles: Lista final con {rolesDdl.Count} elementos");

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ObtengaDdlRoles: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                return new List<SelectListItem>();
            }
            return rolesDdl;
        }
    }
}
