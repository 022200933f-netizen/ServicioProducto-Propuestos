namespace ServicioProducto.Domain.Entities;

public class Producto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}