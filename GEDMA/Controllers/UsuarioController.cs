using GEDMA.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web.Mvc;


namespace GEDMA.Controllers
{
    public class UsuarioController : Controller
    {
        private IUsuarioDbContext _db;

        // Constructor por defecto (para uso normal en la app)
        public UsuarioController() : this(new BDGEDMAEntities()) { }

        // Constructor para pruebas unitarias (recibe el contexto simulado)
        public UsuarioController(IUsuarioDbContext db)
        {
            _db = db;
        }

       // private BDGEDMAEntities db = new BDGEDMAEntities();

        public ActionResult Registrar()
        {
            ViewBag.Roles = _db.Rol.ToList() ?? new List<Rol>(); // Para mostrar lista de roles en un dropdown
            ViewBag.Puestos = _db.Puesto.ToList() ?? new List<Puesto>();

            var usuario = new Usuario();
            return View(usuario);


        }
        // POST: Usuario/Registrar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Registrar(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                //valida duplicados
                if (_db.Usuario.Any(u => u.Cedula == usuario.Cedula || u.Correo == usuario.Correo))
                {
                    ModelState.AddModelError("", "Ya existe un usuario con esta cédula o correo.");
                    ViewBag.Roles = _db.Rol.ToList() ?? new List<Rol>();
                    ViewBag.Puestos = _db.Puesto.ToList() ?? new List<Puesto>();
                    return View(usuario);
                }

                //para asignar valores iniciales
                string tempContrasenia = GenerarContraseniaTemporal();
                NotificarCorreo(usuario.Correo.ToLower(), tempContrasenia);
                usuario.ContraseniaHash = GEDMA.Helpers.HashHelper.GenerarSHA256(tempContrasenia);
                usuario.RequiereCamContra = true;
                usuario.FechaUltiCamContra = DateTime.Now;
                usuario.DobleFactorActivo = true;
                usuario.CorreoMostrar = usuario.Correo;
                usuario.Correo = usuario.Correo.ToLower();


                //valores iniciales por defecto (luego obligatorios)
                //valores iniciales por defecto (luego obligatorios)
                usuario.EstadoUsuario = "Habilitado";
                usuario.UltimoDobleFactor = System.DateTime.Now ;
                usuario.TipoEntidad = "Física";
                usuario.TipoUsuario = "Interno";

                _db.Usuario.Add(usuario);
                _db.SaveChanges();

                LogBitacora.AgregarActividad(0/*CAMBIAR CUANDO SE HAGA LOGIN*/, "Usuarios", DateTime.Now, "Agregar", "Se creó el usuario: " + usuario.NomCompleto);

                //Implementar luego*****************************
                // EmailService.Enviar(usuario.Correo, "Cuenta creada", $"Su contraseña temporal es: {tempContrasenia}");
                TempData["Mensaje"] = "Usuario registrado con éxito. Se ha enviado la contraseña temporal al correo.";
                TempData["Tipo"] = "success";
                return RedirectToAction("ListaUsuarios");
            }


            ViewBag.Roles = _db.Rol.ToList();
            ViewBag.Puestos = _db.Puesto.ToList();
            return View(usuario);
        }

        private void NotificarCorreo(string correoDestino, string contrasenia)
        {
            try
            {
                // Crear el mensaje
                MailMessage correo = new MailMessage
                {
                    From = new MailAddress("gedmaceleq@gmail.com", "GEDMA-CELEQ")
                };
                correo.To.Add(correoDestino);
                correo.Subject = "Contraseña temporal";
                correo.Body = "Esta es su contraseña temporal: " + contrasenia;
                correo.IsBodyHtml = false; // cambia a true si envías HTML

                // Configurar el cliente SMTP
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential("gedmaceleq@gmail.com", "lmni xryd nahx sbsh"),
                    EnableSsl = true
                };

                // Enviar el correo
                smtp.Send(correo);

                //Console.WriteLine("Correo enviado correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al enviar el correo: " + ex.Message);
            }
        }

        private string GenerarContraseniaTemporal()
        {
            return Guid.NewGuid().ToString().Substring(0, 8) + "!";
        }


        //Parte de administrar usuario HU-018


        public ActionResult ListaUsuarios()
        {
            ViewBag.Mensaje = TempData["Mensaje"];
            ViewBag.Tipo = TempData["Tipo"];
            return View();
        }

        [HttpPost]
        public JsonResult ObtenerUsuarios()
        {
            List<UsuarioListado> usuarioListados = new List<UsuarioListado>();
            List<Usuario> usuariosBD = _db.Usuario.ToList();
            foreach (Usuario usuario in usuariosBD)
            {
                usuarioListados.Add(new UsuarioListado()
                {
                    Nombre = usuario.NomCompleto,
                    Cedula = usuario.Cedula,
                    Correo = usuario.CorreoMostrar,
                    Estado = usuario.EstadoUsuario,
                    UsuarioId = usuario.UsuarioID
                });
            }

            return Json(usuarioListados, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ActualizarEstado(int idUsuario, string accion)
        {
            try
            {
                Usuario usuario = _db.Usuario.First(u => u.UsuarioID == idUsuario);

                usuario.EstadoUsuario = accion == "Inhabilitar" ? "Inhabilitado" : "Habilitado";

                _db.Entry(usuario).State = EntityState.Modified;
                _db.SaveChanges();

                LogBitacora.AgregarActividad(0/*CAMBIAR CUANDO SE HAGA LOGIN*/, "Usuarios", DateTime.Now, "Modificar", "Se modifica el estado del usuario: " + usuario.NomCompleto);

                TempData["Mensaje"] = "El estado del usuario se actualizó con éxito.";
                TempData["Tipo"] = "success";
                return Json(true, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Ocurrió un error al actualizar el estado del usuario.";
                TempData["Tipo"] = "warning";
                return Json(false, JsonRequestBehavior.AllowGet);
            }

        }

        //public ActionResult Editar(int id)
        //{

        //        var usuario = _db.Usuario.FirstOrDefault(u => u.UsuarioID == id);
        //        if (usuario == null)
        //        {
        //            return HttpNotFound();
        //        }

        //        var model = new UsuarioEditarViewModel
        //        {
        //            UsuarioID = usuario.UsuarioID,
        //            NomCompleto = usuario.NomCompleto,
        //            Cedula = usuario.Cedula,
        //            Correo = usuario.Correo,
        //            Telefono = usuario.Telefono,
        //            Direccion = usuario.Direccion,
        //            RolID = usuario.RolID,
        //            PuestoID = usuario.PuestoID
        //        };

        //        ViewBag.TipoUsuario = usuario.TipoUsuario;
        //        ViewBag.NombreCompleto = usuario.NomCompleto;
        //        ViewBag.Cedula = usuario.Cedula;
        //        ViewBag.Rol = usuario.Rol != null ? usuario.Rol.NombreRol : "";
        //    ViewBag.Unidad = usuario.Puesto != null ? usuario.Puesto.NomPuesto : "";


        //    ViewBag.TipoUsuario = usuario.TipoUsuario;
        //    bool esAdmin = usuario.Rol != null && usuario.RolID == 1004; //Antes había un 1
        //    ViewBag.EsAdmin = esAdmin;

        //        return View(model);
        //    }

        public ActionResult Editar(int id)
        {
            var usuario = _db.Usuario.FirstOrDefault(u => u.UsuarioID == id);
            if (usuario == null)
            {
                return HttpNotFound();
            }

            var model = new UsuarioEditarViewModel
            {
                UsuarioID = usuario.UsuarioID,
                NomCompleto = usuario.NomCompleto,
                Cedula = usuario.Cedula,
                Correo = usuario.Correo,
                Telefono = usuario.Telefono,
                Direccion = usuario.Direccion,
                RolID = usuario.RolID,
                PuestoID = usuario.PuestoID
            };

            ViewBag.TipoUsuario = usuario.TipoUsuario;
            ViewBag.NombreCompleto = usuario.NomCompleto;
            ViewBag.Cedula = usuario.Cedula;
            //ViewBag.Rol = usuario.Rol != null ? usuario.Rol.NombreRol : "";
            //ViewBag.Unidad = usuario.Puesto != null ? usuario.Puesto.NomPuesto : "";

            string rolNombre = usuario.Rol != null
    ? usuario.Rol.NombreRol
    : _db.Rol.Where(r => r.RolID == usuario.RolID).Select(r => r.NombreRol).FirstOrDefault() ?? "";

            string puestoNombre = usuario.Puesto != null
                ? usuario.Puesto.NomPuesto
                : _db.Puesto.Where(p => p.PuestoID == usuario.PuestoID).Select(p => p.NomPuesto).FirstOrDefault() ?? "";

            ViewBag.RolName = rolNombre;
            ViewBag.PuestoName = puestoNombre;

            //Nuevo
            ViewBag.Roles = new SelectList(_db.Rol.ToList(), "RolID", "NombreRol", usuario.RolID);
            ViewBag.Puestos = new SelectList(_db.Puesto.ToList(), "PuestoID", "NomPuesto", usuario.PuestoID);


            // Obtener el usuario autenticado desde la sesión (o desde tu mecanismo de auth real)
            int usuarioActualId = 0;
            if (Session["usuario"] != null)
            {
                usuarioActualId = Convert.ToInt32(((Usuario)Session["usuario"]).UsuarioID);
            }
            else
            {
                // Fallback de simulación: eliminar esto en producción y usar el id real del login
                Session["UsuarioID"] = 2012;
                usuarioActualId = 2012;
            }

            var usuarioActual = _db.Usuario.FirstOrDefault(u => u.UsuarioID == usuarioActualId);

            // Verificar si el usuario autenticado es admin
            bool esAdmin = usuarioActual != null && usuarioActual.RolID == 1004;
            ViewBag.EsAdmin = esAdmin;
            ViewBag.TipoUsuario = usuario.TipoUsuario;

            return View(model);
        }


        // POST: Usuario/Editar
        // [HttpPost]
        // [ValidateAntiForgeryToken]
        // public ActionResult EditarUsuario(UsuarioEditarViewModel model)
        // {
        //     Session["UsuarioID"] = 2012; // Simulación de usuario autenticado
        //     if (!ModelState.IsValid)
        //     {
        //         return View(model);
        //     }

        //     //using (var db = new BDGEDMAEntities())
        //     //{
        //         var usuario = _db.Usuario.FirstOrDefault(u => u.UsuarioID == model.UsuarioID);
        //         if (usuario == null)
        //         {
        //             return HttpNotFound();
        //         }

        //         int usuarioActualId = Convert.ToInt32(Session["UsuarioID"]);
        //         var usuarioActual = _db.Usuario.FirstOrDefault(u => u.UsuarioID == usuarioActualId);
        //         bool esAdmin = usuarioActual != null && usuarioActual.RolID == 1004; //Antes había un 1

        //         if (usuario.DobleFactorActivo != true)
        //         {
        //             TempData["Error"] = "Debes activar la autenticación de doble factor para modificar tus datos.";
        //             return RedirectToAction("Editar", new { id = model.UsuarioID });
        //         }

        //         if (!string.IsNullOrEmpty(model.Contrasenia))
        //         {
        //             if (!EsContraseniaValida(model.Contrasenia))
        //             {
        //                 TempData["Error"] = "La contraseña debe tener entre 8 y 11 caracteres, incluir mayúsculas, minúsculas, números y caracteres especiales.";
        //                 return RedirectToAction("Editar", new { id = model.UsuarioID });
        //             }
        //         }

        //         if (esAdmin)
        //         {
        //             usuario.NomCompleto = model.NomCompleto;
        //             usuario.Cedula = model.Cedula;
        //             usuario.Correo = model.Correo;
        //         usuario.CorreoMostrar = model.Correo;
        //         if (!string.IsNullOrEmpty(model.Contrasenia)) usuario.ContraseniaHash = model.Contrasenia;
        //             usuario.Telefono = model.Telefono;
        //             usuario.Direccion = model.Direccion;
        //             usuario.RolID = model.RolID;
        //             usuario.PuestoID = model.PuestoID;

        //         }
        //         else if (usuario.TipoUsuario == "Interno" && usuarioActualId == model.UsuarioID)
        //         {
        //             usuario.Telefono = model.Telefono;
        //         }
        //         else if (usuario.TipoUsuario == "Externo" && usuarioActualId == model.UsuarioID)
        //         {
        //             usuario.Correo = model.Correo;
        //             usuario.CorreoMostrar = model.Correo;
        //             if (!string.IsNullOrEmpty(model.Contrasenia)) usuario.ContraseniaHash = model.Contrasenia;
        //             usuario.Telefono = model.Telefono;
        //             usuario.Direccion = model.Direccion;
        //         }
        //         else
        //         {
        //             TempData["Error"] = "No tienes permisos para editar estos datos.";
        //             return RedirectToAction("Editar", new { id = model.UsuarioID });
        //         }

        //     // _db.SaveChanges();

        //        // System.Diagnostics.Debug.WriteLine("Estado de la entidad: " + _db.Entry(usuario).State);

        //       //  _db.Entry(usuario).State = EntityState.Modified;
        //         _db.SaveChanges();

        //     //catch (DbEntityValidationException ex)
        //     //{
        //     //    foreach (var eve in ex.EntityValidationErrors)
        //     //    {
        //     //        System.Diagnostics.Debug.WriteLine(
        //     //            $"Entidad: {eve.Entry.Entity.GetType().Name}, Estado: {eve.Entry.State}");

        //     //        foreach (var ve in eve.ValidationErrors)
        //     //        {
        //     //            System.Diagnostics.Debug.WriteLine(
        //     //                $"- Propiedad: {ve.PropertyName}, Error: {ve.ErrorMessage}");
        //     //        }
        //     //    }

        //     //    throw; // vuelve a lanzar la excepción para verla en el navegador
        //     //}


        //     return RedirectToAction("Index", "Home");
        //     }
        //// }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditarUsuario(UsuarioEditarViewModel model)
        {
            //Session["UsuarioID"] = 2012; // Simulación de usuario autenticado
            if (!ModelState.IsValid)
            {
                //Nuevo
                ViewBag.Roles = new SelectList(_db.Rol.ToList(), "RolID", "NombreRol", model.RolID);
                ViewBag.Puestos = new SelectList(_db.Puesto.ToList(), "PuestoID", "NomPuesto", model.PuestoID);

                //Hasta ahí es nuevo
                return View(model);
            }

            var usuario = _db.Usuario.FirstOrDefault(u => u.UsuarioID == model.UsuarioID);
            if (usuario == null)
            {
                return HttpNotFound();
            }

            int usuarioActualId = Convert.ToInt32(((Usuario)Session["usuario"]).UsuarioID);
            var usuarioActual = _db.Usuario.FirstOrDefault(u => u.UsuarioID == usuarioActualId);
            bool esAdmin = usuarioActual != null && usuarioActual.RolID == 1004; //Antes había un 1

            if (usuario.DobleFactorActivo != true)
            {
                TempData["Error"] = "Debes activar la autenticación de doble factor para modificar tus datos.";
                return RedirectToAction("Editar", new { id = model.UsuarioID });
            }

            if (!string.IsNullOrEmpty(model.Contrasenia))
            {
                if (!EsContraseniaValida(model.Contrasenia))
                {
                    TempData["Error"] = "La contraseña debe tener entre 8 y 11 caracteres, incluir mayúsculas, minúsculas, números y caracteres especiales.";
                    return RedirectToAction("Editar", new { id = model.UsuarioID });
                }
            }

            if (esAdmin)
            {
                usuario.NomCompleto = model.NomCompleto;
                usuario.Cedula = model.Cedula;
                usuario.Correo = model.Correo;
                usuario.CorreoMostrar = model.Correo;
                if (!string.IsNullOrEmpty(model.Contrasenia)) usuario.ContraseniaHash = GEDMA.Helpers.HashHelper.GenerarSHA256(model.Contrasenia);
                usuario.Telefono = model.Telefono;
                usuario.Direccion = model.Direccion;

                // Validar que el Rol enviado exista antes de asignarlo
                if (_db.Rol.Any(r => r.RolID == model.RolID))
                {
                    usuario.RolID = model.RolID;
                }
                else
                {
                    TempData["Error"] = "Rol seleccionado inválido.";
                    return RedirectToAction("Editar", new { id = model.UsuarioID });
                }

                // Validar que el Puesto enviado exista antes de asignarlo.
                // Si el cliente envía 0 o nulo, dejamos el puesto como estaba.
                if (model.PuestoID != 0)
                {
                    if (_db.Puesto.Any(p => p.PuestoID == model.PuestoID))
                    {
                        usuario.PuestoID = model.PuestoID;
                    }
                    else
                    {
                        TempData["Error"] = "Puesto seleccionado inválido.";
                        return RedirectToAction("Editar", new { id = model.UsuarioID });
                    }
                }
            }
            else if (usuario.TipoUsuario == "Interno" && usuarioActualId == model.UsuarioID)
            {
                usuario.Telefono = model.Telefono;
            }
            else if (usuario.TipoUsuario == "Externo" && usuarioActualId == model.UsuarioID)
            {
                usuario.Correo = model.Correo;
                usuario.CorreoMostrar = model.Correo;
                if (!string.IsNullOrEmpty(model.Contrasenia)) usuario.ContraseniaHash = GEDMA.Helpers.HashHelper.GenerarSHA256(model.Contrasenia);
                usuario.Telefono = model.Telefono;
                usuario.Direccion = model.Direccion;
            }
            else
            {
                TempData["Error"] = "No tienes permisos para editar estos datos.";
                return RedirectToAction("Editar", new { id = model.UsuarioID });
            }

            try
            {
                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                // Mensaje genérico para FK u otros errores de BD; puedes loggear 'ex' para detalles
                TempData["Error"] = "Ocurrió un error al guardar los cambios. Verifica que el Rol y el Puesto existan.";
                return RedirectToAction("Editar", new { id = model.UsuarioID });
            }

            return RedirectToAction("ListaUsuarios", "Usuario");
        }

        private bool EsContraseniaValida(string contrasenia)
        {
            if (string.IsNullOrEmpty(contrasenia)) return false;
            if (contrasenia.Length < 8 || contrasenia.Length > 11) return false;
            bool tieneMayuscula = contrasenia.Any(char.IsUpper);
            bool tieneMinuscula = contrasenia.Any(char.IsLower);
            bool tieneNumero = contrasenia.Any(char.IsDigit);
            bool tieneEspecial = contrasenia.Any(c => !char.IsLetterOrDigit(c));
            return tieneMayuscula && tieneMinuscula && tieneNumero && tieneEspecial;
        }

        // GET: Usuarios
        public ActionResult Index()
        {
            var usuarios = _db.Usuario.Include("Rol").Include("Puesto").ToList();
            return View(usuarios);
        }

        // GET: Usuarios/Detalles/5
        public ActionResult Detalles(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Usuario usuario = _db.Usuario.Find(id);
            if (usuario == null) return HttpNotFound();

            return View(usuario);
        }

        // GET: Usuarios/Crear
        public ActionResult Crear()
        {
            ViewBag.RolID = new SelectList(_db.Rol, "RolID", "NombreRol");
            ViewBag.PuestoID = new SelectList(_db.Puesto, "PuestoID", "NombrePuesto");
            return View();
        }

        // POST: Usuarios/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                // Validar cédula única
                if (_db.Usuario.Any(u => u.Cedula == usuario.Cedula))
                {
                    ModelState.AddModelError("Cedula", "Ya existe un usuario con esta cédula.");
                    ViewBag.RolID = new SelectList(_db.Rol, "RolID", "NombreRol", usuario.RolID);
                    ViewBag.PuestoID = new SelectList(_db.Puesto, "PuestoID", "NombrePuesto", usuario.PuestoID);
                    return View(usuario);
                }

                string tempContrasenia = GenerarContraseniaTemporal();
                usuario.ContraseniaHash = GEDMA.Helpers.HashHelper.GenerarSHA256(tempContrasenia);
                usuario.EstadoUsuario = "Habilitado";
                usuario.FechaUltiCamContra = System.DateTime.Now;
                usuario.RequiereCamContra = true;

                _db.Usuario.Add(usuario);
                _db.SaveChanges();

                NotificarCorreo(usuario.Correo.ToLower(), tempContrasenia);
                return RedirectToAction("Index");
            }

            ViewBag.RolID = new SelectList(_db.Rol, "RolID", "NombreRol", usuario.RolID);
            ViewBag.PuestoID = new SelectList(_db.Puesto, "PuestoID", "NombrePuesto", usuario.PuestoID);
            return View(usuario);
        }

        // POST: Usuarios/Editar/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Editar(Usuario usuario)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var usuarioBD = _db.Usuario.Find(usuario.UsuarioID);
        //        if (usuarioBD == null) return HttpNotFound();

        //        // Actualizamos solo los campos editables
        //        usuarioBD.NomCompleto = usuario.NomCompleto;
        //        usuarioBD.Cedula = usuario.Cedula;
        //        usuarioBD.Correo = usuario.Correo;
        //        usuarioBD.Telefono = usuario.Telefono;
        //        usuarioBD.Direccion = usuario.Direccion;
        //        usuarioBD.RolID = usuario.RolID;
        //        usuarioBD.PuestoID = usuario.PuestoID;
        //        usuarioBD.EstadoUsuario = usuario.EstadoUsuario;

        //        _db.SaveChanges();
        //        return RedirectToAction("Index");
        //    }

        //    ViewBag.RolID = new SelectList(_db.Rol, "RolID", "NombreRol", usuario.RolID);
        //    ViewBag.PuestoID = new SelectList(_db.Puesto, "PuestoID", "NombrePuesto", usuario.PuestoID);
        //    return View(usuario);
        //}

        // GET: Usuarios/Eliminar/5
        public ActionResult Eliminar(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Usuario usuario = _db.Usuario.Find(id);
            if (usuario == null) return HttpNotFound();

            return View(usuario);
        }

        // POST: Usuarios/Eliminar/5
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public ActionResult EliminarConfirmado(int id)
        {
            Usuario usuario = _db.Usuario.Find(id);
            _db.Usuario.Remove(usuario);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }

    }

}
