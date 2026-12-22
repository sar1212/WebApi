using Microsoft.EntityFrameworkCore;
using Repository;

namespace Tests.IntegrationTests
{
    public abstract class IntegrationTestBase : IClassFixture<DatabaseFixture>, IAsyncLifetime
    {
        private readonly DatabaseFixture _database;

        protected IntegrationTestBase(DatabaseFixture database)
        {
            _database = database;
            Context = database.CreateContext();
        }

        // Only for the repository under test. Rows are added and checked through other contexts,
        // so entities that this context already tracks can't hide a missing Include or a missing save.
        protected ShopContext Context { get; }

        protected string ConnectionString => _database.ConnectionString;

        // The tests of a class share one database, so each test starts from empty tables.
        // Children are deleted before their parents because of the foreign keys.
        public async Task InitializeAsync()
        {
            await using ShopContext context = _database.CreateContext();
            await context.Ratings.ExecuteDeleteAsync();
            await context.OrderItems.ExecuteDeleteAsync();
            await context.Orders.ExecuteDeleteAsync();
            await context.Products.ExecuteDeleteAsync();
            await context.Categories.ExecuteDeleteAsync();
            await context.Users.ExecuteDeleteAsync();
        }

        public async Task DisposeAsync()
        {
            await Context.DisposeAsync();
        }

        protected async Task Save(params object[] entities)
        {
            await using ShopContext context = _database.CreateContext();
            context.AddRange(entities);
            await context.SaveChangesAsync();
        }

        protected async Task<T> Read<T>(Func<ShopContext, Task<T>> query)
        {
            await using ShopContext context = _database.CreateContext();
            return await query(context);
        }
    }
}
