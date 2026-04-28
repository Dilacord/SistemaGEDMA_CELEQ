//using System;
//using System.Collections.Generic;
//using System.Data.Entity;
//using System.Linq;
//using System.Web;
//using System.Web.Mvc;
//using GEDMA.Models;
//using GEDMA.Services;

//namespace GEDMA.Controllers
//{
//    public class PermisosDocController : Controller
//    {
//        private readonly PermisoDocService permisoService;

//        public PermisosDocController()
//        {
//            permisoService = new PermisoDocService(new BDGEDMAEntities());
//        }
//        // Ver documento
//        public ActionResult Ver(int id)
//        {
//            int usuarioId = ObtenerUsuarioActualId();

//            if (!permisoService.UsuarioPermisos(usuarioId, id, "Lectura"))
//                return new HttpUnauthorizedResult("No tiene permiso para ver este documento");

//            var documento = permisoService.ObtenerDocumento(id);
//            return View(documento);
//        }

//        // Editar documento
//        public ActionResult Editar(int id)
//        {
//            int usuarioId = ObtenerUsuarioActualId();

//            if (!permisoService.UsuarioPermisos(usuarioId, id, "Edición"))
//                return new HttpUnauthorizedResult("No tiene permiso para editar este documento");

//            var documento = permisoService.ObtenerDocumento(id);
//            return View(documento);
//        }

        
//        [HttpPost]
//        public ActionResult RevocarPermiso(int usuarioId, int documentoId, int permisoId, bool confirmar1, bool confirmar2)
//        {
//            if (!(confirmar1 && confirmar2))
//                return new HttpStatusCodeResult(400, "Se requiere doble confirmación del equipo de TI para revocar permisos.");

//            permisoService.RevocarPermisosDocumento(usuarioId, documentoId, permisoId, ObtenerUsuarioActualId(), true);

//            return RedirectToAction("Index");
//        }

//        private int ObtenerUsuarioActualId()
//        {
//            int usuarioActualID = Convert.ToInt32(Session["UsuarioID"]);
//            return usuarioActualID;
//        }
//    }
//}
