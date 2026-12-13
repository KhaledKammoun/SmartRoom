using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using SmartRoom.Data.Configurations;
using SmartRoom.Data.Conventions;
using SmartRoom.Domain.Entities;

namespace SmartRoom.Data
{
    public class SmartRoomContext : DbContext
    {
        static SmartRoomContext()
        {
            Database.SetInitializer(new SmartRoomInitializer());
        }

        public SmartRoomContext()
            : base("name=SmartRoomContext")
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Room> Rooms { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<Equipment> Equipments { get; set; }

        public DbSet<StudentGroup> StudentGroups { get; set; }

        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
            modelBuilder.Conventions.Add(new DateTime2Convention());

            modelBuilder.Configurations.Add(new UserConfiguration());
            modelBuilder.Configurations.Add(new TeacherConfiguration());
            modelBuilder.Configurations.Add(new AdministratorConfiguration());
            modelBuilder.Configurations.Add(new RoomConfiguration());
            modelBuilder.Configurations.Add(new LectureRoomConfiguration());
            modelBuilder.Configurations.Add(new LaboratoryConfiguration());
            modelBuilder.Configurations.Add(new DepartmentConfiguration());
            modelBuilder.Configurations.Add(new EquipmentConfiguration());
            modelBuilder.Configurations.Add(new StudentGroupConfiguration());
            modelBuilder.Configurations.Add(new ReservationConfiguration());

            base.OnModelCreating(modelBuilder);
        }
    }
}
