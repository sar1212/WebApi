using Entity;

namespace Services
{
    public interface IUsersServices
    {
        Task<User> GetUserById(int id);
        Task<User> Login(LoginUser loginUser);
        //Task<int> RemoveUser(User userToRemove);
        Task<User> SignUp(User user);
        Task<User?> UpdateUser(int id, User userToUpdate);
    }
}