using GEDMA.Models;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace GEDMA.Services
{
    public class FavoritoService
    {
        private readonly BDGEDMAEntities db;

        public FavoritoService(BDGEDMAEntities context)
        {
            db = context;
        }

        public bool EsFavorito(int usuarioId, int documentoId)
        {
            return db.DocumentoFavorito
                .Any(f => f.UsuarioID == usuarioId
                       && f.DocumentoID == documentoId
                       && f.MarcadoFav == true);
        }

        public bool ToggleFavorito(int usuarioId, int documentoId)
        {
            var favorito = db.DocumentoFavorito
                .FirstOrDefault(f => f.UsuarioID == usuarioId
                                  && f.DocumentoID == documentoId);

            if (favorito == null)
            {
                favorito = new DocumentoFavorito
                {
                    UsuarioID = usuarioId,
                    DocumentoID = documentoId,
                    MarcadoFav = true
                };

                db.DocumentoFavorito.Add(favorito);
                db.SaveChanges();

                return true;
            }

            favorito.MarcadoFav = !favorito.MarcadoFav;
            db.Entry(favorito).State = EntityState.Modified;
            db.SaveChanges();

            return favorito.MarcadoFav == true;
        }

        public List<Documento> ObtenerFavoritos(int usuarioId)
        {
            var idsDocumentos = db.DocumentoFavorito
                .Where(f => f.UsuarioID == usuarioId && f.MarcadoFav == true)
                .Select(f => f.DocumentoID)
                .ToList();

            return db.Documento
                .Include(d => d.EstadoDocumento)
                .Where(d => idsDocumentos.Contains(d.DocumentoID)
                         && d.Eliminado == false
                         && d.EstadoDocumento.NomEstado != "Anulado")
                .OrderByDescending(d => d.FechaCreacion)
                .ToList();
        }
    }
}