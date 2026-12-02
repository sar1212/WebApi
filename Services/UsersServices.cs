using System.Text.Json;
using Entity;
using Repository;

namespace Services
{
    public class UsersServices : IUsersServices
    {
        //Who creates this PasswordStrength? With DI, the service receives IPasswordValidation in its constructor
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
            //Where is the log message? The assignment asks to inject ILogger in the constructor and write a log message with it when a user logs in
            return await userRepository.GetUser(loginUser);
        }
        public async Task<User> SignUp(User user)
        {
            //The assignment asks to keep the password strength parameter in appsettings and read it with IConfiguration, not to write it as a number in the code
            if (PasswordStrength.GetPasswordStrength(user.Password).Score <= 2)
            {
                // Password is too weak.
            }
            return await userRepository.AddUser(user);
        }
        public async Task<User> UpdateUser(User userToUpdate, int id)
        {
            return await userRepository.UpdateUser(userToUpdate, id);
        }
        //public async Task<int> RemoveUser(User userToRemove)
        //{
        //    return await userRepository(userToRemove.Id);
        //}
    }
}
