using Microsoft.Extensions.Configuration;

namespace Services
{
    public class PasswordStrength : IPasswordValidation
    {
        private const string MinimumStrengthKey = "PasswordPolicy:MinimumStrength";

        private const int WeakestScore = 0;

        private readonly int _minimumStrength;

        public PasswordStrength(IConfiguration configuration)
        {
            string? minimumStrength = configuration[MinimumStrengthKey];
            if (!int.TryParse(minimumStrength, out _minimumStrength))
                throw new InvalidOperationException($"'{MinimumStrengthKey}' is missing from appsettings or is not a number.");
        }

        public int GetPasswordStrength(string password)
        {
            // The Zxcvbn library throws an exception for an empty password.
            if (string.IsNullOrEmpty(password))
                return WeakestScore;

            return Zxcvbn.Core.EvaluatePassword(password).Score;
        }

        public bool IsStrongEnough(string password)
        {
            return GetPasswordStrength(password) >= _minimumStrength;
        }
    }
}
