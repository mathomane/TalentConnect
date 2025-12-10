using WeCare.CoreLib.Models;
using WeCareWebApis.Data;
using WeCareWebApis.Interfaces;

namespace WeCareWebApis.Services
{
    public class UserService : IUserService
    {
        private readonly WeCareDbContext _context;

        public UserService(WeCareDbContext context)
        {
            _context = context;
        }

        public List<User> GetAllUsers()
        {
            return _context.Users.ToList();
        }

        public User? GetUserById(int id)
        {
            return _context.Users.FirstOrDefault(u => u.UserId == id);
        }

        public bool UserExists(int id)
        {
            return _context.Users.Any(e => e.UserId == id);
        }

        public User CreateUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();

            return GetUserById(user.UserId) ?? user;
        }

        public void DeleteUserById(int id)
        {
            User? user = GetUserById(id);

            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
        }

        public User EditUser(User user)
        {
            User? existingUser = GetUserById(user.UserId);

            if (existingUser != null)
            {
                existingUser.Email = user.Email;
                existingUser.Role = user.Role;
                existingUser.IsVerified = user.IsVerified;
                existingUser.UpdatedAt = DateTime.UtcNow;

                _context.SaveChanges();
                return existingUser;
            }
            return user;
        }
    }
}