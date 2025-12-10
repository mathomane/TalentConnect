using WeCare.CoreLib.Models;

namespace WeCareWebApis.Interfaces
{
    public interface IUserService
    {
        List<User> GetAllUsers();
        User? GetUserById(int id);
        bool UserExists(int id);
        User CreateUser(User user);
        void DeleteUserById(int id);
        User EditUser(User user);
    }
}