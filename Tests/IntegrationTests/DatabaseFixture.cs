using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace Tests.IntegrationTests
{
    // Creates a new SQL Server database for one test class and deletes it when the class finishes.
    // The name is unique, so test classes that run in parallel and the real Shop database are never touched.
    public class DatabaseFixture : IDisposable
    {
        private const string Server = @"(localdb)\MSSQLLocalDB";
        private const string DatabaseNamePrefix = "Shop_Test_";

        public DatabaseFixture()
        {
            ConnectionString = new SqlConnectionStringBuilder
            {
                DataSource = Server,
                InitialCatalog = $"{DatabaseNamePrefix}{Guid.NewGuid():N}",
                IntegratedSecurity = true,
                TrustServerCertificate = true
            }.ConnectionString;

            using ShopContext context = CreateContext();
            context.Database.EnsureCreated();
        }

        public string ConnectionString { get; }

        public ShopContext CreateContext()
        {
            DbContextOptions<ShopContext> options = new DbContextOptionsBuilder<ShopContext>()
                .UseSqlServer(ConnectionString)
                .Options;
            return new ShopContext(options);
        }

        public void Dispose()
        {
            using ShopContext context = CreateContext();
            context.Database.EnsureDeleted();
        }
    }
}
