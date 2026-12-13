using System.Data.Entity.ModelConfiguration;
using SmartRoom.Domain.Entities;

namespace SmartRoom.Data.Configurations
{
    public class AdministratorConfiguration : EntityTypeConfiguration<Administrator>
    {
        public AdministratorConfiguration()
        {
            Property(administrator => administrator.Matricule)
                .IsOptional()
                .HasMaxLength(20);
        }
    }
}
