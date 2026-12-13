using System.Data.Entity.ModelConfiguration;
using SmartRoom.Domain.Entities;

namespace SmartRoom.Data.Configurations
{
    public class TeacherConfiguration : EntityTypeConfiguration<Teacher>
    {
        public TeacherConfiguration()
        {
            Property(teacher => teacher.Phone)
                .IsOptional()
                .HasMaxLength(20);

            HasRequired(teacher => teacher.Department)
                .WithMany(department => department.Teachers)
                .HasForeignKey(teacher => teacher.DepartmentId)
                .WillCascadeOnDelete(false);

            HasMany(teacher => teacher.Reservations)
                .WithRequired(reservation => reservation.Teacher)
                .HasForeignKey(reservation => reservation.TeacherId)
                .WillCascadeOnDelete(false);
        }
    }
}
