using AutoMapper;
using AutoMapper.QueryableExtensions;
using DemoGraphQLEFMongoDB.Application.Dtos;
using DemoGraphQLEFMongoDB.Application.Queries;
using DemoGraphQLEFMongoDB.Domain.Entities;
using DemoGraphQLEFMongoDB.Domain.Interfaces;
using MediatR;

namespace DemoGraphQLEFMongoDB.Application.Handlers.Productos
{
    public class ListarProductosHandler(IRepository<Producto> repository, IMapper mapper) : IRequestHandler<ListarProductosQuery, IQueryable<ProductoDto>>
    {
        private readonly IRepository<Producto> _repository = repository;
        private readonly IMapper _mapper = mapper;

        public Task<IQueryable<ProductoDto>> Handle(ListarProductosQuery request, CancellationToken cancellationToken)
        {
            var productosQueryable = _repository.GetAllAsQueryable().ProjectTo<ProductoDto>(_mapper.ConfigurationProvider);

            return Task.FromResult(productosQueryable);
        }
    }
}
