using Entity;

namespace Services
{
    public interface IUsersServices
    {
        Task<User?> GetUserById(int id);
        Task<bool> IsEmailTaken(string email);
        Task<bool> IsNewEmailTaken(int userId, string newEmail);
        Task<User?> Login(LoginUser loginUser);
        Task<User> SignUp(User user);
        Task<User?> UpdateUser(int id, User userToUpdate);
    }
}
