using Entity;
using Repository;

namespace Services
{
    public class UsersServices : IUsersServices
    {
        private readonly IUsersRepository _usersRepository;

        public UsersServices(IUsersRepository usersRepository)
        {
            _usersRepository = usersRepository;
        }

        public async Task<User?> GetUserById(int id)
        {
            return await _usersRepository.GetUserById(id);
        }

        public async Task<bool> IsEmailTaken(string email)
        {
            return await _usersRepository.IsEmailTaken(email);
        }

        public async Task<bool> IsNewEmailTaken(int userId, string newEmail)
        {
            User? user = await _usersRepository.GetUserById(userId);

            // A user who keeps the same email can always update, even if older rows share that email.
            if (user == null || string.Equals(user.Email, newEmail, StringComparison.OrdinalIgnoreCase))
                return false;

            return await _usersRepository.IsEmailTaken(newEmail);
        }

        public async Task<User?> Login(LoginUser loginUser)
        {
            return await _usersRepository.GetUser(loginUser);
        }

        public async Task<User> SignUp(User user)
        {
            return await _usersRepository.AddUser(user);
        }

        public async Task<User?> UpdateUser(int id, User userToUpdate)
        {
            return await _usersRepository.UpdateUser(id, userToUpdate);
        }
    }
}
