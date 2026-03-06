using MediatR;
using ServicioProducto.Domain.Entities;

namespace ServicioProducto.Application.Queries;

public record GetProductosByMinPriceQuery(decimal PrecioMinimo) : IRequest<List<Producto>>;