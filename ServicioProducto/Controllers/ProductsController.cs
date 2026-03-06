using MediatR;
using Microsoft.AspNetCore.Mvc;
using ServicioProducto.Application.Commands;
using ServicioProducto.Application.Queries;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductoCommand command)
    {
        var id = await _mediator.Send(command);
        return Ok(id);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _mediator.Send(new GetAllProductosQuery());
        return Ok(products);
    }

    // ENDPOINT PARA ACTUALIZAR PRODUCTO (UPDATE COMMAND)
    [HttpPut]
    public async Task<IActionResult> Update(UpdateProductoCommand command)
    {
        var result = await _mediator.Send(command);
        return result
            ? Ok("✅ Producto actualizado correctamente")
            : NotFound("❌ Producto no encontrado");
    }

    // ENDPOINT PARA ELIMINAR PRODUCTO (DELETE COMMAND)
    // En ProductsController.cs
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteProductoCommand(id));
        return result ? Ok("Producto eliminado") : NotFound("No encontrado");
    }

    // NUEVO: BUSCAR POR NOMBRE (QUERY)
    [HttpGet("buscar/{nombre}")]
    public async Task<IActionResult> GetByName(string nombre)
    {
        var products = await _mediator.Send(new GetProductosByNameQuery(nombre));
        return Ok(products);
    }

    // NUEVO: FILTRAR POR PRECIO MÍNIMO (QUERY)
    [HttpGet("precio-minimo/{precio}")]
    public async Task<IActionResult> GetByMinPrice(decimal precio)
    {
        var products = await _mediator.Send(new GetProductosByMinPriceQuery(precio));
        return Ok(products);
    }
}