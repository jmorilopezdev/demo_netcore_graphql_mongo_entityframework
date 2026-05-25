using DemoGraphQLEFMongoDB.Application.Dtos;
using DemoGraphQLEFMongoDB.Domain.Entities;
using MediatR;

namespace DemoGraphQLEFMongoDB.Application.Commands
{
    public class EditarCommand{}

    public record EditarCategoriaCommand(Guid Id, string? Nombre, string Descripcion) : IRequest<CategoriaDto>;

    public record EditarProductoCommand(Guid Id, string? Nombre, decimal? Precio, Guid? CategoriaId) : IRequest<ProductoDto>;

}
