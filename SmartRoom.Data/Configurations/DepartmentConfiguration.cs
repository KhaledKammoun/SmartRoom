using System.Data.Entity.ModelConfiguration;
using SmartRoom.Domain.Entities;

namespace SmartRoom.Data.Configurations
{
    public class DepartmentConfiguration : EntityTypeConfiguration<Department>
    {
        public DepartmentConfiguration()
        {
            ToTable("Departments");
            HasKey(department => department.DepartmentId);

            Property(department => department.Name)
                .IsRequired()
                .HasMaxLength(50);
        }
    }
}
