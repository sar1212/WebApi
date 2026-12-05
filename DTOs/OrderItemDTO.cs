using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record OrderItemDTO(
         int Id, int ProductId, string ProductName,
         //double Price, string ImageName, string Description,
         int Quantity
         );

}