using MediatR;
using ServicioProducto.Domain.Entities;
using ServicioProducto.Infrastructure.Data;

namespace ServicioProducto.Application.Commands;

public class DeleteProductoHandler : IRequestHandler<DeleteProductoCommand, bool>
{
    private readonly AppDbContext _context;

    public DeleteProductoHandler(AppDbContext context) => _context = context;

    public async Task<bool> Handle(DeleteProductoCommand request, CancellationToken cancellationToken)
    {
        var producto = await _context.Producto.FindAsync(request.Id);
        if (producto == null) return false;

        _context.Producto.Remove(producto);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}