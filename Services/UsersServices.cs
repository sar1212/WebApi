using System.Text.Json;
using Entity;
using Repository;

namespace Services
{
    public class UsersServices : IUsersServices
    {
        IPasswordValidation PasswordStrength = new PasswordStrength();
        private readonly IUsersRepository userRepository;
        public UsersServices(IUsersRepository userRepository1)
        {
            userRepository = userRepository1;
        }
        public async Task<User> GetUserById(int id)
        {
            return await userRepository.GetUserById(id);
        }
        public async Task<User> Login(LoginUser loginUser)
        {
            return await userRepository.GetUser(loginUser);
        }
        public async Task<User> SignUp(User user)
        {
            return await userRepository.AddUser(user);
        }
        public async Task<User?> UpdateUser(int id, User userToUpdate)
        {
            return await userRepository.UpdateUser(id, userToUpdate);
        }
    }
}
