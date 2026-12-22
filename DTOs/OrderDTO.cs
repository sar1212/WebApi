using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public record OrderDTOResponse(
        int Id,
        int UserId,
        DateTime Date,
        decimal OrderSum,
        ICollection<OrderItemDTOResponse> OrderItems);

    // Date is nullable so that a missing date is rejected instead of being saved as 0001-01-01.
    public record OrderDTORequest(
        int UserId,
        [Required] DateTime? Date,
        [Required, MinLength(1)] ICollection<OrderItemDTORequest> OrderItems);
}
