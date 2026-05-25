using AutoMapper;
using DemoGraphQLEFMongoDB.Application.Dtos;
using DemoGraphQLEFMongoDB.Application.Queries;
using HotChocolate.Authorization;
using MediatR;

namespace DemoGraphQLEFMongoDB.API.GraphQL
{
    [Authorize]
    public class Query
    {
        // [UseProjection] permite pedir solo los campos necesarios
        // [UseFiltering] permite filtrar (ej: precio > 10)
        // [UseSorting] permite ordenar

        //Categorias
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public async Task<IQueryable<CategoriaDto>> GetCategorias([Service] IMediator mediator)
        {
            return await mediator.Send(new ListarCategoriasQuery());
        }

        //Productos
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public async Task<IQueryable<ProductoDto>> GetProductos([Service] IMediator mediator)
        {
            return await mediator.Send(new ListarProductosQuery());
        }

        //Facturas
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public async Task<IEnumerable<FacturaDto>> GetFacturas([Service] IMediator mediator, [Service] IMapper mapper)
        {
            var result = await mediator.Send(new ListarFacturasQuery());
            var facturas = result.ToList();

            foreach (var factura in facturas)
            {
               var detalleFacturas = await mediator.Send(new ListarDetalleFacturasQuery(factura.Id));
                factura.Detalles = detalleFacturas.ToList();
            }

            var facturaDtos = mapper.Map<List<FacturaDto>>(facturas);

            return facturaDtos;
        }
    }
}
