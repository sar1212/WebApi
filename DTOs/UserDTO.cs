using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public record UserDTORequest(
        [Required, EmailAddress, MaxLength(DTOLimits.MaxTextLength)] string Email,
        [Required, MaxLength(DTOLimits.MaxTextLength)] string Password,
        [Required, MaxLength(DTOLimits.MaxTextLength)] string FirstName,
        [Required, MaxLength(DTOLimits.MaxTextLength)] string LastName);

    public record UserDTOResponse(
        int Id,
        string Email,
        string FirstName,
        string LastName,
        ICollection<OrderDTOResponse> Orders);
}
