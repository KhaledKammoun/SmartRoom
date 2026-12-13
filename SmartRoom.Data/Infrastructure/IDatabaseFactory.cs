using System;

namespace SmartRoom.Data.Infrastructure
{
    public interface IDatabaseFactory : IDisposable
    {
        SmartRoomContext Get();
    }
}
