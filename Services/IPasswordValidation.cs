using Zxcvbn;

namespace Services
{
    public interface IPasswordValidation
    {
        int GetPasswordStrength(string password);
    }
}