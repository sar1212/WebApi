using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public record OrderItemDTOResponse(int Id, int ProductId, string ProductName, int Quantity);

    public record OrderItemDTORequest(int ProductId, [Range(1, int.MaxValue)] int Quantity);
}
