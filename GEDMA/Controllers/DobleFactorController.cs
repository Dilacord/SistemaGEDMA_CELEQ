using GEDMA.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;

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



        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(string accion, DobleFactor model)
        {
            
            
            //Revisa si ya se inició sesión
            if (Session["UsuarioIDPendiente2FA"] == null)
            {
                TempData["Mensaje"] = "Ya se ha verificado su inicio de sesión";
                TempData["Tipo"] = "warning";
                return RedirectToAction("Index");
            }

            int usuarioID = (int)Session["UsuarioIDPendiente2FA"];
            var usuario = db.Usuario.Find(usuarioID);

            if (accion == "enviar")
            {
                ModelState.Remove("FA");

                if (Session["TiempoEnvio"] != null)
                {
                    DateTime ultimoEnvio = (DateTime)Session["TiempoEnvio"];

                    int restantes = 0;

                    if(DateTime.Now < ultimoEnvio.AddSeconds(30))
                    {
                        restantes= 30 - (int)(DateTime.Now - ultimoEnvio).TotalSeconds;
                        TempData["Mensaje"] = "Código enviado recientemente, espere " + restantes + " segundos antes de volver a solicitarlo.";
                        TempData["Tipo"] = "warning";
                        return View(model);
                    }
                }

                string FA_2 = GenerarFA();

                //eliminar códigos expirados
                var expirados = db.CodigoDobleFactor.Where(c => c.UsuarioID == usuario.UsuarioID && c.Usado == false).ToList();
                
                foreach (var codigo in expirados)
                {
                    db.CodigoDobleFactor.Remove(codigo);
                }

                var codigoFA = new CodigoDobleFactor
                {
                    UsuarioID = usuario.UsuarioID,
                    CodigoHash = HashFA(FA_2),
                    FechaEnvio = DateTime.Now,
                    Usado = false
                };

                db.CodigoDobleFactor.Add(codigoFA);
                db.SaveChanges();


                try
                {
                    // Crear el mensaje
                    MailMessage correo = new MailMessage
                    {
                        From = new MailAddress("gedmaceleq@gmail.com", "GEDMA-CELEQ")
                    };
                    correo.To.Add(usuario.Correo);//usuario.Correo
                    correo.Subject = "Inicio de sesión de dos factores ";
                    correo.Body = "Su código de inicio de sesión: " + FA_2;
                    correo.IsBodyHtml = false; // cambia a true si envías HTML

                    // Configurar el cliente SMTP
                    SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587)
                    {
                        Credentials = new NetworkCredential("gedmaceleq@gmail.com", "lmni xryd nahx sbsh"),
                        EnableSsl = true
                    };

                    // Enviar el correo
                    smtp.Send(correo);
                    Session["TiempoEnvio"]=DateTime.Now;
                  
                    TempData["Mensaje"] = "Código enviado, verifique su correo.";
                    TempData["Tipo"] = "success";
                    return RedirectToAction("Index");

                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al enviar el correo: " + ex.Message);
                    TempData["Mensaje"] = "No se pudo enviar el correo.";
                    TempData["Tipo"] = "danger";
                }


            }


            if (accion == "verificar")
            {

                if (Session["TiempoEnvio"] == null)
                {
                    TempData["Mensaje"] = "No se ha solicitado un código";
                    TempData["Tipo"] = "warning";
                    return View();
                }

                if (string.IsNullOrEmpty(model.FA))
                {
                    TempData["Mensaje"] = "Ingrese el código.";
                    TempData["Tipo"] = "warning";
                    return View(model);
                }

                var codigo = db.CodigoDobleFactor.Where(c => c.UsuarioID == usuario.UsuarioID && c.Usado == false).OrderByDescending(c => c.FechaEnvio).FirstOrDefault();


                if (DateTime.Now> codigo.FechaEnvio.AddMinutes(5))
                {
                    TempData["Mensaje"] = "El código ha expirado";
                    TempData["Tipo"] = "warning";
                    return View(model);
                }

                if (!VerificarFA(model.FA, codigo.CodigoHash))
                {
                    TempData["Mensaje"] = "Código incorrecto";
                    TempData["Tipo"] = "danger";
                    return View(model);
                }

                codigo.Usado = true;
                codigo.FechaUso= DateTime.Now;
                usuario.UltimoDobleFactor= DateTime.Now;
                db.SaveChanges();


                Session["usuario"] = usuario;
                CargarPermisos(usuario);
                Session.Remove("UsuarioIDPendiente2FA");
                Session.Remove("TiempoEnvio");

                return RedirectToAction("Index", "Home");
            }
            return View();
            
        }


        private bool VerificarFA(string FA, string hash)
        {
            
            using (SHA256 sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(FA));
                var hashIngresado = Convert.ToBase64String(bytes);
                return hashIngresado == hash;
            }
        }

        private string GenerarFA()
        {
            Random rnd = new Random();
            return rnd.Next(100000, 999999).ToString();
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

        private string HashFA(string FA_2)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(FA_2));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}