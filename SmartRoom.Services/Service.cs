using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using SmartRoom.Data.Infrastructure;

namespace SmartRoom.Services
{
    public class Service<T> : IService<T>
        where T : class
    {
        protected readonly IUnitOfWork UnitOfWork;
        protected readonly IRepositoryBase<T> Repository;

        public Service()
            : this(ServiceContext.Shared)
        {
        }

        public Service(IUnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException("unitOfWork");
            }

            UnitOfWork = unitOfWork;
            Repository = UnitOfWork.GetRepository<T>();
        }

        public virtual void Add(T entity)
        {
            Repository.Add(entity);
        }

        public virtual void Update(T entity)
        {
            Repository.Update(entity);
        }

        public virtual void Delete(int id)
        {
            T entity = Repository.GetById(id);
            if (entity == null)
            {
                throw new BusinessException("L'élément à supprimer est introuvable.");
            }

            Repository.Delete(entity);
        }

        public virtual T GetById(int id)
        {
            return Repository.GetById(id);
        }

        public virtual IEnumerable<T> GetAll()
        {
            return Repository.GetAll();
        }

        public virtual IEnumerable<T> GetMany(Expression<Func<T, bool>> filter = null)
        {
            return Repository.GetMany(filter);
        }

        public virtual void Commit()
        {
            try
            {
                UnitOfWork.Commit();
            }
            catch (Exception commitException)
            {
                try
                {
                    UnitOfWork.RollbackChanges();
                }
                catch (Exception rollbackException)
                {
                    throw new AggregateException(
                        "La validation a échoué et les modifications en mémoire n'ont pas pu être annulées.",
                        commitException,
                        rollbackException);
                }

                throw;
            }
        }
    }
}
