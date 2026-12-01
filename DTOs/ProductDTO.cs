using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record ProductDTOResponse(
        int Id, string ProductName,
        string CategoryName, decimal Price,
        string Description, string ImageName);
}
