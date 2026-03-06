using MediatR;
using ServicioProducto.Domain.Entities;
using ServicioProducto.Infrastructure.Data;

namespace ServicioProducto.Application.Commands;

public class UpdateProductoHandler : IRequestHandler<UpdateProductoCommand, bool>
{
    private readonly AppDbContext _context;

    public UpdateProductoHandler(AppDbContext context) => _context = context;

    public async Task<bool> Handle(UpdateProductoCommand request, CancellationToken cancellationToken)
    {
        var producto = await _context.Producto.FindAsync(request.Id);
        if (producto == null) return false;

        producto.Name = request.Name;
        producto.Price = request.Price;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}