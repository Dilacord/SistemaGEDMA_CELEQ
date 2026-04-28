using DocumentFormat.OpenXml.Office2010.ExcelAc;
using GEDMA.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;


namespace GEDMA.Controllers
{
    public class AutenticacionController : Controller
    {
        private IUsuarioDbContext db;

        public AutenticacionController() : this(new BDGEDMAEntities()) { }

        public AutenticacionController(IUsuarioDbContext context)
        {
            db = context;
        }

        // GET: Login
        public ActionResult Login()
        {
            ViewBag.Mensaje = TempData["Mensaje"];
            ViewBag.Tipo = TempData["Tipo"];
            return View();
        }

        // POST: Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(Login model)
        {
            if (ModelState.IsValid)
            {
                // Buscar usuario por correo o cédula (con Trim para mayor robustez)
                string usuarioInput = (model.Usuario ?? "").Trim();
                var usuario = db.Usuario.FirstOrDefault(u => u.Cedula.Trim() == usuarioInput || u.Correo.Trim() == usuarioInput);


                if (usuario == null)
                {
                    TempData["Mensaje"] = "Usuario y/o contraseña incorrectos.";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Login", "Autenticacion");
                }

                if (usuario.EstadoUsuario.Trim() != "Habilitado")
                {
                    TempData["Mensaje"] = "Usuario inhabilitado. Contacte al administrador.";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Login", "Autenticacion");
                }

                // Validar contraseña
                string contraseniaInput = (model.Contrasenia ?? "").Trim();
                string passwordInputHash = GEDMA.Helpers.HashHelper.GenerarSHA256(contraseniaInput);
                string hashAlmacenado = (usuario.ContraseniaHash ?? "").Trim();

                if (hashAlmacenado != passwordInputHash && hashAlmacenado != contraseniaInput)
                {
                    TempData["Mensaje"] = "Usuario y/o contraseña incorrectos.";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Login", "Autenticacion");
                }

                // Guardar sesión
                Session["UsuarioIDPendiente2FA"] = usuario.UsuarioID;

                Session["usuario"] = usuario;
                
                // Cargar permisos extendidos (Rol principal, Puesto y Directos)
                CargarPermisos(usuario);


                //Verifica fecha de 2FA solo si el usuario tiene el doble factor activo
                if (usuario.DobleFactorActivo == true &&
                    (usuario.UltimoDobleFactor == null ||
                     DateTime.Now >= usuario.UltimoDobleFactor.AddHours(24)))
                {
                    return RedirectToAction("Index", "DobleFactor");
                }

                return RedirectToAction("Index", "Home");
            }

            return View(model);
        }

        // GET: Logout
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Autenticacion");
        }

        private void CargarPermisos(Usuario usuario)
        {
            try
            {
                var idsPermiso = new HashSet<int>();

                // 1. Permisos del Rol principal del usuario
                if (usuario.RolID > 0)
                {
                    var pRol = db.RolPermiso.Where(rp => rp.RolID == usuario.RolID).Select(rp => rp.PermisoID).ToList();
                    foreach (var id in pRol) idsPermiso.Add(id);
                }

                // 2. Permisos de los Roles asociados al Puesto
                var puesto = db.Puesto.FirstOrDefault(p => p.PuestoID == usuario.PuestoID);
                if (puesto != null)
                {
                    var rolesPuesto = db.PuestoRol.Where(pr => pr.PuestoID == puesto.PuestoID).Select(pr => pr.RolID).ToList();
                    var pPuesto = db.RolPermiso.Where(rp => rolesPuesto.Contains(rp.RolID)).Select(rp => rp.PermisoID).ToList();
                    foreach (var id in pPuesto) idsPermiso.Add(id);
                }

                // 3. Permisos directos (UsuarioPermiso)
                var pDirectos = db.UsuarioPermiso.Where(up => up.UsuarioID == usuario.UsuarioID).Select(up => up.PermisoID).ToList();
                foreach (var id in pDirectos) idsPermiso.Add(id);

                // Obtener nombres de permisos únicos
                var listaIds = idsPermiso.ToList();
                var nombresPermisos = db.Permiso
                    .Where(p => listaIds.Contains(p.PermisoID))
                    .Select(p => p.NomPermiso)
                    .ToList()
                    .Select(n => n.Trim())
                    .ToList();

                Session["permisos"] = nombresPermisos;
            }
            catch (Exception)
            {
                // En caso de error, inicializar lista vacía para evitar nulos en Sidebar
                Session["permisos"] = new List<string>();
            }
        }
    }
}
