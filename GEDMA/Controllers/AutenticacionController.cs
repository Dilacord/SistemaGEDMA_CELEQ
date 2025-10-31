using GEDMA.Models;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;


namespace GEDMA.Controllers
{
    public class AutenticacionController : Controller
    {
        private BDGEDMAEntities db = new BDGEDMAEntities(); // EF Context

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
                // Buscar usuario por correo o cédula
                var usuario = db.Usuario.FirstOrDefault(u => u.Cedula == model.Usuario);

                if (usuario == null)
                {
                    TempData["Mensaje"] = "Usuario y/o contraseña incorrectos.";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Login", "Autenticacion");
                }

                if (usuario.EstadoUsuario != "Habilitado")
                {
                    TempData["Mensaje"] = "Usuario inhabilitado. Contacte al administrador.";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Login", "Autenticacion");
                }

                // Validar contraseña
                if (!VerificarContrasenia(model.Contrasenia, usuario.ContraseniaHash))
                {
                    TempData["Mensaje"] = "Usuario y/o contraseña incorrectos.";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Login", "Autenticacion");
                }

                // Guardar sesión
                Session["usuario"] = usuario;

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

        private bool VerificarContrasenia(string contrasenia, string hash)
        {
            // Hash simple con SHA256 (puedes mejorar con BCrypt o PBKDF2)
            using (SHA256 sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(contrasenia));
                var hashIngresado = Convert.ToBase64String(bytes);
                return hashIngresado == hash;
            }
        }
    }

}
