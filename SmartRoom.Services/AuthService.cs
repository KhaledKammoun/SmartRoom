using System.Linq;
using SmartRoom.Data.Infrastructure;
using SmartRoom.Domain.Entities;
using SmartRoom.Domain.Security;

namespace SmartRoom.Services
{
    public class AuthService : Service<User>
    {
        public AuthService()
        {
        }

        public AuthService(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        public User Login(string email, string password)
        {
            Session.Logout();

            string normalizedEmail = email == null
                ? string.Empty
                : email.Trim().ToLowerInvariant();

            User user = Repository.Query()
                .FirstOrDefault(candidate => candidate.Email.ToLower() == normalizedEmail);

            if (user == null || !PasswordHasher.Verify(password, user.Password))
            {
                throw new BusinessException("Email ou mot de passe incorrect");
            }

            Session.CurrentUser = user;
            return user;
        }
    }
}
