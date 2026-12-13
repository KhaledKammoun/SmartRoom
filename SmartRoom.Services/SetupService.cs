using System.Data.Entity;
using System.Linq;
using SmartRoom.Data;
using SmartRoom.Data.Infrastructure;
using SmartRoom.Domain.Entities;

namespace SmartRoom.Services
{
    public static class SetupService
    {
        public static DatabaseInitializationResult InitializeDatabase()
        {
            using (SmartRoomContext context = new SmartRoomContext())
            {
                context.Database.Initialize(false);
            }

            IUnitOfWork unitOfWork = ServiceContext.Shared;
            return new DatabaseInitializationResult
            {
                RoomCount = unitOfWork.GetRepository<Room>().Query().Count(),
                TeacherCount = unitOfWork.GetRepository<Teacher>().Query().Count(),
                ReservationCount = unitOfWork.GetRepository<Reservation>().Query().Count()
            };
        }
    }
}
