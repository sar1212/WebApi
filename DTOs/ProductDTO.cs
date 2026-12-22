namespace DTOs
{
    public record ProductDTOResponse(
        int Id,
        string ProductName,
        string CategoryName,
        decimal Price,
        string Description,
        string ImageName);

    public record ProductsPageDTO(
        IEnumerable<ProductDTOResponse> Products,
        int TotalCount);
}
