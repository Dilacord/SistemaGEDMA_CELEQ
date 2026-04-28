//using System;
//using System.Collections.Generic;
//using System.Data.Entity;
//using System.Linq;
//using System.Web;
//using GEDMA.Models;
//namespace GEDMA.Services 
//{ 
//    public class PermisoDocService 
//    {
//        private readonly BDGEDMAEntities _db; 
        
//        public PermisoDocService(BDGEDMAEntities db) 
//        { 
//            _db = db; 
//        }
        
//        public void AsignarPermisoDoc(int usuarioID, int documentoID, int permisoID, int asignado) 
//        {
//            var existe = _db.PermisoDocumento
//                .Any(p => p.UsuarioID == usuarioID 
//                && p.DocumentoID == documentoID 
//                && p.PermisoID == permisoID); 

//            if (existe) 
//                throw new InvalidOperationException("El usuario ya posee permiso para este documento."); 
//            var permiso = new PermisoDocumento 
//            {
//                UsuarioID = usuarioID, 
//                DocumentoID = documentoID,
//                PermisoID = permisoID, 
//                AsignadoPor = asignado, 
//                FechaAsignacion = DateTime.Now 
//            }; 
//            _db.PermisoDocumento.Add(permiso); 
//            _db.SaveChanges(); 
//        }
        
//        public bool PermisoDocAsignado(int usuarioID, int documentoID, string nomPermiso) 
//        {
//            return _db.PermisoDocumento
//                .Any(p => p.UsuarioID == usuarioID 
//                && p.DocumentoID == documentoID 
//                && p.Permiso.NomPermiso == nomPermiso); 
//        }
//        public IQueryable<PermisoDocumento> ObtenerPermisosDocumento(int usuarioID, int documentoID) 
//        {
//            return _db.PermisoDocumento.Where(p => p.UsuarioID == usuarioID && p.DocumentoID == documentoID); 
//        }
//        public void RevocarPermisosDocumento(int usuarioID, int documentoID, int permisoID, int confirmadoPorTI, bool dobleConfirmacion) 
//        {
//            var permiso = _db.PermisoDocumento
//                .FirstOrDefault(p => p.UsuarioID == usuarioID 
//                && p.DocumentoID == documentoID 
//                && p.PermisoID == permisoID); 

//            if (permiso != null) 
//            { 
//                _db.PermisoDocumento.Remove(permiso); 
//                _db.SaveChanges(); 
//            }
//        }
//        public bool UsuarioPermisos(int usuarioID, int documentoID, string nomPermiso)
//        {
//            bool porDocumento = _db.PermisoDocumento
//                .Any(p => p.UsuarioID == usuarioID
//                && p.DocumentoID == documentoID
//                && p.Permiso.NomPermiso == nomPermiso);

//            if (porDocumento) return true;
//            bool directo = _db.UsuarioPermiso
//                .Any(up => up.UsuarioID == usuarioID
//                && up.Permiso.NomPermiso == nomPermiso);

//            if (directo) return true;

//            var rolesUsuario = _db.Usuario
//                .Where(u => u.UsuarioID == usuarioID)
//                .Select(u => u.Rol.RolID);

//            bool porRol = _db.RolPermiso
//                .Any(rp => rolesUsuario.Contains(rp.RolID)
//                        && rp.Permiso.NomPermiso == nomPermiso);
//            return porRol;
//        }
//        public Documento ObtenerDocumento(int documentoID) 
//        {
//            return _db.Documento.FirstOrDefault(d => d.DocumentoID == documentoID); 
//        } 
//    } 
//}