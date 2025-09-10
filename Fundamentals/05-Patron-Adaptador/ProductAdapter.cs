using CsBases.Fundamentals;

public class ProductAdapter
{
    public static ProductDto ToDto(Product product)
    {
        return new ProductDto
        {
            Name = product.Name ?? "SIn nombre",
            Price = product.Price,
            Code = $"P-{product.Id}-{product.Uniquecode.ToString()[..8]}"
        };
    }
}