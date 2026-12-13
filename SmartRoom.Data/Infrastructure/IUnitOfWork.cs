using System;
using System.Data;
using System.Data.Entity;

namespace SmartRoom.Data.Infrastructure
{
    public interface IUnitOfWork : IDisposable
    {
        IRepositoryBase<T> GetRepository<T>()
            where T : class;

        int Commit();

        DbContextTransaction BeginTransaction(IsolationLevel isolationLevel);

        void RollbackChanges();
    }
}
