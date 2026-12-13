using SmartRoom.Domain.Entities;

namespace SmartRoom.Services
{
    public static class Session
    {
        public static User CurrentUser { get; internal set; }

        public static bool IsAdmin
        {
            get { return CurrentUser is Administrator; }
        }

        public static bool IsTeacher
        {
            get { return CurrentUser is Teacher; }
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
