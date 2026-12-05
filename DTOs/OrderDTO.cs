using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{

    public record OrderDTOResponse(
        int Id, int UserId,
        DateTime Date, decimal OrderSum, 
        ICollection<OrderItemDTO> OrderItems
        );

    public record OrderDTORequest(
        int UserId, DateTime Date, 
        decimal OrderSum, 
        ICollection<OrderItemDTO> OrderItems);

}
