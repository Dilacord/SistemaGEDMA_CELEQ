using GEDMA.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Linq.Expressions;

namespace UnitTestProject1
{
    // Simple in-memory IDbSet implementation for unit tests
    public class TestDbSet<T> : IDbSet<T> where T : class
    {
        private readonly ObservableCollection<T> _data;
        private readonly IQueryable _query;

        public TestDbSet()
        {
            _data = new ObservableCollection<T>();
            _query = _data.AsQueryable();
        }

        public T Add(T entity)
        {
            _data.Add(entity);
            return entity;
        }

        public T Remove(T entity)
        {
            _data.Remove(entity);
            return entity;
        }

        public T Attach(T entity)
        {
            if (!_data.Contains(entity)) _data.Add(entity);
            return entity;
        }

        public T Detach(T entity)
        {
            // Not part of IDbSet in EF; keep for compatibility
            return entity;
        }

        public T Create()
        {
            return Activator.CreateInstance<T>();
        }

        public TDerivedEntity Create<TDerivedEntity>() where TDerivedEntity : class, T
        {
            return Activator.CreateInstance<TDerivedEntity>();
        }

        public virtual T Find(params object[] keyValues)
        {
            // Best-effort Find: try common id patterns (TypeName + "ID" / "Id")
            if (keyValues == null || keyValues.Length == 0) return null;
            var key = keyValues[0];
            var props = typeof(T).GetProperties();
            var candidates = props.Where(p => string.Equals(p.Name, typeof(T).Name + "ID", StringComparison.OrdinalIgnoreCase)
                                             || string.Equals(p.Name, typeof(T).Name + "Id", StringComparison.OrdinalIgnoreCase)
                                             || string.Equals(p.Name, "ID", StringComparison.OrdinalIgnoreCase)
                                             || string.Equals(p.Name, "Id", StringComparison.OrdinalIgnoreCase)).ToList();
            if (!candidates.Any())
            {
                // fallback: first property that ends with ID
                candidates = props.Where(p => p.Name.EndsWith("ID", StringComparison.OrdinalIgnoreCase) || p.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase)).ToList();
            }

            foreach (var item in _data)
            {
                foreach (var prop in candidates)
                {
                    var val = prop.GetValue(item, null);
                    if (val != null && val.Equals(key)) return item;
                }
            }

            return null;
        }

        public Type ElementType => _query.ElementType;
        public Expression Expression => _query.Expression;
        public IQueryProvider Provider => _query.Provider;

        public ObservableCollection<T> Local => _data;

        IEnumerator IEnumerable.GetEnumerator()
        {
            return _data.GetEnumerator();
        }

        public IEnumerator<T> GetEnumerator()
        {
            return _data.GetEnumerator();
        }

        // Explicit interface implementations for IDbSet<T>
        T IDbSet<T>.Add(T entity) => Add(entity);
        T IDbSet<T>.Attach(T entity) => Attach(entity);
        T IDbSet<T>.Create() => Create();
        TDerivedEntity IDbSet<T>.Create<TDerivedEntity>() => Create<TDerivedEntity>();
        T IDbSet<T>.Find(params object[] keyValues) => Find(keyValues);
        T IDbSet<T>.Remove(T entity) => Remove(entity);
    }

    // Simple fake DbContext implementing IUsuarioDbContext for unit tests
    public class FakeDbContext : IUsuarioDbContext
    {
        public FakeDbContext()
        {
            Usuario = new TestDbSet<Usuario>();
            Rol = new TestDbSet<Rol>();
            Puesto = new TestDbSet<Puesto>();
            CodigoDobleFactor = new TestDbSet<CodigoDobleFactor>();
            Documento = new TestDbSet<Documento>();
            DocumentosAsignados = new TestDbSet<DocumentosAsignados>();
        }

        public IDbSet<Usuario> Usuario { get; set; }
        public IDbSet<Rol> Rol { get; set; }
        public IDbSet<Puesto> Puesto { get; set; }
        public IDbSet<CodigoDobleFactor> CodigoDobleFactor { get; set; }
        public IDbSet<Documento> Documento { get; set; }
        public IDbSet<DocumentosAsignados> DocumentosAsignados { get; set; }
        public IDbSet<Permiso> Permiso => throw new NotImplementedException();
        public IDbSet<RolPermiso> RolPermiso => throw new NotImplementedException();
        public IDbSet<PuestoRol> PuestoRol => throw new NotImplementedException();
        public IDbSet<EstadoDocumento> EstadoDocumento => throw new NotImplementedException();
        public IDbSet<TipoDocumento> TipoDocumento => throw new NotImplementedException();
        public IDbSet<DocumentoColaborador> DocumentoColaborador => throw new NotImplementedException();
        public IDbSet<Bitacora> Bitacora => throw new NotImplementedException();
        public IDbSet<DespachoDocumento> DespachoDocumento => throw new NotImplementedException();
        public IDbSet<DestinatarioDocumento> DestinatarioDocumento => throw new NotImplementedException();
        public IDbSet<Unidad> Unidad => throw new NotImplementedException();
        public IDbSet<UsuarioPermiso> UsuarioPermiso => throw new NotImplementedException();
        public IDbSet<PermisoDocumento> PermisoDocumento => throw new NotImplementedException();

        public int SaveChanges()
        {
            return 1;
        }

        public DbEntityEntry Entry(object entity)
        {
            return null;
        }

        public void Dispose()
        {
        }
    }
}
