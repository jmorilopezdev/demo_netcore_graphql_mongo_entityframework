using AutoMapper;
using DemoGraphQLEFMongoDB.Application.Commands;
using DemoGraphQLEFMongoDB.Application.Dtos;
using DemoGraphQLEFMongoDB.Domain.Entities;
using DemoGraphQLEFMongoDB.Domain.Interfaces;
using MediatR;


namespace DemoGraphQLEFMongoDB.Application.Handlers.Productos
{
    public class EditarProductoHandler(IRepository<Producto> repository, IMapper mapper) : IRequestHandler<EditarProductoCommand, ProductoDto>
    {
        private readonly IRepository<Producto> _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<ProductoDto> Handle(EditarProductoCommand request, CancellationToken cancellationToken)
        {
            var producto = await _repository.GetByIdAsync(request.Id);

            if (producto == null) throw new Exception("Producto no encontrado");

            if (!string.IsNullOrEmpty(request.Nombre)) producto.Nombre = request.Nombre;
            if (request.Precio.HasValue) producto.Precio = request.Precio.Value;
            if (request.CategoriaId.HasValue) producto.CategoriaId = request.CategoriaId.Value;

            await _repository.UpdateAsync(producto);

            return _mapper.Map<ProductoDto>(producto);
        }
    }
}
