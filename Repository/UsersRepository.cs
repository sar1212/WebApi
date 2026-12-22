using Entity;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class UsersRepository : IUsersRepository
    {
        private readonly ShopContext _shopContext;

        public UsersRepository(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<User?> GetUserById(int id)
        {
            return await UsersWithOrders().FirstOrDefaultAsync(user => user.Id == id);
        }

        public async Task<User?> GetUser(LoginUser loginUser)
        {
            List<User> usersWithEmail = await UsersWithOrders()
                .Where(user => user.Email == loginUser.Email)
                .ToListAsync();

            // Compared in memory because the database collation ignores letter case.
            return usersWithEmail.FirstOrDefault(user => user.Password == loginUser.Password);
        }

        public async Task<bool> IsEmailTaken(string email)
        {
            return await _shopContext.Users.AnyAsync(user => user.Email == email);
        }

        public async Task<User> AddUser(User user)
        {
            await _shopContext.Users.AddAsync(user);
            await _shopContext.SaveChangesAsync();
            return user;
        }

        public async Task<User?> UpdateUser(int id, User userToUpdate)
        {
            User? existingUser = await GetUserById(id);
            if (existingUser == null)
                return null;

            userToUpdate.Id = id;
            _shopContext.Entry(existingUser).CurrentValues.SetValues(userToUpdate);
            await _shopContext.SaveChangesAsync();
            return existingUser;
        }

        private IQueryable<User> UsersWithOrders()
        {
            return _shopContext.Users
                .Include(user => user.Orders)
                .ThenInclude(order => order.OrderItems)
                .ThenInclude(orderItem => orderItem.Product);
        }
    }
}
