using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace SmartRoom.Services
{
    public interface IService<T>
        where T : class
    {
        void Add(T entity);

        void Update(T entity);

        void Delete(int id);

        T GetById(int id);

        IEnumerable<T> GetAll();

        IEnumerable<T> GetMany(Expression<Func<T, bool>> filter = null);

        void Commit();
    }
}
