using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using SmartRoom.Domain.Entities;

namespace SmartRoom.Data.Configurations
{
    public class RoomConfiguration : EntityTypeConfiguration<Room>
    {
        public RoomConfiguration()
        {
            ToTable("Rooms");
            HasKey(room => room.RoomId);

            Property(room => room.Name)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnAnnotation(
                    IndexAnnotation.AnnotationName,
                    new IndexAnnotation(new IndexAttribute("IX_Rooms_Name") { IsUnique = true }));

            Property(room => room.Building)
                .IsOptional()
                .HasMaxLength(30);

            Map<LectureRoom>(mapping => mapping.Requires("RoomType").HasValue("LectureRoom"));
            Map<Laboratory>(mapping => mapping.Requires("RoomType").HasValue("Laboratory"));

            HasMany(room => room.Equipments)
                .WithMany(equipment => equipment.Rooms)
                .Map(mapping =>
                {
                    mapping.ToTable("RoomEquipments");
                    mapping.MapLeftKey("RoomId");
                    mapping.MapRightKey("EquipmentId");
                });

            HasMany(room => room.Reservations)
                .WithRequired(reservation => reservation.Room)
                .HasForeignKey(reservation => reservation.RoomId)
                .WillCascadeOnDelete(false);
        }
    }
}
