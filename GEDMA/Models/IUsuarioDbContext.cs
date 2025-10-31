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

    int SaveChanges();
    DbEntityEntry Entry(object entity);
}
