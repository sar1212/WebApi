using Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Repository;

namespace Tests.IntegrationTests
{
    // RatingDL writes with its own SqlConnection, so only a real database can test it.
    [Trait("Category", "Integration")]
    public class RatingDLIntegrationTests : IntegrationTestBase
    {
        private const int PathColumnLength = 50;
        private static readonly DateTime RecordDate = new(2026, 12, 21, 10, 30, 0);

        private readonly RatingDL _ratingDL;

        public RatingDLIntegrationTests(DatabaseFixture database) : base(database)
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:Shop"] = ConnectionString })
                .Build();
            _ratingDL = new RatingDL(configuration);
        }

        private static Rating CreateRating(string path = "/api/products", string? referer = "https://localhost/Home.html")
        {
            return new Rating
            {
                Host = "localhost:7027",
                Method = "GET",
                Path = path,
                Referer = referer,
                UserAgent = "Mozilla/5.0",
                RecordDate = RecordDate
            };
        }

        [Fact]
        public async Task SaveRating_ValidRating_SavesAllTheValues()
        {
            // Act
            int rowsAffected = await _ratingDL.SaveRating(CreateRating());

            // Assert
            Rating savedRating = await Read(context => context.Ratings.SingleAsync());
            Assert.Equal(1, rowsAffected);
            Assert.Equal("localhost:7027", savedRating.Host);
            // METHOD is a fixed-length nchar(10) column, so SQL Server pads it with spaces.
            Assert.Equal("GET", savedRating.Method?.TrimEnd());
            Assert.Equal("/api/products", savedRating.Path);
            Assert.Equal("https://localhost/Home.html", savedRating.Referer);
            Assert.Equal("Mozilla/5.0", savedRating.UserAgent);
            Assert.Equal(RecordDate, savedRating.RecordDate);
        }

        [Fact]
        public async Task SaveRating_MissingReferer_SavesNull()
        {
            // Act
            await _ratingDL.SaveRating(CreateRating(referer: null));

            // Assert
            Rating savedRating = await Read(context => context.Ratings.SingleAsync());
            Assert.Null(savedRating.Referer);
        }

        [Fact]
        public async Task SaveRating_PathLongerThanTheColumn_SavesTheBeginningInsteadOfFailing()
        {
            // Arrange
            string longPath = "/api/" + new string('p', PathColumnLength);

            // Act
            await _ratingDL.SaveRating(CreateRating(longPath));

            // Assert
            Rating savedRating = await Read(context => context.Ratings.SingleAsync());
            Assert.Equal(longPath[..PathColumnLength], savedRating.Path);
        }
    }
}
