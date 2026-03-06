using MediatR;

namespace ServicioProducto.Application.Commands;

public record UpdateProductoCommand(int Id, string Name, decimal Price) : IRequest<bool>;