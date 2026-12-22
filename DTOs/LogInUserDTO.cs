using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public record LogInUserDTO([Required, EmailAddress] string Email, [Required] string Password);
}
