using AutoMapper;
using DemoGraphQLEFMongoDB.Application.Commands;
using DemoGraphQLEFMongoDB.Application.Dtos;
using DemoGraphQLEFMongoDB.Application.Inputs;
using DemoGraphQLEFMongoDB.Application.Queries;
using DemoGraphQLEFMongoDB.Application.Security;
using DemoGraphQLEFMongoDB.Domain.Entities;
using HotChocolate.Authorization;
using MediatR;
using System.Security.Claims;

namespace DemoGraphQLEFMongoDB.API.GraphQL
{
    [Authorize]
    public class Mutation
    {

        #region Categoria

        public async Task<CategoriaDto> AddCategoria(CrearCategoriaInput input, [Service] IMediator mediator, [Service] IMapper mapper)
        {
            var command = mapper.Map<CrearCategoriaCommand>(input);

            return await mediator.Send(command);
        }

        public async Task<CategoriaDto> EditCategoria(EditarCategoriaInput input, [Service] IMediator mediator, [Service] IMapper mapper)
        {
            var command = mapper.Map<EditarCategoriaCommand>(input);

            return await mediator.Send(command);
        }

        public async Task<bool> DeleteCategoria(Guid id, [Service] IMediator mediator)
        {
            return await mediator.Send(new EliminarCategoriaCommand(id));
        }

        #endregion Categoria


        #region Factura

        public async Task<Factura> AddFactura(string cliente, List<CrearDetalleInput> detalles, [Service] IMediator mediator)
        {
            var factura = new Factura
            {
                Id = Guid.NewGuid(),
                Fecha = DateTime.UtcNow,
                Cliente = cliente
            };

            foreach (var d in detalles)
            {
                factura.Detalles.Add(new DetalleFactura
                {
                    Id = Guid.NewGuid(),
                    FacturaId = factura.Id,
                    ProductoId = d.ProductoId,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.Precio
                });
            }

            return await mediator.Send(new CrearFacturaCommand(factura));
        }

        #endregion  Factura


        #region Producto

        public async Task<ProductoDto> AddProducto(CrearProductoInput input, [Service] IMediator mediator, [Service] IMapper mapper)
        {
            var command = mapper.Map<CrearProductoCommand>(input);

            return await mediator.Send(command);
        }

        public async Task<ProductoDto> EditProducto(EditarProductoInput input, [Service] IMediator mediator, [Service] IMapper mapper)
        {
            var command = mapper.Map<EditarProductoCommand>(input);

            return await mediator.Send(command);
        }

        public async Task<bool> DeleteProducto(Guid id, [Service] IMediator mediator)
        {
            return await mediator.Send(new EliminarProductoCommand(id));
        }

        #endregion Producto

        #region Seguridad

        [AllowAnonymous] // Permitir acceso sin token
        public async Task<string> Login(
        string email,
        string password,
        [Service] IMediator mediator,
        [Service] ITokenService tokenService)
        {
            // 1. Validar Credenciales (Lógica en la capa de Aplicación)
            // Esto sería un Command o Query para verificar el usuario en la DB
            var user = await mediator.Send(new ValidarCredencialesQuery(email, password));

            if (user == null)
            {
                throw new GraphQLException("Credenciales inválidas.");
            }

            // 2. Generar Claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Login),
            };

            // 3. Generar y Retornar JWT
            return tokenService.GenerateToken(user, claims);
        }

        #endregion Seguridad
    }
}
