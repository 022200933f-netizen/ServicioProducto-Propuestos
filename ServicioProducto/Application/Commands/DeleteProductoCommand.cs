using MediatR;

namespace ServicioProducto.Application.Commands;

public record DeleteProductoCommand(int Id) : IRequest<bool>;