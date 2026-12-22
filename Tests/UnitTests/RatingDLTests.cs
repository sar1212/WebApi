using Microsoft.Extensions.Configuration;
using Repository;

namespace Tests.UnitTests
{
    // SaveRating opens a SQL Server connection by itself, so it can't be tested without a real database.
    public class RatingDLTests
    {
        [Fact]
        public void Constructor_MissingConnectionString_ThrowsAndNamesIt()
        {
            IConfiguration emptyConfiguration = new ConfigurationBuilder().Build();

            InvalidOperationException exception =
                Assert.Throws<InvalidOperationException>(() => new RatingDL(emptyConfiguration));

            Assert.Contains("'Shop'", exception.Message);
        }
    }
}
