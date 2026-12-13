using System.Data.Entity.ModelConfiguration;
using SmartRoom.Domain.Entities;

namespace SmartRoom.Data.Configurations
{
    public class LaboratoryConfiguration : EntityTypeConfiguration<Laboratory>
    {
        public LaboratoryConfiguration()
        {
            Property(laboratory => laboratory.NbComputers).IsRequired();

            Property(laboratory => laboratory.Specialty)
                .IsOptional()
                .HasMaxLength(50);
        }
    }
}
