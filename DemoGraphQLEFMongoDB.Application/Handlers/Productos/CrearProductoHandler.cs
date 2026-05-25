using AutoMapper;
using DemoGraphQLEFMongoDB.Application.Commands;
using DemoGraphQLEFMongoDB.Application.Dtos;
using DemoGraphQLEFMongoDB.Domain.Entities;
using DemoGraphQLEFMongoDB.Domain.Interfaces;
using MediatR;

namespace DemoGraphQLEFMongoDB.Application.Handlers.Productos
{
    public class CrearProductoHandler(IRepository<Producto> repository, IMapper mapper) : IRequestHandler<CrearProductoCommand, ProductoDto>
    {        
        private readonly IRepository<Producto> _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<ProductoDto> Handle(CrearProductoCommand request, CancellationToken cancellationToken)
        {
            var producto = new Producto
            {
                Id = Guid.NewGuid(),
                Nombre = request.Nombre,
                Precio = request.Precio,
                CategoriaId = request.CategoriaId
            };

            var productoAdded = await _repository.AddAsync(producto);

            return _mapper.Map<ProductoDto>(productoAdded);
        }
    }
}
