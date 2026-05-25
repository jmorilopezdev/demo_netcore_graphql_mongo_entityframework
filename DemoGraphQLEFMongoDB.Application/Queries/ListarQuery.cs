using DemoGraphQLEFMongoDB.Application.Dtos;
using DemoGraphQLEFMongoDB.Domain.Entities;
using MediatR;

namespace DemoGraphQLEFMongoDB.Application.Queries
{
    public class ListarQuery{}

    public record ListarCategoriasQuery() : IRequest<IQueryable<CategoriaDto>>;
    public record ListarProductosQuery() : IRequest<IQueryable<ProductoDto>>;
    public record ListarFacturasQuery() : IRequest<IQueryable<Factura>>;
    public record ListarDetalleFacturasQuery(Guid FacturaId) : IRequest<IQueryable<DetalleFactura>>;
    public record ValidarCredencialesQuery(string Email, string Password) : IRequest<Usuario?>;
}
