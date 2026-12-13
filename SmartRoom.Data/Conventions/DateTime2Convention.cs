using System;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace SmartRoom.Data.Conventions
{
    public class DateTime2Convention : Convention
    {
        public DateTime2Convention()
        {
            Properties<DateTime>().Configure(property => property.HasColumnType("datetime2"));
        }
    }
}
