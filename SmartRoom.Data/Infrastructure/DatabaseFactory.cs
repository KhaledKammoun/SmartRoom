namespace SmartRoom.Data.Infrastructure
{
    public class DatabaseFactory : Disposable, IDatabaseFactory
    {
        private SmartRoomContext _context;

        public SmartRoomContext Get()
        {
            ThrowIfDisposed();

            if (_context == null)
            {
                _context = new SmartRoomContext();
            }

            return _context;
        }

        protected override void DisposeCore()
        {
            if (_context != null)
            {
                _context.Dispose();
                _context = null;
            }

            base.DisposeCore();
        }
    }
}
