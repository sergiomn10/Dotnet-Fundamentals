using CsBases.Fundamentals;

public class ProductRepository
{
    public async Task<Product> GetProduct(int id)
    {
        // obtener de una base de datos, una llamada a un API externa o podria ser de un archivo
        WriteLine("Buscando producto...");
        await Task.Delay(2000);
        return new Product("Producto simulado", 500);
    }
}