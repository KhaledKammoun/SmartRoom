using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using SmartRoom.Domain.Entities;

namespace SmartRoom.Data.Configurations
{
    public class UserConfiguration : EntityTypeConfiguration<User>
    {
        public UserConfiguration()
        {
            ToTable("Users");
            HasKey(user => user.UserId);

            Property(user => user.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            Property(user => user.LastName)
                .IsRequired()
                .HasMaxLength(50);

            Property(user => user.Email)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnAnnotation(
                    IndexAnnotation.AnnotationName,
                    new IndexAnnotation(new IndexAttribute("IX_Users_Email") { IsUnique = true }));

            Property(user => user.Password)
                .IsRequired()
                .HasMaxLength(64);

            Map<Teacher>(mapping => mapping.Requires("UserType").HasValue("Teacher"));
            Map<Administrator>(mapping => mapping.Requires("UserType").HasValue("Administrator"));
        }
    }
}
