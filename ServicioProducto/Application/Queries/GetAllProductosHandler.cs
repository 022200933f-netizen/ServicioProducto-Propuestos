using MediatR;
using Microsoft.EntityFrameworkCore;
using ServicioProducto.Domain.Entities;
using ServicioProducto.Infrastructure.Data;

namespace ServicioProducto.Application.Queries;

public class GetAllProductosHandler : IRequestHandler<GetAllProductosQuery, List<Producto>>
{
    private readonly AppDbContext _context;

    public GetAllProductosHandler(AppDbContext context) => _context = context;

    public async Task<List<Producto>> Handle(GetAllProductosQuery request, CancellationToken cancellationToken)
    {
        return await _context.Producto
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}