using GEDMA.Models;
using GEDMA.Services;
using System;
using System.Web.Mvc;

namespace GEDMA.Controllers
{
    public class FavoritoController : Controller
    {
        private readonly FavoritoService favoritoService;

        public FavoritoController()
        {
            favoritoService = new FavoritoService(new BDGEDMAEntities());
        }

        public ActionResult Index()
        {
            Usuario usuario = Session["Usuario"] as Usuario;

            if (usuario == null)
                return RedirectToAction("Login", "Autenticacion");

            var favoritos = favoritoService.ObtenerFavoritos(usuario.UsuarioID);
            return View(favoritos);
        }

        [HttpPost]
        public JsonResult ToggleFavorito(int documentoId)
        {
            try
            {
                Usuario usuario = Session["Usuario"] as Usuario;

                if (usuario == null)
                {
                    return Json(new
                    {
                        ok = false,
                        mensaje = "Sesión expirada."
                    });
                }

                bool marcado = favoritoService.ToggleFavorito(usuario.UsuarioID, documentoId);

                return Json(new
                {
                    ok = true,
                    marcado = marcado,
                    mensaje = marcado
                        ? "Documento marcado como favorito."
                        : "Documento desmarcado de favoritos."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    ok = false,
                    mensaje = ex.Message
                });
            }
        }

        [HttpGet]
        public JsonResult EsFavorito(int documentoId)
        {
            try
            {
                Usuario usuario = Session["Usuario"] as Usuario;

                if (usuario == null)
                {
                    return Json(new
                    {
                        ok = false,
                        mensaje = "Sesión expirada."
                    }, JsonRequestBehavior.AllowGet);
                }

                bool esFav = favoritoService.EsFavorito(usuario.UsuarioID, documentoId);

                return Json(new
                {
                    ok = true,
                    esFavorito = esFav
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    ok = false,
                    mensaje = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}