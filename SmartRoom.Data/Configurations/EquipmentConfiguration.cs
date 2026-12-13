using System.Data.Entity.ModelConfiguration;
using SmartRoom.Domain.Entities;

namespace SmartRoom.Data.Configurations
{
    public class EquipmentConfiguration : EntityTypeConfiguration<Equipment>
    {
        public EquipmentConfiguration()
        {
            ToTable("Equipments");
            HasKey(equipment => equipment.EquipmentId);

            Property(equipment => equipment.Name)
                .IsRequired()
                .HasMaxLength(50);
        }
    }
}
