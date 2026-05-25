using DemoGraphQLEFMongoDB.Application.Dtos;
using DemoGraphQLEFMongoDB.Domain.Entities;
using MediatR;

namespace DemoGraphQLEFMongoDB.Application.Commands
{
    public class CrearCommand { }

    public record CrearCategoriaCommand(string Nombre, string Descripcion) : IRequest<CategoriaDto>;
    public record CrearProductoCommand(string Nombre, decimal Precio, Guid CategoriaId) : IRequest<ProductoDto>;
    public record CrearFacturaCommand(Factura Factura) : IRequest<Factura>;
}
