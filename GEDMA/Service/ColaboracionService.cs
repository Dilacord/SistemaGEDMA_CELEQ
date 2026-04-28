using GEDMA.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace GEDMA.Services
{
    public class ColaboracionService
    {
        private IUsuarioDbContext db;

        public ColaboracionService(IUsuarioDbContext context)
        {
            db = context;
        }

        public bool EsUsuarioDesignado(int usuarioId, int documentoId)
        {
            return db.DocumentoColaborador
                .Any(dc => dc.UsuarioID == usuarioId
                        && dc.DocumentoID == documentoId);
        }

        public bool PuedeComentar(int usuarioId, int documentoId)
        {
            return db.DocumentoColaborador
                .Any(dc => dc.UsuarioID == usuarioId
                        && dc.DocumentoID == documentoId
                        && dc.PuedeComentar == true);
        }

        public bool PuedeEditar(int usuarioId, int documentoId)
        {
            return db.DocumentoColaborador
                .Any(dc => dc.UsuarioID == usuarioId
                        && dc.DocumentoID == documentoId
                        && dc.PuedeEditar == true);
        }

        public bool GuardarComentario(int documentoId, int usuarioId, string comentario)
        {
            if (!PuedeComentar(usuarioId, documentoId))
                return false;

            var doc = db.Documento
                .Include("EstadoDocumento")
                .FirstOrDefault(d => d.DocumentoID == documentoId && d.Eliminado == false);

            if (doc == null || doc.EstadoDocumento == null || doc.EstadoDocumento.NomEstado != "Borrador")
                return false;

            LogBitacora.AgregarActividad(
                idUsuario: usuarioId,
                modulo: "Colaboración",
                fechaHora: DateTime.Now,
                accion: "Comentario",
                descripcion: $"Doc #{documentoId} - {doc.TituloDoc}: {comentario}"
            );

            return true;
        }

        public bool GuardarEdicion(int documentoId, int usuarioId, string nuevoCuerpo)
        {
            if (!PuedeEditar(usuarioId, documentoId))
                return false;

            var doc = db.Documento
                .Include("EstadoDocumento")
                .FirstOrDefault(d => d.DocumentoID == documentoId && d.Eliminado == false);

            if (doc == null || doc.EstadoDocumento == null || doc.EstadoDocumento.NomEstado != "Borrador")
                return false;

            doc.CuerpoDoc = nuevoCuerpo;
            doc.FechaModificacion = DateTime.Now;
            db.SaveChanges();

            LogBitacora.AgregarActividad(
                idUsuario: usuarioId,
                modulo: "Colaboración",
                fechaHora: DateTime.Now,
                accion: "Edición",
                descripcion: $"Doc #{documentoId} - {doc.TituloDoc}: contenido editado"
            );

            return true;
        }

        public bool DespacharDocumento(int documentoId, int usuarioId)
        {
            if (!EsUsuarioDesignado(usuarioId, documentoId))
                return false;

            var doc = db.Documento
                .Include("EstadoDocumento")
                .FirstOrDefault(d => d.DocumentoID == documentoId && d.Eliminado == false);

            if (doc == null || doc.EstadoDocumento == null || doc.EstadoDocumento.NomEstado != "Borrador")
                return false;

            var estadoDespachado = db.EstadoDocumento
                .FirstOrDefault(e => e.NomEstado == "Despachado");

            if (estadoDespachado == null)
                return false;

            doc.EstadoDocID = estadoDespachado.EstadoDocID;
            doc.FechaModificacion = DateTime.Now;
            db.SaveChanges();

            LogBitacora.AgregarActividad(
                idUsuario: usuarioId,
                modulo: "Colaboración",
                fechaHora: DateTime.Now,
                accion: "Despacho",
                descripcion: $"Doc #{documentoId} - {doc.TituloDoc}: despachado para aprobación"
            );

            return true;
        }

        public List<Documento> ObtenerBorradoresParaUsuario(int usuarioId)
        {
            var documentosPermitidos = db.DocumentoColaborador
                .Where(dc => dc.UsuarioID == usuarioId)
                .Select(dc => dc.DocumentoID)
                .ToList();

            return db.Documento
                .Include("EstadoDocumento")
                .Where(d => documentosPermitidos.Contains(d.DocumentoID)
                         && d.Eliminado == false
                         && d.EstadoDocumento != null
                         && d.EstadoDocumento.NomEstado == "Borrador")
                .OrderByDescending(d => d.FechaCreacion)
                .ToList();
        }

        public List<Bitacora> ObtenerHistorial(int documentoId)
        {
            string prefijo = $"Doc #{documentoId}";
            return db.Bitacora
                .Where(b => b.Modulo == "Colaboración"
                         && b.Descripcion.StartsWith(prefijo))
                .OrderByDescending(b => b.FechaHora)
                .ToList();
        }
    }
}
