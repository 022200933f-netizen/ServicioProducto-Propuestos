using MediatR;
using ServicioProducto.Domain.Entities;

namespace ServicioProducto.Application.Queries;

public record GetProductosByNameQuery(string Nombre) : IRequest<List<Producto>>;