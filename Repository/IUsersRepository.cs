using Entity;

namespace Repository
{
    public interface IUsersRepository
    {
        Task<User> AddUser(User user);
        Task<User?> GetUser(LoginUser loginUser);
        Task<User?> GetUserById(int id);
        Task<bool> IsEmailTaken(string email);
        Task<User?> UpdateUser(int id, User userToUpdate);
    }
}
