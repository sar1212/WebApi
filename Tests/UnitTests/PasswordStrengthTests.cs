using Microsoft.Extensions.Configuration;
using Services;

namespace Tests.UnitTests
{
    public class PasswordStrengthTests
    {
        private const string WeakPassword = "1234";
        private const int WeakestScore = 0;
        private const int StrongestScore = 4;

        private static PasswordStrength CreateService(string? minimumStrength = "3")
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["PasswordPolicy:MinimumStrength"] = minimumStrength
                })
                .Build();
            return new PasswordStrength(configuration);
        }

        [Theory]
        [InlineData(WeakPassword, WeakestScore)]
        [InlineData("password", WeakestScore)]
        [InlineData("", WeakestScore)]
        [InlineData(TestData.StrongPassword, StrongestScore)]
        public void GetPasswordStrength_ReturnsTheScore(string password, int expectedScore)
        {
            Assert.Equal(expectedScore, CreateService().GetPasswordStrength(password));
        }

        [Theory]
        [InlineData(WeakPassword, false)]
        [InlineData(TestData.StrongPassword, true)]
        public void IsStrongEnough_ComparesThePasswordToTheMinimum(string password, bool expected)
        {
            Assert.Equal(expected, CreateService().IsStrongEnough(password));
        }

        [Fact]
        public void IsStrongEnough_ScoreEqualToTheMinimum_ReturnsTrue()
        {
            PasswordStrength service = CreateService(minimumStrength: StrongestScore.ToString());

            Assert.True(service.IsStrongEnough(TestData.StrongPassword));
        }

        [Fact]
        public void IsStrongEnough_UsesTheMinimumFromTheConfiguration()
        {
            PasswordStrength service = CreateService(minimumStrength: WeakestScore.ToString());

            Assert.True(service.IsStrongEnough(WeakPassword));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("strong")]
        public void Constructor_MissingOrInvalidMinimum_ThrowsAndNamesTheSetting(string? minimumStrength)
        {
            InvalidOperationException exception =
                Assert.Throws<InvalidOperationException>(() => CreateService(minimumStrength));

            Assert.Contains("PasswordPolicy:MinimumStrength", exception.Message);
        }
    }
}
