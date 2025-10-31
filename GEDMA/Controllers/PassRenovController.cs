using System;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;
using GEDMA.Models;
using System.ComponentModel.DataAnnotations;

namespace GEDMA.Controllers
{
    public class PassRenovController : Controller
    {
        //private BDGEDMAEntities db = new BDGEDMAEntities();

        private IUsuarioDbContext db;

        public PassRenovController() : this(new BDGEDMAEntities()) { }

        public PassRenovController(IUsuarioDbContext context)
        {
            db = context;
        }

        // GET: PassRenov/Cambiar
        public ActionResult Cambiar()
        {
            return View();
        }

        // POST: PassRenov/Cambiar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cambiar(CambioContraseniaViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int usuarioId = ObtenerUsuarioIdActual();
                    var usuario = db.Usuario.Find(usuarioId);

                    if (usuario != null)
                    {
                        if (!VerificarContraseniaActual(model.ContraseniaActual, usuario.ContraseniaHash))
                        {
                            ModelState.AddModelError("", "La contraseña actual es incorrecta.");
                            return View(model);
                        }

                        if (model.ContraseniaActual == model.NuevaContrasenia)
                        {
                            ModelState.AddModelError("", "La nueva contraseña no puede ser igual a la actual.");
                            return View(model);
                        }

                        usuario.ContraseniaHash = HashContrasenia(model.NuevaContrasenia);
                        usuario.FechaUltiCamContra = DateTime.Now;
                        usuario.RequiereCamContra = false;

                        db.SaveChanges();

                        return RedirectToAction("Confirmacion");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Usuario no encontrado.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al cambiar la contraseña: " + ex.Message);
                }
            }

            return View(model);
        }

        // GET: PassRenov/Confirmacion
        public ActionResult Confirmacion()
        {
            return View();
        }

        private int ObtenerUsuarioIdActual()
        {
            // Cambiar según sistema de autenticación
            if (Session["UsuarioID"] != null)
            {
                return (int)Session["UsuarioID"];
            }

            return 1;
        }

        private bool VerificarContraseniaActual(string contrasenia, string hashAlmacenado)
        {
            string hashIngresado = HashContrasenia(contrasenia);
            return hashIngresado == hashAlmacenado;
        }

        private string HashContrasenia(string contrasenia)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(contrasenia));
                return Convert.ToBase64String(bytes);
            }
        }

        // ViewModel interno para el cambio de contraseña
        public class CambioContraseniaViewModel
        {
            [Required(ErrorMessage = "La contraseña actual es requerida")]
            [DataType(DataType.Password)]
            public string ContraseniaActual { get; set; }

            [Required(ErrorMessage = "La nueva contraseña es requerida")]
            [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres")]
            [DataType(DataType.Password)]
            public string NuevaContrasenia { get; set; }

            [DataType(DataType.Password)]
            [System.ComponentModel.DataAnnotations.Compare("NuevaContrasenia", ErrorMessage = "Las contraseñas no coinciden")]
            public string ConfirmarContrasenia { get; set; }
        }
    }
}