namespace Services
{
    public interface IPasswordValidation
    {
        int GetPasswordStrength(string password);

        bool IsStrongEnough(string password);
    }
}
