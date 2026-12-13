using System.Data.Entity.ModelConfiguration;
using SmartRoom.Domain.Entities;

namespace SmartRoom.Data.Configurations
{
    public class StudentGroupConfiguration : EntityTypeConfiguration<StudentGroup>
    {
        public StudentGroupConfiguration()
        {
            ToTable("StudentGroups");
            HasKey(studentGroup => studentGroup.GroupId);

            Property(studentGroup => studentGroup.Name)
                .IsRequired()
                .HasMaxLength(50);
        }
    }
}
