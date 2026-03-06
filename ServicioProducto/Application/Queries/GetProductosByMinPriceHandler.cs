using MediatR;
using Microsoft.EntityFrameworkCore;
using ServicioProducto.Domain.Entities;
using ServicioProducto.Infrastructure.Data;

namespace ServicioProducto.Application.Queries;

public class GetProductosByMinPriceHandler : IRequestHandler<GetProductosByMinPriceQuery, List<Producto>>
{
    private readonly AppDbContext _context;
    public GetProductosByMinPriceHandler(AppDbContext context) => _context = context;

    public async Task<List<Producto>> Handle(GetProductosByMinPriceQuery request, CancellationToken ct)
    {
        return await _context.Producto
            .AsNoTracking()
            .Where(p => p.Price >= request.PrecioMinimo)
            .ToListAsync(ct);
    }
}