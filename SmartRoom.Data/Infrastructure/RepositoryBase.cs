using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace SmartRoom.Data.Infrastructure
{
    public class RepositoryBase<T> : IRepositoryBase<T>
        where T : class
    {
        private readonly SmartRoomContext _context;
        private readonly DbSet<T> _dbSet;

        public RepositoryBase(SmartRoomContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException("context");
            }

            _context = context;
            _dbSet = _context.Set<T>();
        }

        public void Add(T entity)
        {
            _dbSet.Add(entity);
        }

        public void Update(T entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public void Delete(Expression<Func<T, bool>> where)
        {
            List<T> entities = GetMany(where).ToList();
            foreach (T entity in entities)
            {
                _dbSet.Remove(entity);
            }
        }

        public T GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public T Get(Expression<Func<T, bool>> where)
        {
            return _dbSet.FirstOrDefault(where);
        }

        public IEnumerable<T> GetAll()
        {
            return _dbSet.ToList();
        }

        public IEnumerable<T> GetMany(Expression<Func<T, bool>> where = null)
        {
            IQueryable<T> query = _dbSet;
            if (where != null)
            {
                query = query.Where(where);
            }

            return query.ToList();
        }

        public IQueryable<T> Query()
        {
            return _dbSet;
        }
    }
}
