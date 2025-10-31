using GEDMA.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace GEDMA.Controllers
{
    public class RolController : Controller
    {
        private readonly BDGEDMAEntities _db = new BDGEDMAEntities();
        //private IUsuarioDbContext _db;

        //// Constructor por defecto (para uso normal en la app)
        //public RolController() : this(new BDGEDMAEntities()) { }

        //// Constructor para pruebas unitarias (recibe el contexto simulado)
        //public RolController(IUsuarioDbContext db)
        //{
        //    _db = db;
        //}


        public ActionResult Index()
        {
            ViewBag.Mensaje = TempData["Mensaje"];
            ViewBag.Tipo = TempData["Tipo"];
            return View();
        }

        public ActionResult Administrar(int rolID = 0)
        {
            try
            {
                ViewBag.Permisos = ObtengaDdlPermisos(rolID);

                if (rolID == 0)
                {
                    ViewBag.Unidades = ObtengaDdlUnidades();
                    return View(new Rol());
                }

                Rol rol = _db.Rol.First(r => r.RolID == rolID);
                ViewBag.Unidades = ObtengaDdlUnidades(rol.UnidadID);
                return View(rol);
            }
            catch
            {
                TempData["Mensaje"] = "Algo salió mal, inténtelo nuevamente.";
                TempData["Tipo"] = "warning";
                return this.RedirectToAction("Index", "Rol");
            }
        }

        [HttpPost]
        public ActionResult Administrar(Rol rol)
        {
            try
            {
                var valores = Request.Form.GetValues("ddlPermisos");
                List<int> permisos = valores.Select(int.Parse).ToList();
                rol.UnidadID = Convert.ToInt32(Request.Form["ddlUnidades"]);

                ViewBag.Permisos = ObtengaDdlPermisos(rol.RolID);
                ViewBag.Unidades = ObtengaDdlUnidades(rol.RolID);

                if (ModelState.IsValid)
                {
                    if (rol.RolID == 0)
                    {
                        _db.Rol.Add(rol);
                        _db.SaveChanges();

                        foreach (int permisoID in permisos)
                        {
                            _db.RolPermiso.Add(new RolPermiso()
                            {
                                RolID = rol.RolID,
                                PermisoID = permisoID
                            });
                            _db.SaveChanges();
                        }

                        LogBitacora.AgregarActividad(0/*CAMBIAR CUANDO SE HAGA LOGIN*/, "Rol", DateTime.Now, "Agregar", "Se creó el rol: " + rol.NombreRol);

                        TempData["Mensaje"] = "Rol agregado correctamente.";
                        TempData["Tipo"] = "success";
                        return this.RedirectToAction("Index", "Rol");
                    }
                    else
                    {
                        Rol rolBD = _db.Rol.First(r => r.RolID == rol.RolID);
                        rolBD.NombreRol = rol.NombreRol;
                        rolBD.DescRol = rol.DescRol;
                        rolBD.UnidadID = rol.UnidadID;

                        _db.Entry(rolBD).State = EntityState.Modified;
                        _db.SaveChanges();

                        List<RolPermiso> rolPermisos = _db.RolPermiso.Where(rP => rP.RolID == rol.RolID).ToList();
                        foreach (RolPermiso rolPermiso in rolPermisos)
                            _db.RolPermiso.Remove(rolPermiso);

                        _db.SaveChanges();

                        foreach (int permisoID in permisos)
                        {
                            _db.RolPermiso.Add(new RolPermiso()
                            {
                                RolID = rol.RolID,
                                PermisoID = permisoID
                            });
                        }
                        _db.SaveChanges();

                        LogBitacora.AgregarActividad(0/*CAMBIAR CUANDO SE HAGA LOGIN*/, "Rol", DateTime.Now, "Modificar", "Se modificó el rol: " + rol.NombreRol);

                        TempData["Mensaje"] = "Rol modificado correctamente.";
                        TempData["Tipo"] = "success";
                        return this.RedirectToAction("Index", "Rol");
                    }
                }

                return View(rol);
            }
            catch
            {
                TempData["Mensaje"] = "Algo salió mal, inténtelo nuevamente.";
                TempData["Tipo"] = "warning";
                return this.RedirectToAction("Index", "Rol");
            }
        }

        public ActionResult Eliminar(int rolID)
        {
            try
            {
                if (!_db.Usuario.ToList().Any(usuario => usuario.RolID == rolID))
                {
                    List<RolPermiso> rolPermisos = _db.RolPermiso.Where(r => r.RolID == rolID).ToList();
                    foreach (RolPermiso rolPermiso in rolPermisos)
                        _db.RolPermiso.Remove(rolPermiso);

                    Rol rol = _db.Rol.First(r => r.RolID == rolID);
                    _db.Rol.Remove(rol);
                    _db.SaveChanges();

                    TempData["Mensaje"] = "Rol eliminado correctamente.";
                    TempData["Tipo"] = "success";
                }
                else
                {
                    TempData["Mensaje"] = "El rol no puede ser eliminado debido a que está siendo usado por un usuario.";
                    TempData["Tipo"] = "warning";
                }
            }
            catch
            {
                TempData["Mensaje"] = "Algo salió mal, inténtelo nuevamente.";
                TempData["Tipo"] = "warning";
            }

            return this.RedirectToAction("Index", "Rol");
        }

        private IEnumerable<SelectListItem> ObtengaDdlUnidades(int unidadId = 0)
        {
            List<SelectListItem> unidadesDdl = new List<SelectListItem>();

            if (unidadId == 0)
                unidadesDdl.Add(new SelectListItem()
                {
                    Text = "Seleccione una unidad",
                    Selected = true,
                    Value = "0"
                });

            try
            {
                List<Unidad> unidades = _db.Unidad.OrderBy(unidad => unidad.NomUnidad).ToList();

                foreach (Unidad unidad in unidades)
                {
                    unidadesDdl.Add(new SelectListItem()
                    {
                        Text = unidad.NomUnidad,
                        Selected = unidad.UnidadID == unidadId,
                        Value = unidad.UnidadID.ToString()
                    });
                }
            }
            catch
            {
                unidadesDdl = new List<SelectListItem>();
            }

            return unidadesDdl;
        }

        private IEnumerable<SelectListItem> ObtengaDdlPermisos(int rolID)
        {
            List<SelectListItem> permisosDdl = new List<SelectListItem>();

            try
            {
                List<RolPermiso> rolPermisos = _db.RolPermiso.Where(rol => rol.RolID == rolID).ToList();
                bool contienePermisos = rolPermisos.Count > 0;
                List<Permiso> permisos = _db.Permiso.OrderBy(permiso => permiso.NomPermiso).ToList();

                if (!contienePermisos)
                {
                    foreach (Permiso permiso in permisos)
                    {
                        permisosDdl.Add(new SelectListItem()
                        {
                            Text = permiso.NomPermiso,
                            Value = permiso.PermisoID.ToString(),
                            Selected = false
                        });
                    }
                }
                else
                {
                    foreach (Permiso permiso in permisos)
                    {
                        permisosDdl.Add(new SelectListItem()
                        {
                            Text = permiso.NomPermiso,
                            Value = permiso.PermisoID.ToString(),
                            Selected = rolPermisos.Any(rol => rol.PermisoID == permiso.PermisoID)
                        });
                    }
                }
            }
            catch
            {
                permisosDdl = new List<SelectListItem>();
            }

            return permisosDdl;
        }

        [HttpPost]
        public JsonResult ObtenerRoles()
        {
            try
            {
                List<RolListar> rolListar = new List<RolListar>();
                List<Rol> roles = _db.Rol.OrderBy(rol => rol.NombreRol).ToList();

                foreach (Rol rol in roles)
                {
                    rolListar.Add(new RolListar()
                    {
                        RolID = rol.RolID,
                        NombreRol = rol.NombreRol,
                        DescRol = rol.DescRol,
                        Unidad = _db.Unidad.First(unidad => unidad.UnidadID == rol.UnidadID).NomUnidad
                    });
                }

                return Json(rolListar, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(new List<RolListar>(), JsonRequestBehavior.AllowGet);
            }
        }

    }
}