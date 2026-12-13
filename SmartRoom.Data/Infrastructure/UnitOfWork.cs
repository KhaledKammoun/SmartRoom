using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Linq;

namespace SmartRoom.Data.Infrastructure
{
    public class UnitOfWork : Disposable, IUnitOfWork
    {
        private readonly IDatabaseFactory _databaseFactory;
        private readonly SmartRoomContext _context;
        private readonly Dictionary<Type, object> _repositories;

        public UnitOfWork(IDatabaseFactory databaseFactory)
        {
            if (databaseFactory == null)
            {
                throw new ArgumentNullException("databaseFactory");
            }

            _databaseFactory = databaseFactory;
            _context = _databaseFactory.Get();
            _repositories = new Dictionary<Type, object>();
        }

        public IRepositoryBase<T> GetRepository<T>()
            where T : class
        {
            ThrowIfDisposed();

            Type entityType = typeof(T);
            object repository;
            if (!_repositories.TryGetValue(entityType, out repository))
            {
                repository = new RepositoryBase<T>(_context);
                _repositories.Add(entityType, repository);
            }

            return (IRepositoryBase<T>)repository;
        }

        public int Commit()
        {
            ThrowIfDisposed();

            try
            {
                return _context.SaveChanges();
            }
            catch (DbEntityValidationException exception)
            {
                string validationMessages = string.Join(
                    Environment.NewLine,
                    exception.EntityValidationErrors
                        .SelectMany(entityErrors => entityErrors.ValidationErrors)
                        .Select(validationError => validationError.ErrorMessage));

                throw new InvalidOperationException(
                    "La validation des données a échoué :" + Environment.NewLine + validationMessages,
                    exception);
            }
        }

        public DbContextTransaction BeginTransaction(IsolationLevel isolationLevel)
        {
            ThrowIfDisposed();
            return _context.Database.BeginTransaction(isolationLevel);
        }

        public void RollbackChanges()
        {
            ThrowIfDisposed();

            foreach (DbEntityEntry entry in _context.ChangeTracker.Entries().ToList())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.State = EntityState.Detached;
                }
                else if (entry.State == EntityState.Modified || entry.State == EntityState.Deleted)
                {
                    entry.Reload();
                }
            }
        }

        protected override void DisposeCore()
        {
            _databaseFactory.Dispose();
            base.DisposeCore();
        }
    }
}
