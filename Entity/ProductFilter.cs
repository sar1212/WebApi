namespace Entity;

public class ProductFilter
{
    public int Position { get; set; }

    public int Skip { get; set; }

    public double? MinPrice { get; set; }

    public double? MaxPrice { get; set; }

    public string? Desc { get; set; }

    public int[] CategoryIds { get; set; } = [];
}
