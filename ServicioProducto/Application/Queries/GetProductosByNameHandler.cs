using MediatR;
using Microsoft.EntityFrameworkCore;
using ServicioProducto.Domain.Entities;
using ServicioProducto.Infrastructure.Data;

namespace ServicioProducto.Application.Queries;

public class GetProductosByNameHandler : IRequestHandler<GetProductosByNameQuery, List<Producto>>
{
    private readonly AppDbContext _context;
    public GetProductosByNameHandler(AppDbContext context) => _context = context;

    public async Task<List<Producto>> Handle(GetProductosByNameQuery request, CancellationToken ct)
    {
        return await _context.Producto
            .AsNoTracking()
            .Where(p => p.Name.Contains(request.Nombre))
            .ToListAsync(ct);
    }
}