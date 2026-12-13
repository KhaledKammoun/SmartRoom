using System.Data.Entity.ModelConfiguration;
using SmartRoom.Domain.Entities;

namespace SmartRoom.Data.Configurations
{
    public class LectureRoomConfiguration : EntityTypeConfiguration<LectureRoom>
    {
        public LectureRoomConfiguration()
        {
            Property(room => room.IsAmphitheatre).IsRequired();
        }
    }
}
