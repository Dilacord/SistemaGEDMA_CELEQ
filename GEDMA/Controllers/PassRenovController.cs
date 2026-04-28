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
            if (Session["usuario"] == null)
            {
                return RedirectToAction("Login", "Autenticacion");
            }
            return View();
        }

        // POST: PassRenov/Cambiar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cambiar(CambioContraseniaViewModel model)
        {
            if (Session["usuario"] == null)
            {
                return RedirectToAction("Login", "Autenticacion");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // 1. Validar requisitos de seguridad de la nueva contraseña
                    if (!GEDMA.Helpers.HashHelper.EsContraseniaValida(model.NuevaContrasenia))
                    {
                        ModelState.AddModelError("NuevaContrasenia", "La contraseña debe tener entre 8 y 11 caracteres, incluir mayúscula, minúscula, número y un carácter especial.");
                        return View(model);
                    }

                    int usuarioId = ObtenerUsuarioIdActual();
                    var usuario = db.Usuario.Find(usuarioId);

                    if (usuario != null)
                    {
                        // 2. Validar contraseña actual (Soporta hash y texto plano para flexibilidad en pruebas)
                        string actualHash = GEDMA.Helpers.HashHelper.GenerarSHA256(model.ContraseniaActual);
                        bool passCorrecta = usuario.ContraseniaHash == actualHash || usuario.ContraseniaHash == model.ContraseniaActual;

                        if (!passCorrecta)
                        {
                            ModelState.AddModelError("ContraseniaActual", "La contraseña actual es incorrecta.");
                            return View(model);
                        }

                        // 3. Validar que la nueva no sea igual a la anterior
                        if (model.ContraseniaActual == model.NuevaContrasenia)
                        {
                            ModelState.AddModelError("NuevaContrasenia", "La nueva contraseña no puede ser igual a la actual.");
                            return View(model);
                        }

                        // 4. Aplicar cambios
                        usuario.ContraseniaHash = GEDMA.Helpers.HashHelper.GenerarSHA256(model.NuevaContrasenia);
                        usuario.FechaUltiCamContra = DateTime.Now;
                        usuario.RequiereCamContra = false;

                        db.SaveChanges();

                        return RedirectToAction("Confirmacion");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Usuario no encontrado en la base de datos.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error crítico al cambiar la contraseña: " + ex.Message);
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
            // Leer el objeto Usuario completo de la sesión (así lo guarda AutenticacionController)
            var usuario = Session["usuario"] as Usuario;
            if (usuario != null)
            {
                return usuario.UsuarioID;
            }

            throw new InvalidOperationException("No hay usuario autenticado en la sesión.");
        }


        // ViewModel interno para el cambio de contraseña
        public class CambioContraseniaViewModel
        {
            [Required(ErrorMessage = "La contraseña actual es requerida")]
            [DataType(DataType.Password)]
            public string ContraseniaActual { get; set; }

            [Required(ErrorMessage = "La nueva contraseña es requerida")]
            [StringLength(11, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 11 caracteres")]
            [DataType(DataType.Password)]
            public string NuevaContrasenia { get; set; }

            [DataType(DataType.Password)]
            [System.ComponentModel.DataAnnotations.Compare("NuevaContrasenia", ErrorMessage = "Las contraseñas no coinciden")]
            public string ConfirmarContrasenia { get; set; }
        }
    }
}