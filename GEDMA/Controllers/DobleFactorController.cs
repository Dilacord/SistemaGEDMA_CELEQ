using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GEDMA.Models;
using GEDMA.Services;
using static System.Collections.Specialized.BitVector32;

namespace GEDMA.Controllers
{
    public class DobleFactorController : Controller
    {
        // private readonly BDGEDMAEntities db = new BDGEDMAEntities();

        private readonly IUsuarioDbContext db;
        public DobleFactorController() : this(new BDGEDMAEntities()) { }

        public DobleFactorController(IUsuarioDbContext context)
        {
            db = context;
        }

        [HttpPost]
        public ActionResult Login(string correo, string contrasenia)
        {
            
            var usuario = db.Usuario
                .FirstOrDefault(u => u.Correo == correo && u.ContraseniaHash == contrasenia);

            if (usuario == null)
            {
                ViewBag.Error = "Usuario o contraseña incorrecto";
                return View();
            }

            var dobleFactor = new DobleFactorService(db);

            
            bool requiere2FA = false;

            if (usuario.DobleFactorActivo == true)
            {
                
                if (usuario.UltimoDobleFactor.Date != DateTime.Now.Date)
                    requiere2FA = true;
            }

            if (requiere2FA)
            {
                string codigoGenerado = dobleFactor.GenerarCodigo(usuario.UsuarioID);
                Session["UsuarioIDPendiente2FA"] = usuario.UsuarioID;
                return View("IngresarCodigo");
            }

           
            Session["UsuarioId"] = usuario.UsuarioID;
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public ActionResult VerificarCodigo(string codigoIngresado)
        {
            if (Session["UsuarioIDPendiente2FA"] != null)
            {
                int usuarioId = (int)Session["UsuarioIDPendiente2FA"];
                var dobleFactor = new DobleFactorService(db);

                if (dobleFactor.ValidarCodigo(usuarioId, codigoIngresado))
                {
                    
                    var usuario = db.Usuario.Find(usuarioId);
                    if (usuario != null)
                    {
                        usuario.UltimoDobleFactor = DateTime.Now;
                        db.SaveChanges();
                    }

                    Session["UsuarioId"] = usuarioId;
                    Session.Remove("UsuarioIDPendiente2FA");
                    return RedirectToAction("Index", "Home");
                }

                ViewBag.Error = "Código inválido o expirado";
                return View("IngresarCodigo");
            }

            return RedirectToAction("Login");
        }
    }
}