using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

public class TestDbSet<T> : IDbSet<T> where T : class
{
    readonly HashSet<T> _data;
    readonly IQueryable<T> _query;

    public TestDbSet()
    {
        _data = new HashSet<T>();
        _query = _data.AsQueryable();
    }

    public virtual T Add(T entity)
    {
        _data.Add(entity);
        return entity;
    }

    public virtual T Remove(T entity)
    {
        _data.Remove(entity);
        return entity;
    }

    public virtual T Find(params object[] keyValues)
    {
        if (typeof(T).Name == "Usuario" && keyValues.Length == 1)
        {
            var id = (int)keyValues[0];
            return _data.FirstOrDefault(e => (int)e.GetType().GetProperty("UsuarioID").GetValue(e) == id);
        }
        // Puedes agregar más casos para otras entidades si lo necesitas
        return null;
    }

    public virtual T Attach(T entity)
    {
        _data.Add(entity);
        return entity;
    }

    public virtual T Create()
    {
        return Activator.CreateInstance<T>();
    }

    public virtual TDerivedEntity Create<TDerivedEntity>() where TDerivedEntity : class, T
    {
        return Activator.CreateInstance<TDerivedEntity>();
    }

    public virtual ObservableCollection<T> Local
    {
        get { return new ObservableCollection<T>(_data); }
    }

    public Type ElementType => _query.ElementType;

    public Expression Expression => _query.Expression;

    public IQueryProvider Provider => _query.Provider;

    public IEnumerator<T> GetEnumerator()
    {
        return _data.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return _data.GetEnumerator();
    }
}
