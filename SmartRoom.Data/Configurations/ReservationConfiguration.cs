using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using SmartRoom.Domain.Entities;

namespace SmartRoom.Data.Configurations
{
    public class ReservationConfiguration : EntityTypeConfiguration<Reservation>
    {
        public ReservationConfiguration()
        {
            ToTable("Reservations");
            HasKey(reservation => reservation.ReservationId);

            Property(reservation => reservation.Date)
                .IsRequired()
                .HasColumnType("date")
                .HasColumnAnnotation(
                    IndexAnnotation.AnnotationName,
                    new IndexAnnotation(new IndexAttribute("IX_Reservations_RoomId_Date", 2)));

            Property(reservation => reservation.StartTime)
                .IsRequired()
                .HasColumnType("time");

            Property(reservation => reservation.EndTime)
                .IsRequired()
                .HasColumnType("time");

            Property(reservation => reservation.RoomId)
                .HasColumnAnnotation(
                    IndexAnnotation.AnnotationName,
                    new IndexAnnotation(new IndexAttribute("IX_Reservations_RoomId_Date", 1)));

            HasOptional(reservation => reservation.Group)
                .WithMany(studentGroup => studentGroup.Reservations)
                .HasForeignKey(reservation => reservation.GroupId)
                .WillCascadeOnDelete(false);
        }
    }
}
