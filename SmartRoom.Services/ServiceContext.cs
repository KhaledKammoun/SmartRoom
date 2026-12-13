using System;
using SmartRoom.Data.Infrastructure;

namespace SmartRoom.Services
{
    public static class ServiceContext
    {
        private static readonly Lazy<IUnitOfWork> SharedUnitOfWork =
            new Lazy<IUnitOfWork>(() => new UnitOfWork(new DatabaseFactory()));

        public static IUnitOfWork Shared
        {
            get { return SharedUnitOfWork.Value; }
        }
    }
}
