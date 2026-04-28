using GEDMA.Models;
using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;

 public interface IUsuarioDbContext : IDisposable
{
    IDbSet<Usuario> Usuario { get; }
    IDbSet<Rol> Rol { get; }
    IDbSet<Puesto> Puesto { get; }
    IDbSet<CodigoDobleFactor> CodigoDobleFactor { get; }
    IDbSet<Documento> Documento { get; }
    IDbSet<DocumentosAsignados> DocumentosAsignados { get; }
    IDbSet<Permiso> Permiso { get; }
    IDbSet<RolPermiso> RolPermiso { get; }
    IDbSet<PuestoRol> PuestoRol { get; }
    IDbSet<EstadoDocumento> EstadoDocumento { get; }
    IDbSet<TipoDocumento> TipoDocumento { get; }
    IDbSet<DocumentoColaborador> DocumentoColaborador { get; }
    IDbSet<Bitacora> Bitacora { get; }
    IDbSet<DespachoDocumento> DespachoDocumento { get; }
    IDbSet<DestinatarioDocumento> DestinatarioDocumento { get; }
    IDbSet<Unidad> Unidad { get; }
    IDbSet<UsuarioPermiso> UsuarioPermiso { get; }
    IDbSet<PermisoDocumento> PermisoDocumento { get; }

    int SaveChanges();
    DbEntityEntry Entry(object entity);
}
