using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace SmartRoom.Data.Infrastructure
{
    public interface IRepositoryBase<T>
        where T : class
    {
        void Add(T entity);

        void Update(T entity);

        void Delete(T entity);

        void Delete(Expression<Func<T, bool>> where);

        T GetById(int id);

        T Get(Expression<Func<T, bool>> where);

        IEnumerable<T> GetAll();

        IEnumerable<T> GetMany(Expression<Func<T, bool>> where = null);

        IQueryable<T> Query();
    }
}
