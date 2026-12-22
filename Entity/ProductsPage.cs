namespace Entity;

public class ProductsPage
{
    public List<Product> Products { get; set; } = [];

    // The number of products that match the filter in all the pages, not only in this one.
    public int TotalCount { get; set; }
}
