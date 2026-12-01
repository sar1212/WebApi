using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DTOs
{

    public record UserDTORequest(
        [EmailAddress] string Email,
        [Required] string Password,
        [Required] string FirstName, 
        [Required] string LastName
        );

    public record UserDTOResponse(
        int Id,
        [EmailAddress] string Email,
        [Required] string FirstName,
        [Required] string LastName,
        ICollection<OrderDTOResponse> Orders
    );

}

