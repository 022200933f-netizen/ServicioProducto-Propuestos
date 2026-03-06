using MediatR;
using ServicioProducto.Domain.Entities;
using ServicioProducto.Infrastructure.Data;

namespace ServicioProducto.Application.Commands;

public class CreateProductoHandler : IRequestHandler<CreateProductoCommand, int>
{
    private readonly AppDbContext _context;

    public CreateProductoHandler(AppDbContext context) => _context = context;

    public async Task<int> Handle(CreateProductoCommand request, CancellationToken cancellationToken)
    {
        var producto = new Producto
        {
            Name = request.Name,
            Price = request.Price
        };

        _context.Producto.Add(producto);
        await _context.SaveChangesAsync(cancellationToken);
        return producto.Id;
    }
}