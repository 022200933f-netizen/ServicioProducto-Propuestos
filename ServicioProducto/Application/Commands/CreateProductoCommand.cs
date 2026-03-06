using MediatR;

namespace ServicioProducto.Application.Commands;

public record CreateProductoCommand(string Name, decimal Price) : IRequest<int>;