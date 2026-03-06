using MediatR;
using ServicioProducto.Domain.Entities;

namespace ServicioProducto.Application.Queries;

public record GetAllProductosQuery() : IRequest<List<Producto>>;